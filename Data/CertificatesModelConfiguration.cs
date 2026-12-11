using TradeScout.API.Models.Certificates;
using Microsoft.EntityFrameworkCore;

namespace TradeScout.API.Data;

public static class CertificatesModelConfiguration
{
    /// <summary>
    /// Mevcut AppDbContext.OnModelCreating içinde çağır:  modelBuilder.ApplyCertificatesModule();
    /// AppDbContext'e şu DbSet'leri ekle:
    ///   CertificateProducts, CertificatePriceTiers, CertificateIssuers, CertificateCategories,
    ///   CertificateProductCategories, CertificateImportBatches
    /// </summary>
    public static ModelBuilder ApplyCertificatesModule(this ModelBuilder mb)
    {
        mb.HasPostgresExtension("pg_trgm");
        mb.HasPostgresExtension("unaccent");

        mb.Entity<CertificatePriceTier>(e =>
        {
            e.ToTable("cert_price_tiers");
            e.Property(x => x.PriceGrossTry).HasPrecision(12, 2);
            e.Property(x => x.VatRate).HasPrecision(5, 4);
            // YER TUTUCU KDV: muhasebeciyle teyit edilip güncellenmeli.
            e.HasData(
                new CertificatePriceTier { Id = 1, PriceGrossTry = 6150m,  VatRate = 0.20m, Label = "Kategori 1" },
                new CertificatePriceTier { Id = 2, PriceGrossTry = 9100m,  VatRate = 0.20m, Label = "Kategori 2" },
                new CertificatePriceTier { Id = 3, PriceGrossTry = 12950m, VatRate = 0.20m, Label = "Kategori 3" });
        });

        mb.Entity<CertificateIssuer>(e =>
        {
            e.ToTable("cert_issuers");
            e.HasIndex(x => x.NormalizedName).IsUnique();
            e.Property(x => x.NormalizedName).HasMaxLength(200);
        });

        mb.Entity<CertificateCategory>(e =>
        {
            e.ToTable("cert_categories");
            e.HasIndex(x => x.Slug).IsUnique();
        });

        mb.Entity<CertificateProductCategory>(e =>
        {
            e.ToTable("cert_product_categories");
            e.HasKey(x => new { x.ProductId, x.CategoryId });
        });

        mb.Entity<CertificateProduct>(e =>
        {
            e.ToTable("cert_products");
            e.HasIndex(x => x.Slug).IsUnique();
            e.HasIndex(x => x.SourceRowId).IsUnique();
            e.HasIndex(x => new { x.Status, x.CertificateTypeSource });
            e.HasIndex(x => x.IssuerId);
            e.HasIndex(x => x.PriceTierId);
            e.HasIndex(x => x.DurationHours);

            // Bulanık arama için trigram GIN indeksi (SearchText zaten katlanmış)
            e.HasIndex(x => x.SearchText).HasMethod("gin").HasOperators("gin_trgm_ops");

            e.Property(x => x.Slug).HasMaxLength(120);
            e.Property(x => x.TitleOriginal).HasMaxLength(500);
            e.Property(x => x.CertificateTypeSource).HasMaxLength(40);
            e.Property(x => x.CertificateLevel).HasMaxLength(40);
            e.Property(x => x.CategoryHint).HasMaxLength(40);
            e.Property(x => x.ContentHash).HasMaxLength(64);
            e.Property(x => x.Status).HasConversion<int>();
            e.Ignore(x => x.IsPurchasable);

            e.HasOne(x => x.CertificateIssuer).WithMany(i => i.Products).HasForeignKey(x => x.IssuerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.CertificatePriceTier).WithMany().HasForeignKey(x => x.PriceTierId).OnDelete(DeleteBehavior.Restrict);
        });

        mb.Entity<CertificateImportBatch>(e => e.ToTable("cert_import_batches"));

        mb.Entity<CertificateOrder>(e =>
        {
            e.ToTable("cert_orders");
            e.HasIndex(x => x.OrderCode).IsUnique();
            e.HasIndex(x => x.Email);
            e.HasIndex(x => new { x.Status, x.CreatedAt });

            e.Property(x => x.OrderCode).HasMaxLength(20);
            e.Property(x => x.ProductSlug).HasMaxLength(120);
            e.Property(x => x.ProductTitle).HasMaxLength(500);
            e.Property(x => x.IssuerName).HasMaxLength(200);
            e.Property(x => x.CertificateTypeSource).HasMaxLength(40);
            e.Property(x => x.Amount).HasPrecision(12, 2);
            e.Property(x => x.VatRate).HasPrecision(5, 4);
            e.Property(x => x.FirstName).HasMaxLength(100);
            e.Property(x => x.LastName).HasMaxLength(100);
            e.Property(x => x.Email).HasMaxLength(150);
            e.Property(x => x.Phone).HasMaxLength(30);
            e.Property(x => x.Country).HasMaxLength(100);
            e.Property(x => x.City).HasMaxLength(100);
            e.Property(x => x.InvoiceType).HasMaxLength(20);
            e.Property(x => x.CompanyName).HasMaxLength(200);
            e.Property(x => x.TaxOffice).HasMaxLength(100);
            e.Property(x => x.TaxNumber).HasMaxLength(20);
            e.Property(x => x.InvoiceAddress).HasMaxLength(500);
            e.Property(x => x.ClientIp).HasMaxLength(64);
            e.Property(x => x.Status).HasMaxLength(30);
            e.Property(x => x.PaymentErrorCode).HasMaxLength(50);

            e.HasOne(x => x.CertificateProduct).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        });

        return mb;
    }
}