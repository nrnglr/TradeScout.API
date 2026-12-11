using Microsoft.EntityFrameworkCore;
using TradeScout.API.Data;
using TradeScout.API.Models.Certificates;

namespace TradeScout.API.Services;

/// <summary>
/// Katalog sertifikası (CRT-) ödemesi sonuçlanınca: siparişi günceller ve (sadece başarılıysa, sadece bir kez) mailleri atar.
/// Hem PaymentController hem ParatikaPaymentController callback'i bunu kullanır.
/// </summary>
public static class CertificateOrderHandler
{
    public static async Task CompleteAsync(
        ApplicationDbContext db, IEmailService email, ILogger logger,
        string orderCode, bool success, string? errorCode)
    {
        var order = await db.CertificateOrders.FirstOrDefaultAsync(o => o.OrderCode == orderCode);
        if (order == null)
        {
            logger.LogWarning("⚠️ Sertifika siparişi bulunamadı | {Code}", orderCode);
            return;
        }

        // Aynı bildirim tekrar gelirse mükerrer işlem/mail yapma; ödenmiş sipariş başarısıza dönmez
        if (order.Status == CertificateOrderStatus.Paid) return;

        if (success)
        {
            order.Status = CertificateOrderStatus.Paid;
            order.PaidAt = DateTime.UtcNow;
            order.PaymentErrorCode = null;
        }
        else
        {
            // Başvuru kaydı korunur (şartname madde 7); kullanıcı yeniden ödeme başlatabilir
            order.Status = CertificateOrderStatus.PaymentFailed;
            order.PaymentErrorCode = errorCode is { Length: > 50 } ? errorCode[..50] : errorCode;
        }
        await db.SaveChangesAsync();

        logger.LogInformation("📜 Sertifika siparişi güncellendi | {Code} → {Status}", order.OrderCode, order.Status);

        // Mail gönderimi Paratika yönlendirmesini bekletmesin
        if (success)
            _ = Task.Run(() => SendEmailsAsync(email, logger, order));
    }

    private static async Task SendEmailsAsync(IEmailService email, ILogger logger, CertificateOrder o)
    {
        static string e(string? text) => System.Net.WebUtility.HtmlEncode(text ?? "");

        try
        {
            var invoice = o.InvoiceType == "kurumsal"
                ? $"Kurumsal — {e(o.CompanyName)} / {e(o.TaxOffice)} / VKN: {e(o.TaxNumber)}"
                : "Bireysel";

            var adminBody = $@"
                <h3>Yeni Sertifika Siparişi (Ödeme Alındı)</h3>
                <p><b>Sipariş No:</b> {e(o.OrderCode)}<br>
                <b>Program:</b> {e(o.ProductTitle)}<br>
                <b>Kurum / Tür:</b> {e(o.IssuerName)} / {e(o.CertificateTypeSource)}<br>
                <b>Tutar (KDV dahil):</b> {o.Amount:N2} TL<br>
                <b>Ad Soyad:</b> {e(o.FirstName)} {e(o.LastName)}<br>
                <b>E-posta:</b> {e(o.Email)}<br>
                <b>Telefon:</b> {e(o.Phone)}<br>
                <b>Ülke / Şehir:</b> {e(o.Country)} / {e(o.City)}<br>
                <b>Fatura:</b> {invoice}<br>
                <b>Fatura Adresi:</b> {e(o.InvoiceAddress)}<br>
                <b>Ticari ileti izni:</b> {(o.MarketingConsent ? "Evet" : "Hayır")}<br>
                <b>Ödeme Tarihi (UTC):</b> {o.PaidAt:dd.MM.yyyy HH:mm}</p>";

            if (!await email.SendEmailAsync("info@fgstrade.com",
                    $"[FGS Trade] Yeni sertifika siparişi: {o.OrderCode}", adminBody))
                logger.LogWarning("Sertifika admin maili gönderilemedi | {Code}", o.OrderCode);

            var userBody = $@"
                <h3>Ödemeniz alındı, başvurunuz oluşturuldu ✅</h3>
                <p>Merhaba {e(o.FirstName)},</p>
                <p><b>{e(o.ProductTitle)}</b> programı için ödemeniz başarıyla alındı.</p>
                <p><b>Sipariş numaranız:</b> {e(o.OrderCode)}<br>
                <b>Tutar:</b> {o.Amount:N2} TL (KDV dahil)</p>
                <p>Başvurunuzla ilgili sonraki adımlar için ekibimiz sizinle iletişime geçecektir.
                Sorularınız için bu e-postayı yanıtlayabilirsiniz.</p>
                <p><b>FGS TRADE Ekibi</b></p>";

            if (!await email.SendEmailAsync(o.Email, "Sertifika siparişiniz alındı - FGS Trade", userBody))
                logger.LogWarning("Sertifika müşteri maili gönderilemedi | {Code}", o.OrderCode);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Sertifika mailleri gönderilirken hata | {Code}", o.OrderCode);
        }
    }
}
