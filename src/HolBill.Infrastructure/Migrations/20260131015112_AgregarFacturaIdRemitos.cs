using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HolBill.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarFacturaIdRemitos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "FacturaId",
                table: "Comprobantes",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comprobantes_FacturaId",
                table: "Comprobantes",
                column: "FacturaId",
                filter: "\"FacturaId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Comprobantes_RemitosPendientes",
                table: "Comprobantes",
                columns: new[] { "TenantId", "ClienteId", "TipoComprobante", "FacturaId" },
                filter: "\"TipoComprobante\" = 'RX' AND \"FacturaId\" IS NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Comprobantes_Comprobantes_FacturaId",
                table: "Comprobantes",
                column: "FacturaId",
                principalTable: "Comprobantes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comprobantes_Comprobantes_FacturaId",
                table: "Comprobantes");

            migrationBuilder.DropIndex(
                name: "IX_Comprobantes_FacturaId",
                table: "Comprobantes");

            migrationBuilder.DropIndex(
                name: "IX_Comprobantes_RemitosPendientes",
                table: "Comprobantes");

            migrationBuilder.DropColumn(
                name: "FacturaId",
                table: "Comprobantes");
        }
    }
}
