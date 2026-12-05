namespace TradeScout.API.Models.Certificates;

public enum CertificateStatus
{
    Draft = 0,    // fiyatsız / eksik veri: satışa kapalı
    Review = 1,   // şüpheli kayıt: yönetici onayı bekliyor
    Active = 2,   // satışta
    Passive = 3   // yayından kaldırıldı
}

/// <summary>Üç fiyat kademesi. Fiyat tek yerden değişir; siparişler kendi fiyat kopyasını tutar (faz 3).</summary>
public class CertificatePriceTier
{
    public int Id { get; set; }                 // 1, 2, 3
    public decimal PriceGrossTry { get; set; }  // KDV dahil nihai fiyat
    public decimal VatRate { get; set; }        // 0.20 = %20 (YER TUTUCU: muhasebeciyle teyit et)
    public string? Label { get; set; }
}

/// <summary>Normalize edilmiş veren kurum. Kaynak ("ICCW", "E-DEVLET") ve seviye ("KALFALIK") burada DEĞİL, CertificateProduct'ta.</summary>
public class CertificateIssuer
{
    public int Id { get; set; }
    public string NormalizedName { get; set; } = default!;
    public bool NameConfirmed { get; set; }      // ATAŞEHİR/ESENYURT gibi belirsiz adlar teyit edilene kadar false
    public bool UniversityVerified { get; set; } // yalnızca belgeyle doğrulanınca true (şartname madde 10)
    public List<CertificateProduct> Products { get; set; } = new();
}

public class CertificateCategory
{
    public int Id { get; set; }
    public string Slug { get; set; } = default!;
    public string Name { get; set; } = default!;
    public List<CertificateProductCategory> Products { get; set; } = new();
}

public class CertificateProductCategory
{
    public Guid ProductId { get; set; }
    public CertificateProduct CertificateProduct { get; set; } = default!;
    public int CategoryId { get; set; }
    public CertificateCategory CertificateCategory { get; set; } = default!;
}

public class CertificateProduct
{
    public Guid Id { get; set; } = Guid.NewGuid();  // kalıcı dahili ürün ID'si

    // Excel izlenebilirliği
    public int SourceRowId { get; set; }            // Excel "Sıra"; yalnızca ilk eşleştirme için
    public string ContentHash { get; set; } = "";   // değişiklik tespiti (yeniden aktarımda "değişmeyen" saymak için)

    // Katalog
    public string Slug { get; set; } = default!;
    public string TitleOriginal { get; set; } = default!;
    public int? DurationHours { get; set; }

    // AYRI alanlar (şartname madde 3): birbirini dışlamaz
    public string CertificateTypeSource { get; set; } = default!; // E-DEVLET | ICCW | ONBEŞ KASIM
    public string? CertificateLevel { get; set; }                 // EĞİTİM | KALFALIK | USTALIK | ...
    public string? CategoryHint { get; set; }                     // örn. ADLİ
    public int IssuerId { get; set; }
    public CertificateIssuer CertificateIssuer { get; set; } = default!;
    public string IssuingInstitutionRaw { get; set; } = "";       // Excel'deki ham değer

    // Doğrulanmış nitelikler: Excel etiketinden otomatik türetilmez
    public bool UniversityAffiliationVerified { get; set; }
    public bool EdevletVisibilityVerified { get; set; }
    public DateTime? VerificationDate { get; set; }

    // Fiyat
    public int? PriceTierId { get; set; }
    public CertificatePriceTier? CertificatePriceTier { get; set; }

    // Yayın
    public CertificateStatus Status { get; set; } = CertificateStatus.Draft;
    public string SearchText { get; set; } = "";                  // katlanmış (küçük harf, aksansız) arama metni
    public string? ImportNotes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<CertificateProductCategory> Categories { get; set; } = new();

    /// <summary>Satın alma butonu yalnızca bu true iken açılır.</summary>
    public bool IsPurchasable => Status == CertificateStatus.Active && PriceTierId.HasValue;
}

public class CertificateImportBatch
{
    public int Id { get; set; }
    public string FileName { get; set; } = "";
    public int TotalRows { get; set; }
    public int Created { get; set; }
    public int Updated { get; set; }
    public int Unchanged { get; set; }
    public int Errors { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}