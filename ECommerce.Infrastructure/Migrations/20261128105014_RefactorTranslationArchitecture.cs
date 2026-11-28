using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RefactorTranslationArchitecture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Translations_LanguageId_Key",
                table: "Translations");

            migrationBuilder.DropColumn(
                name: "Key",
                table: "Translations");

            migrationBuilder.AddColumn<long>(
                name: "LanguageKeyId",
                table: "Translations",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "LanguageKeys",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LanguageKeys", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Translations_LanguageId_LanguageKeyId",
                table: "Translations",
                columns: new[] { "LanguageId", "LanguageKeyId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Translations_LanguageKeyId",
                table: "Translations",
                column: "LanguageKeyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Translations_LanguageKeys_LanguageKeyId",
                table: "Translations",
                column: "LanguageKeyId",
                principalTable: "LanguageKeys",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Translations_LanguageKeys_LanguageKeyId",
                table: "Translations");

            migrationBuilder.DropTable(
                name: "LanguageKeys");

            migrationBuilder.DropIndex(
                name: "IX_Translations_LanguageId_LanguageKeyId",
                table: "Translations");

            migrationBuilder.DropIndex(
                name: "IX_Translations_LanguageKeyId",
                table: "Translations");

            migrationBuilder.DropColumn(
                name: "LanguageKeyId",
                table: "Translations");

            migrationBuilder.AddColumn<string>(
                name: "Key",
                table: "Translations",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Translations_LanguageId_Key",
                table: "Translations",
                columns: new[] { "LanguageId", "Key" },
                unique: true);
        }
    }
}
