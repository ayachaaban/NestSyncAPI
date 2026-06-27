using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NestSyncAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddReportExtras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DiapersJson",
                table: "DailyReports",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ItemsNeededJson",
                table: "DailyReports",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NapFrom",
                table: "DailyReports",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NapNotes",
                table: "DailyReports",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NapTo",
                table: "DailyReports",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiapersJson",
                table: "DailyReports");

            migrationBuilder.DropColumn(
                name: "ItemsNeededJson",
                table: "DailyReports");

            migrationBuilder.DropColumn(
                name: "NapFrom",
                table: "DailyReports");

            migrationBuilder.DropColumn(
                name: "NapNotes",
                table: "DailyReports");

            migrationBuilder.DropColumn(
                name: "NapTo",
                table: "DailyReports");
        }
    }
}
