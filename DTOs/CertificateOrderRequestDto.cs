using System.ComponentModel.DataAnnotations;

namespace TradeScout.API.DTOs;

/// <summary>Katalog sertifikası sipariş + ödeme başlatma isteği. Fiyat istemciden ALINMAZ.</summary>
public class CertificateOrderRequestDto
{
    [Required(ErrorMessage = "Program seçilmedi.")]
    [MaxLength(120)]
    public string Slug { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ad zorunludur.")]
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon zorunludur.")]
    [RegularExpression(@"^\+?[0-9 ()-]{10,20}$", ErrorMessage = "Geçerli bir telefon numarası girin (ülke kodlu).")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ülke zorunludur.")]
    [MaxLength(100)]
    public string Country { get; set; } = "Türkiye";

    [Required(ErrorMessage = "Şehir zorunludur.")]
    [MaxLength(100)]
    public string City { get; set; } = string.Empty;

    [RegularExpression("^(bireysel|kurumsal)$", ErrorMessage = "Geçersiz fatura türü.")]
    public string InvoiceType { get; set; } = "bireysel";

    [MaxLength(200)]
    public string? CompanyName { get; set; }

    [MaxLength(100)]
    public string? TaxOffice { get; set; }

    [MaxLength(20)]
    public string? TaxNumber { get; set; }

    [Required(ErrorMessage = "Fatura adresi zorunludur.")]
    [MaxLength(500)]
    public string InvoiceAddress { get; set; } = string.Empty;

    // Zorunlu onaylar (mesafeli satış + ön bilgilendirme, KVKK aydınlatma, kullanım koşulları)
    public bool DistanceSalesAccepted { get; set; }
    public bool PrivacyAccepted { get; set; }
    public bool TermsAccepted { get; set; }

    // Ayrı ve isteğe bağlı
    public bool MarketingConsent { get; set; }
}
