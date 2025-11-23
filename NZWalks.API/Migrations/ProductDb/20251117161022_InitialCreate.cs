using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations.ProductDb
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Brand",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProductOwnerName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EngageName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Logo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExternalUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Industry = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brand", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SubType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Year = table.Column<long>(type: "bigint", nullable: true),
                    Slug = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    HasInStockUnits = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TypeDomain",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeDomain", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Product",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Condition = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Year = table.Column<long>(type: "bigint", nullable: true),
                    HideYear = table.Column<bool>(type: "bit", nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    IsShop = table.Column<bool>(type: "bit", nullable: false),
                    IsReserved = table.Column<bool>(type: "bit", nullable: false),
                    IsInStock = table.Column<bool>(type: "bit", nullable: false),
                    DestinationCharge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TariffSurcharge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MSRP = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MinPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DMSPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PriceLabel = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsCallForPrice = table.Column<bool>(type: "bit", nullable: false),
                    SaleActive = table.Column<bool>(type: "bit", nullable: true),
                    SaleDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SaleStartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SaleEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SalePricingRuleType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SalePricingRuleValue = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SalePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ShowSaleBanner = table.Column<bool>(type: "bit", nullable: false),
                    BrandId = table.Column<int>(type: "int", nullable: false),
                    TypeId = table.Column<int>(type: "int", nullable: false),
                    SubTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Product", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Product_Brand_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brand",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Product_SubType_SubTypeId",
                        column: x => x.SubTypeId,
                        principalTable: "SubType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Product_TypeDomain_TypeId",
                        column: x => x.TypeId,
                        principalTable: "TypeDomain",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Brand",
                columns: new[] { "Id", "EngageName", "ExternalUrl", "Image", "Industry", "Logo", "Name", "ProductOwnerName", "Sequence" },
                values: new object[,]
                {
                    { -2, "EngageB", "https://brandB.com", "imageB.png", "Electronics", "logoB.png", "BrandB", "OwnerB", 1001 },
                    { -1, "EngageA", "https://brandA.com", "imageA.png", "Tech", "logoA.png", "BrandA", "OwnerA", 1000 }
                });

            migrationBuilder.InsertData(
                table: "SubType",
                columns: new[] { "Id", "HasInStockUnits", "Image", "Name", "Sequence", "Slug", "Year" },
                values: new object[,]
                {
                    { -2, false, "business.png", "Business", 2, "business", 2023L },
                    { -1, true, "gaming.png", "Gaming", 1, "gaming", 2024L }
                });

            migrationBuilder.InsertData(
                table: "TypeDomain",
                columns: new[] { "Id", "Name", "Sequence" },
                values: new object[,]
                {
                    { -2, "Accessories", 1000 },
                    { -1, "Electronics", 1000 }
                });

            migrationBuilder.InsertData(
                table: "Product",
                columns: new[] { "ProductId", "BrandId", "Condition", "DMSPrice", "Description", "DestinationCharge", "HideYear", "IdGuid", "Image", "IsCallForPrice", "IsInStock", "IsReserved", "IsShop", "MSRP", "MaxPrice", "MinPrice", "Name", "Price", "PriceLabel", "SaleActive", "SaleDescription", "SaleEndDate", "SalePrice", "SalePricingRuleType", "SalePricingRuleValue", "SaleStartDate", "Sequence", "ShowSaleBanner", "SubTypeId", "TariffSurcharge", "TypeId", "Year" },
                values: new object[,]
                {
                    { -3, -1, "Refurbished", 195.00m, "Noise-cancelling headphones", 15.00m, true, new Guid("7c9e6679-7425-40de-944b-e07fc1f90ae7"), "headphones.png", true, false, true, false, 249.99m, 220.00m, 180.00m, "Headphones", 199.99m, "Clearance", true, "Limited Time", new DateTime(2025, 11, 17, 12, 0, 0, 0, DateTimeKind.Utc), 179.99m, "Flat", 20.00m, new DateTime(2025, 11, 2, 12, 0, 0, 0, DateTimeKind.Utc), 3, true, -1, 2.00m, -2, 2023L },
                    { -2, -2, "New", 690.00m, "A latest model smartphone", 30.00m, false, new Guid("0f8fad5b-d9cb-469f-a165-70867728950e"), "smartphone.png", false, true, false, true, 749.99m, 800.00m, 650.00m, "Smartphone", 699.99m, "Best Seller", false, "No Sale", null, null, "None", null, null, 2, false, -2, 5.00m, -1, 2024L },
                    { -1, -1, "New", 980.00m, "A high-performance laptop", 50.00m, false, new Guid("6f2a3f4e-8f1b-4c3d-9c3a-1e2b3c4d5e6f"), "laptop.png", false, true, false, true, 1099.99m, 1200.00m, 950.00m, "Laptop", 999.99m, "Special Offer", true, "Spring Sale", new DateTime(2025, 11, 27, 12, 0, 0, 0, DateTimeKind.Utc), 899.99m, "Discount", 100.00m, new DateTime(2025, 11, 7, 12, 0, 0, 0, DateTimeKind.Utc), 1, true, -1, 10.00m, -1, 2024L }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Product_BrandId",
                table: "Product",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_SubTypeId",
                table: "Product",
                column: "SubTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_TypeId",
                table: "Product",
                column: "TypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Product");

            migrationBuilder.DropTable(
                name: "Brand");

            migrationBuilder.DropTable(
                name: "SubType");

            migrationBuilder.DropTable(
                name: "TypeDomain");
        }
    }
}
