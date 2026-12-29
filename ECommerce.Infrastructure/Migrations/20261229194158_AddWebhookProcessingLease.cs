using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWebhookProcessingLease : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AttemptCount",
                table: "RazorpayWebhookEvents",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "GatewayPaymentId",
                table: "RazorpayWebhookEvents",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastErrorKey",
                table: "RazorpayWebhookEvents",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextAttemptAtUtc",
                table: "RazorpayWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ProcessingStartedAtUtc",
                table: "RazorpayWebhookEvents",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RazorpayWebhookEvents_Status_NextAttemptAtUtc",
                table: "RazorpayWebhookEvents",
                columns: new[] { "Status", "NextAttemptAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RazorpayWebhookEvents_Status_NextAttemptAtUtc",
                table: "RazorpayWebhookEvents");

            migrationBuilder.DropColumn(
                name: "AttemptCount",
                table: "RazorpayWebhookEvents");

            migrationBuilder.DropColumn(
                name: "GatewayPaymentId",
                table: "RazorpayWebhookEvents");

            migrationBuilder.DropColumn(
                name: "LastErrorKey",
                table: "RazorpayWebhookEvents");

            migrationBuilder.DropColumn(
                name: "NextAttemptAtUtc",
                table: "RazorpayWebhookEvents");

            migrationBuilder.DropColumn(
                name: "ProcessingStartedAtUtc",
                table: "RazorpayWebhookEvents");
        }
    }
}
