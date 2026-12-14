using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Infrastructure.Migrations
{
    public partial class OneToManyConfiguration : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Districts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Title = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySQL:Charset", "utf8mb4"),
                    Latitude = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySQL:Charset", "utf8mb4"),
                    Longitude = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySQL:Charset", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Districts", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WeatherReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    DistrictId = table.Column<int>(type: "int", nullable: false),
                    WeatherId = table.Column<int>(type: "int", nullable: false),
                    Main = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySQL:Charset", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySQL:Charset", "utf8mb4"),
                    Icon = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySQL:Charset", "utf8mb4"),
                    Temp = table.Column<float>(type: "float", nullable: false),
                    FeelsLike = table.Column<float>(type: "float", nullable: false),
                    TempMin = table.Column<float>(type: "float", nullable: false),
                    TempMax = table.Column<float>(type: "float", nullable: false),
                    Pressure = table.Column<float>(type: "float", nullable: false),
                    Humidity = table.Column<float>(type: "float", nullable: false),
                    SeaLevel = table.Column<float>(type: "float", nullable: false),
                    GroundLevel = table.Column<float>(type: "float", nullable: false),
                    WindSpeed = table.Column<float>(type: "float", nullable: false),
                    WindDegree = table.Column<float>(type: "float", nullable: false),
                    WindGust = table.Column<float>(type: "float", nullable: false),
                    Clouds = table.Column<float>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeatherReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WeatherReports_Districts_DistrictId",
                        column: x => x.DistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_WeatherReports_DistrictId",
                table: "WeatherReports",
                column: "DistrictId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WeatherReports");

            migrationBuilder.DropTable(
                name: "Districts");
        }
    }
}
