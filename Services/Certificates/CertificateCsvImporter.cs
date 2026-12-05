using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using TradeScout.API.Data;
using TradeScout.API.Models.Certificates;
using Microsoft.EntityFrameworkCore;

namespace TradeScout.API.Services.Certificates;

public record ImportResult(int Total, int Created, int Updated, int Unchanged, IReadOnlyList<string> Errors)
{
    public override string ToString() =>
        $"Toplam={Total} Yeni={Created} Güncellenen={Updated} Değişmeyen={Unchanged} Hatalı={Errors.Count}";
}

/// <summary>
/// clean_certificates.py çıktısını (certificates_clean.csv) veritabanına aktarır.
/// Kurallar:
///  - SourceRowId ile eşleştirir; ikinci çalıştırmada mükerrer oluşmaz.
///  - Hiçbir kayıt silinmez.
///  - Mevcut kayıtta Status'a dokunulmaz (yönetici onayı/pasifleştirmesi korunur).
///  - dryRun=true ise hiçbir şey yazılmaz, sadece sayımlar döner (önizleme).
/// </summary>
public class CertificateCsvImporter
{
    private readonly ApplicationDbContext _db;

    public CertificateCsvImporter(ApplicationDbContext db) => _db = db;

    public sealed class CertificateCsvRow
    {
        public int source_row_id { get; set; }
        public string title_original { get; set; } = "";
        public int? duration_hours { get; set; }
        public string certificate_type_source { get; set; } = "";
        public string? certificate_level { get; set; }
        public string? category_hint { get; set; }
        public string issuing_institution_raw { get; set; } = "";
        public string institution_normalized { get; set; } = "";
        public int? price_tier { get; set; }
        public string status { get; set; } = "Draft";
        public string slug { get; set; } = "";
        public string search_text { get; set; } = "";
        public string? notes { get; set; }
    }

    public async Task<ImportResult> ImportAsync(string csvPath, bool dryRun, CancellationToken ct = default)
    {
        var cfg = new CsvConfiguration(CultureInfo.InvariantCulture) { MissingFieldFound = null, HeaderValidated = null };
        using var reader = new StreamReader(csvPath, Encoding.UTF8);
        using var csv = new CsvReader(reader, cfg);
        var rows = csv.GetRecords<CertificateCsvRow>().ToList();

        var errors = new List<string>();
        var products = _db.Set<CertificateProduct>();
        var existing = await products.ToDictionaryAsync(p => p.SourceRowId, ct);
        var issuers = await _db.Set<CertificateIssuer>().ToDictionaryAsync(i => i.NormalizedName, ct);
        var validTiers = await _db.Set<CertificatePriceTier>().Select(t => t.Id).ToListAsync(ct);

        int created = 0, updated = 0, unchanged = 0;

        foreach (var r in rows)
        {
            if (string.IsNullOrWhiteSpace(r.title_original) || string.IsNullOrWhiteSpace(r.slug) || string.IsNullOrWhiteSpace(r.institution_normalized))
            {
                errors.Add($"Satır {r.source_row_id}: başlık/slug/kurum boş");
                continue;
            }
            if (r.price_tier is int t && !validTiers.Contains(t))
            {
                errors.Add($"Satır {r.source_row_id}: geçersiz fiyat kademesi {t}");
                continue;
            }

            if (!issuers.TryGetValue(r.institution_normalized, out var issuer))
            {
                issuer = new CertificateIssuer { NormalizedName = r.institution_normalized };
                issuers[r.institution_normalized] = issuer;
                if (!dryRun) _db.Add(issuer);
            }

            var hash = Hash(r);
            var status = Enum.TryParse<CertificateStatus>(r.status, out var s) ? s : CertificateStatus.Draft;

            if (!existing.TryGetValue(r.source_row_id, out var p))
            {
                created++;
                if (dryRun) continue;
                p = new CertificateProduct
                {
                    SourceRowId = r.source_row_id,
                    Slug = r.slug,
                    Status = status,          // yalnızca ilk eklemede
                };
                Apply(p, r, issuer, hash);
                products.Add(p);
                existing[r.source_row_id] = p;
            }
            else if (p.ContentHash == hash)
            {
                unchanged++;
            }
            else
            {
                updated++;
                if (dryRun) continue;
                Apply(p, r, issuer, hash);    // Slug ve Status'a dokunulmaz
            }
        }

        if (!dryRun)
        {
            await using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.Add(new CertificateImportBatch
            {
                FileName = Path.GetFileName(csvPath), TotalRows = rows.Count,
                Created = created, Updated = updated, Unchanged = unchanged, Errors = errors.Count
            });
            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }

        return new ImportResult(rows.Count, created, updated, unchanged, errors);
    }

    private static void Apply(CertificateProduct p, CertificateCsvRow r, CertificateIssuer issuer, string hash)
    {
        p.TitleOriginal = r.title_original;
        p.DurationHours = r.duration_hours;
        p.CertificateTypeSource = r.certificate_type_source;
        p.CertificateLevel = r.certificate_level;
        p.CategoryHint = r.category_hint;
        p.IssuingInstitutionRaw = r.issuing_institution_raw;
        p.CertificateIssuer = issuer;
        p.PriceTierId = r.price_tier;
        p.SearchText = r.search_text;
        p.ImportNotes = r.notes;
        p.ContentHash = hash;
        p.UpdatedAt = DateTime.UtcNow;
    }

    private static string Hash(CertificateCsvRow r)
    {
        var raw = string.Join("|", r.title_original, r.duration_hours, r.certificate_type_source, r.certificate_level,
            r.category_hint, r.issuing_institution_raw, r.institution_normalized, r.price_tier, r.search_text);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw))).ToLowerInvariant();
    }
}
