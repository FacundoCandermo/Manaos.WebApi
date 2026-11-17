using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Manaos.WebApi.Migrations
{
    /// <inheritdoc />
    public partial class AgregaBodegaDestinoMovimiento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdBodegaDestino",
                table: "MovimientosStock",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovimientosStock_IdBodegaDestino",
                table: "MovimientosStock",
                column: "IdBodegaDestino");

            migrationBuilder.AddForeignKey(
                name: "FK_MovimientosStock_Bodegas_IdBodegaDestino",
                table: "MovimientosStock",
                column: "IdBodegaDestino",
                principalTable: "Bodegas",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MovimientosStock_Bodegas_IdBodegaDestino",
                table: "MovimientosStock");

            migrationBuilder.DropIndex(
                name: "IX_MovimientosStock_IdBodegaDestino",
                table: "MovimientosStock");

            migrationBuilder.DropColumn(
                name: "IdBodegaDestino",
                table: "MovimientosStock");
        }
    }
}
