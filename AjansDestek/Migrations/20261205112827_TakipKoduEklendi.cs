using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AjansDestek.Migrations
{
    /// <inheritdoc />
    public partial class TakipKoduEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TakipKodu",
                table: "TeklifTalepleri",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeklifTalepleri_TakipKodu",
                table: "TeklifTalepleri",
                column: "TakipKodu",
                unique: true,
                filter: "[TakipKodu] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TeklifTalepleri_TakipKodu",
                table: "TeklifTalepleri");

            migrationBuilder.DropColumn(
                name: "TakipKodu",
                table: "TeklifTalepleri");
        }
    }
}
