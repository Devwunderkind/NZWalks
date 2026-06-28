using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NZWalks.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedingdataforDifficultiesandRegions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Difficulties",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("346c93b1-cf8f-4ec2-ac2d-c8c8ba48a583"), "Easy" },
                    { new Guid("66ce02f5-d20c-4f3d-ad8d-064431146da0"), "Medium" },
                    { new Guid("940cf117-4ec8-48c7-aada-4c4ac2083df7"), "Hard" }
                });

            migrationBuilder.InsertData(
                table: "Regions",
                columns: new[] { "Id", "Code", "Name", "RegionImageUrl" },
                values: new object[,]
                {
                    { new Guid("1d99545a-b34d-40f0-b95e-87d1f63ecef1"), "STL", "Southland", null },
                    { new Guid("2db5d163-5cf7-43df-8f2c-7c01a002f332"), "AKL", "Auckland", " https://upload.wikimedia.org/wikipedia/commons/4/48/Auckland_Skyline_from_Mt_Victoria.jpg" },
                    { new Guid("338415a2-a3ab-437d-959c-f2deb54ccb6d"), "NSN", "Nelson", "https://upload.wikimedia.org/wikipedia/commons/e/e8/Nelson_New_Zealand.jpg" },
                    { new Guid("42eade73-acdd-4a81-874a-da9d09f950b6"), "WGN", "Wellington", "https://upload.wikimedia.org/wikipedia/commons/4/4a/Wellington_New_Zealand_view_from_Mount_Victoria.jpg" },
                    { new Guid("d3ff74ff-9972-416e-8e3c-a1147f4fd7d8"), "NGN", "Nigeria", "https://upload.wikimedia.org/wikipedia/commons/5/5a/Lagos_Nigeria_Skyline.jpg" },
                    { new Guid("d74568fd-e5b5-4231-9238-8243b76d8c00"), "NTL", "Northland", "https://upload.wikimedia.org/wikipedia/commons/3/3c/Cape_Reinga_lighthouse_Northland_New_Zealand_06.jpg" },
                    { new Guid("e24249be-56fe-4ccf-898b-e8b3bee3439e"), "BOP", "Bay Of Plenty", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("346c93b1-cf8f-4ec2-ac2d-c8c8ba48a583"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("66ce02f5-d20c-4f3d-ad8d-064431146da0"));

            migrationBuilder.DeleteData(
                table: "Difficulties",
                keyColumn: "Id",
                keyValue: new Guid("940cf117-4ec8-48c7-aada-4c4ac2083df7"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("1d99545a-b34d-40f0-b95e-87d1f63ecef1"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("2db5d163-5cf7-43df-8f2c-7c01a002f332"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("338415a2-a3ab-437d-959c-f2deb54ccb6d"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("42eade73-acdd-4a81-874a-da9d09f950b6"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("d3ff74ff-9972-416e-8e3c-a1147f4fd7d8"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("d74568fd-e5b5-4231-9238-8243b76d8c00"));

            migrationBuilder.DeleteData(
                table: "Regions",
                keyColumn: "Id",
                keyValue: new Guid("e24249be-56fe-4ccf-898b-e8b3bee3439e"));
        }
    }
}
