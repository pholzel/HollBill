using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HolBill.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarMonedaDefaultTenant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "MonedaDefaultId",
                table: "Tenants",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tenants_MonedaDefaultId",
                table: "Tenants",
                column: "MonedaDefaultId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tenants_Monedas_MonedaDefaultId",
                table: "Tenants",
                column: "MonedaDefaultId",
                principalTable: "Monedas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tenants_Monedas_MonedaDefaultId",
                table: "Tenants");

            migrationBuilder.DropIndex(
                name: "IX_Tenants_MonedaDefaultId",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "MonedaDefaultId",
                table: "Tenants");
        }
    }
}
