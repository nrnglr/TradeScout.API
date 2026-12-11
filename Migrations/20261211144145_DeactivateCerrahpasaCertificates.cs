using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradeScout.API.Migrations
{
    /// <summary>
    /// Veri migration'ı: "İstanbul Üniversitesi - Cerrahpaşa Sürekli Eğitim Merkezi" kurumunun verdiği
    /// tüm katalog sertifikalarını yayından kaldırır (Status = Passive = 3). Kayıtlar silinmez:
    /// siparişlerle bağlantı korunur, gerekirse Down ile geri açılır. CSV yeniden aktarımı mevcut
    /// kayıtların Status'una dokunmadığı için bu kayıtlar kendiliğinden geri gelmez.
    /// Kurum Id'si ortama göre değişebileceğinden kurum adıyla eşleştirilir.
    /// </summary>
    public partial class DeactivateCerrahpasaCertificates : Migration
    {
        private const string IssuerFilter =
            @"""IssuerId"" IN (SELECT ""Id"" FROM cert_issuers WHERE ""NormalizedName"" = 'İstanbul Üniversitesi - Cerrahpaşa Sürekli Eğitim Merkezi')";

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 2 = Active, 3 = Passive
            migrationBuilder.Sql($@"UPDATE cert_products SET ""Status"" = 3, ""UpdatedAt"" = NOW() AT TIME ZONE 'UTC' WHERE ""Status"" = 2 AND {IssuerFilter};");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($@"UPDATE cert_products SET ""Status"" = 2, ""UpdatedAt"" = NOW() AT TIME ZONE 'UTC' WHERE ""Status"" = 3 AND {IssuerFilter};");
        }
    }
}
