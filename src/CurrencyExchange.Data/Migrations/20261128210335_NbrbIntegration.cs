using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CurrencyExchange.Data.Migrations
{
    /// <inheritdoc />
    public partial class NbrbIntegration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "BuyMargin",
                table: "ExchangeRates",
                type: "decimal(5,4)",
                precision: 5,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "NbrbRate",
                table: "ExchangeRates",
                type: "decimal(18,6)",
                precision: 18,
                scale: 6,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "NbrbRateDate",
                table: "ExchangeRates",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "SellMargin",
                table: "ExchangeRates",
                type: "decimal(5,4)",
                precision: 5,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "BuyMarginPercent",
                table: "Currencies",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "RatePer",
                table: "Currencies",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<decimal>(
                name: "SellMarginPercent",
                table: "Currencies",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BuyMargin",
                table: "ExchangeRates");

            migrationBuilder.DropColumn(
                name: "NbrbRate",
                table: "ExchangeRates");

            migrationBuilder.DropColumn(
                name: "NbrbRateDate",
                table: "ExchangeRates");

            migrationBuilder.DropColumn(
                name: "SellMargin",
                table: "ExchangeRates");

            migrationBuilder.DropColumn(
                name: "BuyMarginPercent",
                table: "Currencies");

            migrationBuilder.DropColumn(
                name: "RatePer",
                table: "Currencies");

            migrationBuilder.DropColumn(
                name: "SellMarginPercent",
                table: "Currencies");
        }
    }
}
