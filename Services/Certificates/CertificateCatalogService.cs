using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using TradeScout.API.Data;
using TradeScout.API.DTOs.Certificates;
using TradeScout.API.Models.Certificates;

namespace TradeScout.API.Services.Certificates;

public interface ICertificateCatalogService
{
    Task<PagedResult<CertificateListItemDto>> SearchAsync(CertificateSearchQuery query, CancellationToken ct);
    Task<CertificateDetailDto?> GetBySlugAsync(string slug, CancellationToken ct);
    Task<CertificateFacetsDto> GetFacetsAsync(CancellationToken ct);
}

public class CertificateCatalogService : ICertificateCatalogService
{
    private const int MaxPageSize = 60;
    private const int MaxTokens = 6;

    private readonly ApplicationDbContext _db;
    private readonly IMemoryCache _cache;

    public CertificateCatalogService(ApplicationDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    /// <summary>Herkese açık katalog yalnızca Aktif ve fiyatı olan kayıtları görür.</summary>
    private IQueryable<CertificateProduct> ActiveProducts() =>
        _db.CertificateProducts.AsNoTracking()
            .Where(p => p.Status == CertificateStatus.Active && p.PriceTierId != null);

    public async Task<PagedResult<CertificateListItemDto>> SearchAsync(CertificateSearchQuery q, CancellationToken ct)
    {
        var page = Math.Max(1, q.Page);
        var pageSize = Math.Clamp(q.PageSize, 1, MaxPageSize);

        var query = ActiveProducts();

        var folded = TextNormalizer.Fold(q.Q is { Length: > 100 } ? q.Q[..100] : q.Q);
        foreach (var token in folded.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(MaxTokens))
        {
            var pattern = "%" + TextNormalizer.EscapeLike(token) + "%";
            query = query.Where(p => EF.Functions.Like(p.SearchText, pattern));
        }

        if (!string.IsNullOrWhiteSpace(q.Source)) query = query.Where(p => p.CertificateTypeSource == q.Source);
        if (!string.IsNullOrWhiteSpace(q.Level)) query = query.Where(p => p.CertificateLevel == q.Level);
        if (q.IssuerId.HasValue) query = query.Where(p => p.IssuerId == q.IssuerId.Value);
        if (q.Tier.HasValue) query = query.Where(p => p.PriceTierId == q.Tier.Value);
        if (q.MinHours.HasValue) query = query.Where(p => p.DurationHours >= q.MinHours.Value);
        if (q.MaxHours.HasValue) query = query.Where(p => p.DurationHours <= q.MaxHours.Value);

        var total = await query.CountAsync(ct);

        // Sayfalama kararlı olsun diye her sıralamanın sonunda Id var
        IOrderedQueryable<CertificateProduct> ordered = q.Sort switch
        {
            "priceAsc"  => query.OrderBy(p => p.CertificatePriceTier!.PriceGrossTry).ThenBy(p => p.TitleOriginal),
            "priceDesc" => query.OrderByDescending(p => p.CertificatePriceTier!.PriceGrossTry).ThenBy(p => p.TitleOriginal),
            "hoursDesc" => query.OrderByDescending(p => p.DurationHours ?? 0).ThenBy(p => p.TitleOriginal),
            "title"     => query.OrderBy(p => p.TitleOriginal),
            _ when folded.Length > 0 =>
                // Önce başlığı aramayla başlayanlar (SearchText başlıkla başlar), sonra kısa başlıklar
                query.OrderByDescending(p => p.SearchText.StartsWith(folded)).ThenBy(p => p.SearchText.Length),
            _ => query.OrderBy(p => p.TitleOriginal)
        };

        var items = await ordered.ThenBy(p => p.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(p => new CertificateListItemDto(
                p.Slug, p.TitleOriginal, p.DurationHours, p.CertificateTypeSource, p.CertificateLevel, p.CategoryHint,
                p.IssuerId, p.CertificateIssuer.NormalizedName, p.CertificatePriceTier!.PriceGrossTry, p.PriceTierId != null))
            .ToListAsync(ct);

        return new PagedResult<CertificateListItemDto>(items, page, pageSize, total);
    }

    public Task<CertificateDetailDto?> GetBySlugAsync(string slug, CancellationToken ct) =>
        ActiveProducts().Where(p => p.Slug == slug)
            .Select(p => new CertificateDetailDto(
                p.Slug, p.TitleOriginal, p.DurationHours, p.CertificateTypeSource, p.CertificateLevel, p.CategoryHint,
                p.IssuerId, p.CertificateIssuer.NormalizedName, p.CertificatePriceTier!.PriceGrossTry, p.PriceTierId != null,
                p.UniversityAffiliationVerified, p.EdevletVisibilityVerified))
            .FirstOrDefaultAsync(ct);

    public async Task<CertificateFacetsDto> GetFacetsAsync(CancellationToken ct)
    {
        // Yeni aktarımdan sonra en geç 10 dk içinde filtre sayıları güncellenir
        return (await _cache.GetOrCreateAsync("cert:facets", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);

            var sources = await ActiveProducts().GroupBy(p => p.CertificateTypeSource)
                .Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct);

            var levels = await ActiveProducts().Where(p => p.CertificateLevel != null)
                .GroupBy(p => p.CertificateLevel!)
                .Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct);

            var issuers = await ActiveProducts()
                .GroupBy(p => new { p.IssuerId, p.CertificateIssuer.NormalizedName })
                .Select(g => new { g.Key.IssuerId, g.Key.NormalizedName, Count = g.Count() }).ToListAsync(ct);

            var tiers = await ActiveProducts()
                .GroupBy(p => new { p.PriceTierId, p.CertificatePriceTier!.PriceGrossTry })
                .Select(g => new { g.Key.PriceTierId, g.Key.PriceGrossTry, Count = g.Count() }).ToListAsync(ct);

            return new CertificateFacetsDto(
                sources.OrderByDescending(x => x.Count).Select(x => new FacetItem(x.Key, x.Count)).ToList(),
                levels.OrderByDescending(x => x.Count).Select(x => new FacetItem(x.Key, x.Count)).ToList(),
                issuers.OrderByDescending(x => x.Count).Select(x => new IssuerFacet(x.IssuerId, x.NormalizedName, x.Count)).ToList(),
                tiers.OrderBy(x => x.PriceGrossTry).Select(x => new TierFacet(x.PriceTierId ?? 0, x.PriceGrossTry, x.Count)).ToList());
        }))!;
    }
}