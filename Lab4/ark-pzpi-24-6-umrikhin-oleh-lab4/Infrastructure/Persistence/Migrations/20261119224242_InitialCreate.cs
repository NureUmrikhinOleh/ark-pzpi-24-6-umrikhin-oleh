using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HealthGear.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Company",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    ContactPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Company", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DeviceType",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Metric",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Metric", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TimeZone = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    IsBlocked = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_User_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Device",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    DeviceTypeId = table.Column<int>(type: "int", nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ConnectionStatus = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LastSeenAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TelemetryIntervalSec = table.Column<int>(type: "int", nullable: false),
                    ApiKeyHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Device", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Device_Company_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Company",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Device_DeviceType_DeviceTypeId",
                        column: x => x.DeviceTypeId,
                        principalTable: "DeviceType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ThresholdRule",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MetricId = table.Column<int>(type: "int", nullable: false),
                    DeviceTypeId = table.Column<int>(type: "int", nullable: false),
                    WarningValue = table.Column<decimal>(type: "decimal(12,4)", precision: 12, scale: 4, nullable: false),
                    CriticalValue = table.Column<decimal>(type: "decimal(12,4)", precision: 12, scale: 4, nullable: false),
                    DurationSec = table.Column<int>(type: "int", nullable: false),
                    Hysteresis = table.Column<decimal>(type: "decimal(12,4)", precision: 12, scale: 4, nullable: false),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ThresholdRule", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ThresholdRule_DeviceType_DeviceTypeId",
                        column: x => x.DeviceTypeId,
                        principalTable: "DeviceType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ThresholdRule_Metric_MetricId",
                        column: x => x.MetricId,
                        principalTable: "Metric",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Component",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ComponentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SerialNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    InstalledAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RemovedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Component", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Component_Device_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Device",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MeasurementNode",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    MetricId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeasurementNode", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeasurementNode_Device_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Device",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MeasurementNode_Metric_MetricId",
                        column: x => x.MetricId,
                        principalTable: "Metric",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ModeInterval",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    Mode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModeInterval", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModeInterval_Device_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Device",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ServiceCase",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    AssignedEngineerId = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Source = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Verdict = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    OpenedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClosedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceCase", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceCase_Device_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Device",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ServiceCase_User_AssignedEngineerId",
                        column: x => x.AssignedEngineerId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Measurement",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NodeId = table.Column<int>(type: "int", nullable: false),
                    Seq = table.Column<long>(type: "bigint", nullable: false),
                    MeasuredAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(12,4)", precision: 12, scale: 4, nullable: false),
                    IsValid = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Measurement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Measurement_MeasurementNode_NodeId",
                        column: x => x.NodeId,
                        principalTable: "MeasurementNode",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ComponentReplacement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceCaseId = table.Column<int>(type: "int", nullable: false),
                    OldComponentId = table.Column<int>(type: "int", nullable: false),
                    NewComponentId = table.Column<int>(type: "int", nullable: false),
                    ReplacedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComponentReplacement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComponentReplacement_Component_NewComponentId",
                        column: x => x.NewComponentId,
                        principalTable: "Component",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ComponentReplacement_Component_OldComponentId",
                        column: x => x.OldComponentId,
                        principalTable: "Component",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ComponentReplacement_ServiceCase_ServiceCaseId",
                        column: x => x.ServiceCaseId,
                        principalTable: "ServiceCase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DeviceEvent",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    RuleId = table.Column<int>(type: "int", nullable: true),
                    ServiceCaseId = table.Column<int>(type: "int", nullable: true),
                    EventType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceEvent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeviceEvent_Device_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Device",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DeviceEvent_ServiceCase_ServiceCaseId",
                        column: x => x.ServiceCaseId,
                        principalTable: "ServiceCase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DeviceEvent_ThresholdRule_RuleId",
                        column: x => x.RuleId,
                        principalTable: "ThresholdRule",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "DiagnosticSummary",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceCaseId = table.Column<int>(type: "int", nullable: false),
                    SummaryText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiagnosticSummary", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DiagnosticSummary_ServiceCase_ServiceCaseId",
                        column: x => x.ServiceCaseId,
                        principalTable: "ServiceCase",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SummaryReference",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SummaryId = table.Column<int>(type: "int", nullable: false),
                    DeviceEventId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SummaryReference", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SummaryReference_DeviceEvent_DeviceEventId",
                        column: x => x.DeviceEventId,
                        principalTable: "DeviceEvent",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SummaryReference_DiagnosticSummary_SummaryId",
                        column: x => x.SummaryId,
                        principalTable: "DiagnosticSummary",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Company",
                columns: new[] { "Id", "ContactEmail", "ContactPhone", "Name" },
                values: new object[] { 1, "contact@test-company.example", "+380000000000", "Test Company LLC" });

            migrationBuilder.InsertData(
                table: "DeviceType",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Rack-mounted server with active cooling", "Rack server" },
                    { 2, "Managed network switch", "Network switch" }
                });

            migrationBuilder.InsertData(
                table: "Metric",
                columns: new[] { "Id", "Code", "Name", "Unit" },
                values: new object[,]
                {
                    { 1, "TEMP", "Temperature", "°C" },
                    { 2, "VOLT", "Supply voltage", "V" },
                    { 3, "CURR", "Supply current", "A" },
                    { 4, "FAN", "Fan speed", "rpm" }
                });

            migrationBuilder.InsertData(
                table: "Device",
                columns: new[] { "Id", "ApiKeyHash", "CompanyId", "ConnectionStatus", "DeviceTypeId", "IsActive", "LastSeenAt", "Location", "Name", "SerialNumber", "TelemetryIntervalSec" },
                values: new object[] { 1, "52E29349779F0CE2F70C4DB4BE377E6DE999C69338D0C7F6B5B4228510A93E8D", 1, "Unknown", 1, true, null, "Server room 1", "Test server", "SRV-0001", 60 });

            migrationBuilder.InsertData(
                table: "ThresholdRule",
                columns: new[] { "Id", "CriticalValue", "DeviceTypeId", "DurationSec", "Hysteresis", "IsEnabled", "MetricId", "WarningValue" },
                values: new object[] { 1, 85m, 1, 60, 3m, true, 1, 70m });

            migrationBuilder.InsertData(
                table: "MeasurementNode",
                columns: new[] { "Id", "Code", "DeviceId", "MetricId" },
                values: new object[,]
                {
                    { 1, "T1", 1, 1 },
                    { 2, "V1", 1, 2 },
                    { 3, "I1", 1, 3 },
                    { 4, "F1", 1, 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Component_DeviceId",
                table: "Component",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_ComponentReplacement_NewComponentId",
                table: "ComponentReplacement",
                column: "NewComponentId");

            migrationBuilder.CreateIndex(
                name: "IX_ComponentReplacement_OldComponentId",
                table: "ComponentReplacement",
                column: "OldComponentId");

            migrationBuilder.CreateIndex(
                name: "IX_ComponentReplacement_ServiceCaseId",
                table: "ComponentReplacement",
                column: "ServiceCaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Device_ApiKeyHash",
                table: "Device",
                column: "ApiKeyHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Device_CompanyId",
                table: "Device",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Device_DeviceTypeId",
                table: "Device",
                column: "DeviceTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Device_SerialNumber",
                table: "Device",
                column: "SerialNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeviceEvent_DeviceId_StartedAt",
                table: "DeviceEvent",
                columns: new[] { "DeviceId", "StartedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_DeviceEvent_RuleId",
                table: "DeviceEvent",
                column: "RuleId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceEvent_ServiceCaseId",
                table: "DeviceEvent",
                column: "ServiceCaseId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceType_Name",
                table: "DeviceType",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DiagnosticSummary_ServiceCaseId",
                table: "DiagnosticSummary",
                column: "ServiceCaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Measurement_NodeId_MeasuredAt",
                table: "Measurement",
                columns: new[] { "NodeId", "MeasuredAt" });

            migrationBuilder.CreateIndex(
                name: "IX_MeasurementNode_DeviceId_Code",
                table: "MeasurementNode",
                columns: new[] { "DeviceId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MeasurementNode_MetricId",
                table: "MeasurementNode",
                column: "MetricId");

            migrationBuilder.CreateIndex(
                name: "IX_Metric_Code",
                table: "Metric",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ModeInterval_DeviceId_StartedAt",
                table: "ModeInterval",
                columns: new[] { "DeviceId", "StartedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ServiceCase_AssignedEngineerId",
                table: "ServiceCase",
                column: "AssignedEngineerId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceCase_DeviceId",
                table: "ServiceCase",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceCase_Status",
                table: "ServiceCase",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_SummaryReference_DeviceEventId",
                table: "SummaryReference",
                column: "DeviceEventId");

            migrationBuilder.CreateIndex(
                name: "IX_SummaryReference_SummaryId",
                table: "SummaryReference",
                column: "SummaryId");

            migrationBuilder.CreateIndex(
                name: "IX_ThresholdRule_DeviceTypeId_MetricId",
                table: "ThresholdRule",
                columns: new[] { "DeviceTypeId", "MetricId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ThresholdRule_MetricId",
                table: "ThresholdRule",
                column: "MetricId");

            migrationBuilder.CreateIndex(
                name: "IX_User_CompanyId",
                table: "User",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_User_Email",
                table: "User",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ComponentReplacement");

            migrationBuilder.DropTable(
                name: "Measurement");

            migrationBuilder.DropTable(
                name: "ModeInterval");

            migrationBuilder.DropTable(
                name: "SummaryReference");

            migrationBuilder.DropTable(
                name: "Component");

            migrationBuilder.DropTable(
                name: "MeasurementNode");

            migrationBuilder.DropTable(
                name: "DeviceEvent");

            migrationBuilder.DropTable(
                name: "DiagnosticSummary");

            migrationBuilder.DropTable(
                name: "ThresholdRule");

            migrationBuilder.DropTable(
                name: "ServiceCase");

            migrationBuilder.DropTable(
                name: "Metric");

            migrationBuilder.DropTable(
                name: "Device");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "DeviceType");

            migrationBuilder.DropTable(
                name: "Company");
        }
    }
}
