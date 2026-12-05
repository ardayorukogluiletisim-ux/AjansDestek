using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AjansDestek.Migrations
{
    /// <inheritdoc />
    public partial class TalepNotlariEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TalepNotlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Metin = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TeklifTalebiId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TalepNotlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TalepNotlari_TeklifTalepleri_TeklifTalebiId",
                        column: x => x.TeklifTalebiId,
                        principalTable: "TeklifTalepleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TalepNotlari_TeklifTalebiId",
                table: "TalepNotlari",
                column: "TeklifTalebiId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TalepNotlari");
        }
    }
}
