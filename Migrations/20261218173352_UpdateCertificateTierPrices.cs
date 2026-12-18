using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradeScout.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCertificateTierPrices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "cert_price_tiers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PriceGrossTry",
                value: 4950m);

            migrationBuilder.UpdateData(
                table: "cert_price_tiers",
                keyColumn: "Id",
                keyValue: 2,
                column: "PriceGrossTry",
                value: 6950m);

            migrationBuilder.UpdateData(
                table: "cert_price_tiers",
                keyColumn: "Id",
                keyValue: 3,
                column: "PriceGrossTry",
                value: 8950m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "cert_price_tiers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PriceGrossTry",
                value: 6150m);

            migrationBuilder.UpdateData(
                table: "cert_price_tiers",
                keyColumn: "Id",
                keyValue: 2,
                column: "PriceGrossTry",
                value: 9100m);

            migrationBuilder.UpdateData(
                table: "cert_price_tiers",
                keyColumn: "Id",
                keyValue: 3,
                column: "PriceGrossTry",
                value: 12950m);
        }
    }
}
