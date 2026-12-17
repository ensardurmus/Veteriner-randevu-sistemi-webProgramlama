using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace g231210064_veteriner.Migrations
{
    /// <inheritdoc />
    public partial class TablolariDuzenleme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Müsaitlikler_Veterimerler_VeterinerId",
                table: "Müsaitlikler");

            migrationBuilder.DropForeignKey(
                name: "FK_Randevular_Veterimerler_HizmetId",
                table: "Randevular");

            migrationBuilder.DropForeignKey(
                name: "FK_Veterimerler_AspNetUsers_UserId",
                table: "Veterimerler");

            migrationBuilder.DropForeignKey(
                name: "FK_Veterimerler_Klinikler_KlinikId",
                table: "Veterimerler");

            migrationBuilder.DropForeignKey(
                name: "FK_VeterinerHizmetleri_Veterimerler_VeterinerId",
                table: "VeterinerHizmetleri");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Veterimerler",
                table: "Veterimerler");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Müsaitlikler",
                table: "Müsaitlikler");

            migrationBuilder.RenameTable(
                name: "Veterimerler",
                newName: "Veterinerler");

            migrationBuilder.RenameTable(
                name: "Müsaitlikler",
                newName: "Musaitlikler");

            migrationBuilder.RenameIndex(
                name: "IX_Veterimerler_UserId",
                table: "Veterinerler",
                newName: "IX_Veterinerler_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Veterimerler_KlinikId",
                table: "Veterinerler",
                newName: "IX_Veterinerler_KlinikId");

            migrationBuilder.RenameColumn(
                name: "MusaitGun",
                table: "Musaitlikler",
                newName: "Gun");

            migrationBuilder.RenameIndex(
                name: "IX_Müsaitlikler_VeterinerId",
                table: "Musaitlikler",
                newName: "IX_Musaitlikler_VeterinerId");

            migrationBuilder.AlterColumn<int>(
                name: "VeterinerId",
                table: "Musaitlikler",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Veterinerler",
                table: "Veterinerler",
                column: "VeterinerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Musaitlikler",
                table: "Musaitlikler",
                column: "MusaitlikId");

            migrationBuilder.AddForeignKey(
                name: "FK_Musaitlikler_Veterinerler_VeterinerId",
                table: "Musaitlikler",
                column: "VeterinerId",
                principalTable: "Veterinerler",
                principalColumn: "VeterinerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Randevular_Veterinerler_HizmetId",
                table: "Randevular",
                column: "HizmetId",
                principalTable: "Veterinerler",
                principalColumn: "VeterinerId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VeterinerHizmetleri_Veterinerler_VeterinerId",
                table: "VeterinerHizmetleri",
                column: "VeterinerId",
                principalTable: "Veterinerler",
                principalColumn: "VeterinerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Veterinerler_AspNetUsers_UserId",
                table: "Veterinerler",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Veterinerler_Klinikler_KlinikId",
                table: "Veterinerler",
                column: "KlinikId",
                principalTable: "Klinikler",
                principalColumn: "KlinikId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Musaitlikler_Veterinerler_VeterinerId",
                table: "Musaitlikler");

            migrationBuilder.DropForeignKey(
                name: "FK_Randevular_Veterinerler_HizmetId",
                table: "Randevular");

            migrationBuilder.DropForeignKey(
                name: "FK_VeterinerHizmetleri_Veterinerler_VeterinerId",
                table: "VeterinerHizmetleri");

            migrationBuilder.DropForeignKey(
                name: "FK_Veterinerler_AspNetUsers_UserId",
                table: "Veterinerler");

            migrationBuilder.DropForeignKey(
                name: "FK_Veterinerler_Klinikler_KlinikId",
                table: "Veterinerler");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Veterinerler",
                table: "Veterinerler");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Musaitlikler",
                table: "Musaitlikler");

            migrationBuilder.RenameTable(
                name: "Veterinerler",
                newName: "Veterimerler");

            migrationBuilder.RenameTable(
                name: "Musaitlikler",
                newName: "Müsaitlikler");

            migrationBuilder.RenameIndex(
                name: "IX_Veterinerler_UserId",
                table: "Veterimerler",
                newName: "IX_Veterimerler_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Veterinerler_KlinikId",
                table: "Veterimerler",
                newName: "IX_Veterimerler_KlinikId");

            migrationBuilder.RenameColumn(
                name: "Gun",
                table: "Müsaitlikler",
                newName: "MusaitGun");

            migrationBuilder.RenameIndex(
                name: "IX_Musaitlikler_VeterinerId",
                table: "Müsaitlikler",
                newName: "IX_Müsaitlikler_VeterinerId");

            migrationBuilder.AlterColumn<int>(
                name: "VeterinerId",
                table: "Müsaitlikler",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Veterimerler",
                table: "Veterimerler",
                column: "VeterinerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Müsaitlikler",
                table: "Müsaitlikler",
                column: "MusaitlikId");

            migrationBuilder.AddForeignKey(
                name: "FK_Müsaitlikler_Veterimerler_VeterinerId",
                table: "Müsaitlikler",
                column: "VeterinerId",
                principalTable: "Veterimerler",
                principalColumn: "VeterinerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Randevular_Veterimerler_HizmetId",
                table: "Randevular",
                column: "HizmetId",
                principalTable: "Veterimerler",
                principalColumn: "VeterinerId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Veterimerler_AspNetUsers_UserId",
                table: "Veterimerler",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Veterimerler_Klinikler_KlinikId",
                table: "Veterimerler",
                column: "KlinikId",
                principalTable: "Klinikler",
                principalColumn: "KlinikId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_VeterinerHizmetleri_Veterimerler_VeterinerId",
                table: "VeterinerHizmetleri",
                column: "VeterinerId",
                principalTable: "Veterimerler",
                principalColumn: "VeterinerId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
