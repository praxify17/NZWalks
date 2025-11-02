using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedingDataforDifficultiesregionandwalks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("0f8fad5b-d9cb-469f-a165-70867728950e"), "Medium" },
                    { new Guid("6f2a3f4e-8f1b-4c3d-9c3a-1e2b3c4d5e6f"), "Easy" },
                    { new Guid("7c9e6679-7425-40de-944b-e07fc1f90ae7"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "Region",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("a3b4c5d6-6c78-90bd-0e1f-2a3b4c5d6e7f"), "CHC", "Christchurch", null },
                    { new Guid("e1f1c2d3-4a56-789b-8c9d-0e1f2a3b4c5d"), "AKL", "Auckland", null },
                    { new Guid("f2a3b4c5-5b67-89ac-9d0e-1f2a3b4c5d6e"), "WLG", "Wellington", null }
                });

            migrationBuilder.InsertData(
                table: "Walk",
                columns: new[] { "Id", "Description", "DifficultyId", "LengthInKm", "Name", "RegionId", "WalkImageUrl" },
                values: new object[,]
                {
                    { new Guid("b4c5d6e7-7d89-01ce-1f2a-3b4c5d6e7f80"), "A scenic walk to the summit of Mount Eden.", new Guid("6f2a3f4e-8f1b-4c3d-9c3a-1e2b3c4d5e6f"), 4.5, "Mount Eden Summit", new Guid("e1f1c2d3-4a56-789b-8c9d-0e1f2a3b4c5d"), null },
                    { new Guid("c5d6e7f8-8e90-12df-2a3b-4c5d6e7f8091"), "A relaxing walk along Wellington's beautiful waterfront.", new Guid("6f2a3f4e-8f1b-4c3d-9c3a-1e2b3c4d5e6f"), 3.2000000000000002, "Wellington Waterfront", new Guid("f2a3b4c5-5b67-89ac-9d0e-1f2a3b4c5d6e"), null },
                    { new Guid("d6e7f809-9f01-23e0-3b4c-5d6e7f8091a2"), "Explore the stunning flora of Christchurch Botanic Gardens.", new Guid("6f2a3f4e-8f1b-4c3d-9c3a-1e2b3c4d5e6f"), 2.7999999999999998, "Christchurch Botanic Gardens", new Guid("a3b4c5d6-6c78-90bd-0e1f-2a3b4c5d6e7f"), null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("0f8fad5b-d9cb-469f-a165-70867728950e"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("7c9e6679-7425-40de-944b-e07fc1f90ae7"));

            migrationBuilder.DeleteData(
                table: "Walk",
                keyColumn: "Id",
                keyValue: new Guid("b4c5d6e7-7d89-01ce-1f2a-3b4c5d6e7f80"));

            migrationBuilder.DeleteData(
                table: "Walk",
                keyColumn: "Id",
                keyValue: new Guid("c5d6e7f8-8e90-12df-2a3b-4c5d6e7f8091"));

            migrationBuilder.DeleteData(
                table: "Walk",
                keyColumn: "Id",
                keyValue: new Guid("d6e7f809-9f01-23e0-3b4c-5d6e7f8091a2"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("6f2a3f4e-8f1b-4c3d-9c3a-1e2b3c4d5e6f"));

            migrationBuilder.DeleteData(
                table: "Region",
                keyColumn: "Id",
                keyValue: new Guid("a3b4c5d6-6c78-90bd-0e1f-2a3b4c5d6e7f"));

            migrationBuilder.DeleteData(
                table: "Region",
                keyColumn: "Id",
                keyValue: new Guid("e1f1c2d3-4a56-789b-8c9d-0e1f2a3b4c5d"));

            migrationBuilder.DeleteData(
                table: "Region",
                keyColumn: "Id",
                keyValue: new Guid("f2a3b4c5-5b67-89ac-9d0e-1f2a3b4c5d6e"));
        }
    }
}
