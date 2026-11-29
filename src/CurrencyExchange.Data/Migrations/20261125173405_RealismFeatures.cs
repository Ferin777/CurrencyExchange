using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CurrencyExchange.Data.Migrations
{
    /// <inheritdoc />
    public partial class RealismFeatures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DisplayName",
                table: "Roles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsVoided",
                table: "Operations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "VoidReason",
                table: "Operations",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VoidedAt",
                table: "Operations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VoidedByUserId",
                table: "Operations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Clients",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateIndex(
                name: "IX_Operations_IsVoided",
                table: "Operations",
                column: "IsVoided");

            migrationBuilder.CreateIndex(
                name: "IX_Operations_VoidedByUserId",
                table: "Operations",
                column: "VoidedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_Users_VoidedByUserId",
                table: "Operations",
                column: "VoidedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Operations_Users_VoidedByUserId",
                table: "Operations");

            migrationBuilder.DropIndex(
                name: "IX_Operations_IsVoided",
                table: "Operations");

            migrationBuilder.DropIndex(
                name: "IX_Operations_VoidedByUserId",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "DisplayName",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "IsVoided",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "VoidReason",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "VoidedAt",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "VoidedByUserId",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Clients");
        }
    }
}
