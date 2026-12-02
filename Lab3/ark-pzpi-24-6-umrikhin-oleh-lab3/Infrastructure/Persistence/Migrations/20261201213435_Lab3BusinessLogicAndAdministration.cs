using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HealthGear.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Lab3BusinessLogicAndAdministration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "User",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<string>(
                name: "Language",
                table: "User",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                defaultValue: "uk");

            migrationBuilder.AddColumn<string>(
                name: "UnitSystem",
                table: "User",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Metric");

            migrationBuilder.AddColumn<string>(
                name: "GeneratedBy",
                table: "DiagnosticSummary",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "rule-based");

            migrationBuilder.CreateTable(
                name: "SystemSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    AutoCreateServiceCases = table.Column<bool>(type: "bit", nullable: false),
                    OfflineAfterMissedIntervals = table.Column<int>(type: "int", nullable: false),
                    MeasurementRetentionDays = table.Column<int>(type: "int", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemSettings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "SystemSettings",
                columns: new[] { "Id", "AutoCreateServiceCases", "MeasurementRetentionDays", "OfflineAfterMissedIntervals", "UpdatedAt" },
                values: new object[] { 1, true, 365, 3, new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "CompanyId", "Email", "FullName", "IsBlocked", "Language", "PasswordHash", "Role", "TimeZone", "Type" },
                values: new object[,]
                {
                    { 1, null, "manager@healthgear.example", "Olena Manager", false, "uk", "PBKDF2-SHA256$100000$aGctc2VlZC1tYW5hZ2VyIQ==$MFJnD4ceLQewFxcWKc/Q1u/1jPfLO72iAg0H7zkEZkU=", "Manager", "Europe/Kyiv", "Staff" },
                    { 2, null, "engineer@healthgear.example", "Ivan Engineer", false, "uk", "PBKDF2-SHA256$100000$aGctc2VlZC1lbmdpbmVlcg==$WnrDdDNoIJ3NgsW/hTzpp1f/rsP75SITITLnzMuONKs=", "Engineer", "Europe/Kyiv", "Staff" }
                });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "CompanyId", "Email", "FullName", "IsBlocked", "Language", "PasswordHash", "Role", "TimeZone", "Type", "UnitSystem" },
                values: new object[] { 3, 1, "client@test-company.example", "John Client", false, "en", "PBKDF2-SHA256$100000$aGctc2VlZC1jbGllbnQhIQ==$NwZJHtH98B1ker19k7Bq+oH2ait8WjfiwEsIIH3gEKo=", "Client", "America/New_York", "CompanyRepresentative", "Imperial" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SystemSettings");

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "Language",
                table: "User");

            migrationBuilder.DropColumn(
                name: "UnitSystem",
                table: "User");

            migrationBuilder.DropColumn(
                name: "GeneratedBy",
                table: "DiagnosticSummary");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "User",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);
        }
    }
}
