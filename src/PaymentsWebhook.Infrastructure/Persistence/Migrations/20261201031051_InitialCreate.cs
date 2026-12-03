using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PaymentsWebhook.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261201031051_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "orders",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false),
                TotalAmount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                AmountPaid = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_orders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "processed_events",
            columns: table => new
            {
                EventId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                OrderId = table.Column<int>(type: "integer", nullable: false),
                Amount = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                PaymentStatus = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                State = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                ReceivedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ProcessedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                FailedAttempts = table.Column<int>(type: "integer", nullable: false),
                LastError = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_processed_events", x => new { x.EventId, x.OrderId });
                table.ForeignKey(
                    name: "FK_processed_events_orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "orders",
            columns: new[] { "Id", "AmountPaid", "Status", "TotalAmount", "Version" },
            values: new object[,]
            {
                { 1042, 0m, "Pending", 500.00m, 0 },
                { 1043, 0m, "Pending", 200.00m, 0 },
                { 1044, 0m, "Pending", 120.00m, 0 },
                { 1045, 100.00m, "PartiallyPaid", 300.00m, 1 },
                { 1046, 90.00m, "Paid", 90.00m, 1 }
            });

        migrationBuilder.InsertData(
            table: "processed_events",
            columns: new[] { "EventId", "OrderId", "Amount", "FailedAttempts", "LastError", "PaymentStatus", "ProcessedAtUtc", "ReceivedAtUtc", "State", "Version" },
            values: new object[,]
            {
                { "evt_seed_001", 1045, 100.00m, 0, null, "Approved", new DateTimeOffset(new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Processed", 1 },
                { "evt_seed_002", 1046, 90.00m, 0, null, "Approved", new DateTimeOffset(new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Processed", 1 },
                { "evt_seed_003", 1046, 90.00m, 0, null, "Rejected", new DateTimeOffset(new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Processed", 1 }
            });

        migrationBuilder.CreateIndex(
            name: "IX_processed_events_OrderId",
            table: "processed_events",
            column: "OrderId");

        migrationBuilder.CreateIndex(
            name: "IX_processed_events_State_ReceivedAtUtc",
            table: "processed_events",
            columns: new[] { "State", "ReceivedAtUtc" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "processed_events");

        migrationBuilder.DropTable(
            name: "orders");
    }
}
