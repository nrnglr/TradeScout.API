using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TradeScout.API.Migrations
{
    /// <inheritdoc />
    public partial class AddCertificatesModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:pg_trgm", ",,")
                .Annotation("Npgsql:PostgresExtension:unaccent", ",,");

            migrationBuilder.CreateTable(
                name: "cert_categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Slug = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cert_categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cert_import_batches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FileName = table.Column<string>(type: "text", nullable: false),
                    TotalRows = table.Column<int>(type: "integer", nullable: false),
                    Created = table.Column<int>(type: "integer", nullable: false),
                    Updated = table.Column<int>(type: "integer", nullable: false),
                    Unchanged = table.Column<int>(type: "integer", nullable: false),
                    Errors = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cert_import_batches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cert_issuers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NormalizedName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    NameConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    UniversityVerified = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cert_issuers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cert_price_tiers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PriceGrossTry = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    VatRate = table.Column<decimal>(type: "numeric(5,4)", precision: 5, scale: 4, nullable: false),
                    Label = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cert_price_tiers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "cert_products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceRowId = table.Column<int>(type: "integer", nullable: false),
                    ContentHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Slug = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    TitleOriginal = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    DurationHours = table.Column<int>(type: "integer", nullable: true),
                    CertificateTypeSource = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CertificateLevel = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    CategoryHint = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    IssuerId = table.Column<int>(type: "integer", nullable: false),
                    IssuingInstitutionRaw = table.Column<string>(type: "text", nullable: false),
                    UniversityAffiliationVerified = table.Column<bool>(type: "boolean", nullable: false),
                    EdevletVisibilityVerified = table.Column<bool>(type: "boolean", nullable: false),
                    VerificationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    PriceTierId = table.Column<int>(type: "integer", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    SearchText = table.Column<string>(type: "text", nullable: false),
                    ImportNotes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cert_products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_cert_products_cert_issuers_IssuerId",
                        column: x => x.IssuerId,
                        principalTable: "cert_issuers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_cert_products_cert_price_tiers_PriceTierId",
                        column: x => x.PriceTierId,
                        principalTable: "cert_price_tiers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cert_product_categories",
                columns: table => new
                {
                    ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: false),
                    CertificateProductId = table.Column<Guid>(type: "uuid", nullable: false),
                    CertificateCategoryId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cert_product_categories", x => new { x.ProductId, x.CategoryId });
                    table.ForeignKey(
                        name: "FK_cert_product_categories_cert_categories_CertificateCategory~",
                        column: x => x.CertificateCategoryId,
                        principalTable: "cert_categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_cert_product_categories_cert_products_CertificateProductId",
                        column: x => x.CertificateProductId,
                        principalTable: "cert_products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "cert_price_tiers",
                columns: new[] { "Id", "Label", "PriceGrossTry", "VatRate" },
                values: new object[,]
                {
                    { 1, "Kategori 1", 6150m, 0.20m },
                    { 2, "Kategori 2", 9100m, 0.20m },
                    { 3, "Kategori 3", 12950m, 0.20m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_cert_categories_Slug",
                table: "cert_categories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cert_issuers_NormalizedName",
                table: "cert_issuers",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cert_product_categories_CertificateCategoryId",
                table: "cert_product_categories",
                column: "CertificateCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_cert_product_categories_CertificateProductId",
                table: "cert_product_categories",
                column: "CertificateProductId");

            migrationBuilder.CreateIndex(
                name: "IX_cert_products_DurationHours",
                table: "cert_products",
                column: "DurationHours");

            migrationBuilder.CreateIndex(
                name: "IX_cert_products_IssuerId",
                table: "cert_products",
                column: "IssuerId");

            migrationBuilder.CreateIndex(
                name: "IX_cert_products_PriceTierId",
                table: "cert_products",
                column: "PriceTierId");

            migrationBuilder.CreateIndex(
                name: "IX_cert_products_SearchText",
                table: "cert_products",
                column: "SearchText")
                .Annotation("Npgsql:IndexMethod", "gin")
                .Annotation("Npgsql:IndexOperators", new[] { "gin_trgm_ops" });

            migrationBuilder.CreateIndex(
                name: "IX_cert_products_Slug",
                table: "cert_products",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cert_products_SourceRowId",
                table: "cert_products",
                column: "SourceRowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cert_products_Status_CertificateTypeSource",
                table: "cert_products",
                columns: new[] { "Status", "CertificateTypeSource" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cert_import_batches");

            migrationBuilder.DropTable(
                name: "cert_product_categories");

            migrationBuilder.DropTable(
                name: "cert_categories");

            migrationBuilder.DropTable(
                name: "cert_products");

            migrationBuilder.DropTable(
                name: "cert_issuers");

            migrationBuilder.DropTable(
                name: "cert_price_tiers");

            migrationBuilder.AlterDatabase()
                .OldAnnotation("Npgsql:PostgresExtension:pg_trgm", ",,")
                .OldAnnotation("Npgsql:PostgresExtension:unaccent", ",,");
        }
    }
}
