using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWeatherReportRecordedAtUtc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "RecordedAtUtc",
                table: "WeatherReports",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_WeatherReports_DistrictId_RecordedAtUtc",
                table: "WeatherReports",
                columns: new[] { "DistrictId", "RecordedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_WeatherReports_RecordedAtUtc",
                table: "WeatherReports",
                column: "RecordedAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WeatherReports_DistrictId_RecordedAtUtc",
                table: "WeatherReports");

            migrationBuilder.DropIndex(
                name: "IX_WeatherReports_RecordedAtUtc",
                table: "WeatherReports");

            migrationBuilder.DropColumn(
                name: "RecordedAtUtc",
                table: "WeatherReports");
        }
    }
}
