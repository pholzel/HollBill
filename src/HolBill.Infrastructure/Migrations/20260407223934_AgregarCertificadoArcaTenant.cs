using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HolBill.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCertificadoArcaTenant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ArcaCertificadoPasswordEncriptado",
                table: "Tenants",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ArcaCertificadoPath",
                table: "Tenants",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ArcaCertificadoVencimiento",
                table: "Tenants",
                type: "timestamp",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ArcaConfigurado",
                table: "Tenants",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ArcaCertificadoPasswordEncriptado",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "ArcaCertificadoPath",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "ArcaCertificadoVencimiento",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "ArcaConfigurado",
                table: "Tenants");
        }
    }
}
