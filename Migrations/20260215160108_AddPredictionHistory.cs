using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarsCS.Migrations
{
    /// <inheritdoc />
    public partial class AddPredictionHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CarModels_BrandId_Name",
                table: "CarModels");

            migrationBuilder.DropIndex(
                name: "IX_Brands_Name",
                table: "Brands");

            migrationBuilder.CreateTable(
                name: "PredictionHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Manufacturer = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    FuelType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    GearBoxType = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    DriveWheels = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Wheel = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ProdYear = table.Column<float>(type: "real", nullable: false),
                    Mileage_km = table.Column<float>(type: "real", nullable: false),
                    EngineVolume = table.Column<float>(type: "real", nullable: false),
                    Levy = table.Column<float>(type: "real", nullable: false),
                    LeatherInterior = table.Column<float>(type: "real", nullable: false),
                    Cylinders = table.Column<float>(type: "real", nullable: false),
                    Doors = table.Column<float>(type: "real", nullable: false),
                    Airbags = table.Column<float>(type: "real", nullable: false),
                    Turbo = table.Column<float>(type: "real", nullable: false),
                    PredictedPrice = table.Column<float>(type: "real", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PredictionHistories", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CarModels_BrandId",
                table: "CarModels",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_PredictionHistories_CreatedAt",
                table: "PredictionHistories",
                column: "CreatedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PredictionHistories");

            migrationBuilder.DropIndex(
                name: "IX_CarModels_BrandId",
                table: "CarModels");

            migrationBuilder.CreateIndex(
                name: "IX_CarModels_BrandId_Name",
                table: "CarModels",
                columns: new[] { "BrandId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Brands_Name",
                table: "Brands",
                column: "Name",
                unique: true);
        }
    }
}
