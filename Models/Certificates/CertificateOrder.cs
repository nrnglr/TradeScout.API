namespace TradeScout.API.Models.Certificates;

/// <summary>Sipariş durumları (şartname madde 7). Ödeme akışı yalnızca ilk üçünü kullanır; diğerleri operasyon içindir.</summary>
public static class CertificateOrderStatus
{
    public const string PaymentPending   = "PaymentPending";   // Başvuru oluşturuldu, ödeme bekleniyor
    public const string Paid             = "Paid";             // Ödendi (yalnızca hash doğrulamalı Paratika callback'i ile)
    public const string PaymentFailed    = "PaymentFailed";    // Ödeme başarısız — başvuru korunur
    public const string Cancelled        = "Cancelled";
    public const string Refunded         = "Refunded";
    public const string InReview         = "InReview";
    public const string DocumentPreparing = "DocumentPreparing";
    public const string DocumentDelivered = "DocumentDelivered";
}

/// <summary>
/// Katalog sertifikası siparişi (CRT- kodlu). Ürün bilgisi ve fiyat satın alma anında kopyalanır;
/// fiyat kademesi sonradan değişse de siparişin tutarı değişmez.
/// </summary>
public class CertificateOrder
{
    public int Id { get; set; }

    /// <summary>Paratika MERCHANTPAYMENTID — max 20 karakter. Örn: CRT-261211-A1B2C3</summary>
    public string OrderCode { get; set; } = default!;

    // Ürün (satın alma anındaki kopya)
    public Guid ProductId { get; set; }
    public CertificateProduct CertificateProduct { get; set; } = default!;
    public string ProductSlug { get; set; } = default!;
    public string ProductTitle { get; set; } = default!;
    public string IssuerName { get; set; } = default!;
    public string CertificateTypeSource { get; set; } = default!;
    public int PriceTierId { get; set; }
    public decimal Amount { get; set; }   // KDV dahil, TL
    public decimal VatRate { get; set; }

    // Öğrenci
    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Country { get; set; } = "Türkiye";
    public string City { get; set; } = default!;

    // Fatura
    public string InvoiceType { get; set; } = "bireysel"; // bireysel | kurumsal
    public string? CompanyName { get; set; }
    public string? TaxOffice { get; set; }
    public string? TaxNumber { get; set; }
    public string InvoiceAddress { get; set; } = default!;

    // Onaylar (sözleşmeler zorunlu, ticari ileti ayrı ve isteğe bağlı)
    public DateTime AgreementsAcceptedAt { get; set; }
    public bool MarketingConsent { get; set; }
    public string? ClientIp { get; set; }

    // Durum
    public string Status { get; set; } = CertificateOrderStatus.PaymentPending;
    public string? PaymentErrorCode { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
}
