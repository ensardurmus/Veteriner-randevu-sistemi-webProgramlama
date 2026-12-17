using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace g231210064_veteriner.Migrations
{
    /// <inheritdoc />
    public partial class RandevuVeterinerDuzeltmeVeAsiVeteriner : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Randevular_Veterinerler_HizmetId",
                table: "Randevular");

            migrationBuilder.AddColumn<int>(
                name: "VeterinerId",
                table: "AsiKayitlari",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_VeterinerId",
                table: "Randevular",
                column: "VeterinerId");

            migrationBuilder.CreateIndex(
                name: "IX_AsiKayitlari_VeterinerId",
                table: "AsiKayitlari",
                column: "VeterinerId");

            migrationBuilder.AddForeignKey(
                name: "FK_AsiKayitlari_Veterinerler_VeterinerId",
                table: "AsiKayitlari",
                column: "VeterinerId",
                principalTable: "Veterinerler",
                principalColumn: "VeterinerId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Randevular_Veterinerler_VeterinerId",
                table: "Randevular",
                column: "VeterinerId",
                principalTable: "Veterinerler",
                principalColumn: "VeterinerId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AsiKayitlari_Veterinerler_VeterinerId",
                table: "AsiKayitlari");

            migrationBuilder.DropForeignKey(
                name: "FK_Randevular_Veterinerler_VeterinerId",
                table: "Randevular");

            migrationBuilder.DropIndex(
                name: "IX_Randevular_VeterinerId",
                table: "Randevular");

            migrationBuilder.DropIndex(
                name: "IX_AsiKayitlari_VeterinerId",
                table: "AsiKayitlari");

            migrationBuilder.DropColumn(
                name: "VeterinerId",
                table: "AsiKayitlari");

            migrationBuilder.AddForeignKey(
                name: "FK_Randevular_Veterinerler_HizmetId",
                table: "Randevular",
                column: "HizmetId",
                principalTable: "Veterinerler",
                principalColumn: "VeterinerId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
