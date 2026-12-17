using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace g231210064_veteriner.Migrations
{
    /// <inheritdoc />
    public partial class VeterinerDuzenlemesi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Veterimerler",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VeterinerId",
                table: "Müsaitlikler",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Veterimerler_UserId",
                table: "Veterimerler",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Müsaitlikler_VeterinerId",
                table: "Müsaitlikler",
                column: "VeterinerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Müsaitlikler_Veterimerler_VeterinerId",
                table: "Müsaitlikler",
                column: "VeterinerId",
                principalTable: "Veterimerler",
                principalColumn: "VeterinerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Veterimerler_AspNetUsers_UserId",
                table: "Veterimerler",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Müsaitlikler_Veterimerler_VeterinerId",
                table: "Müsaitlikler");

            migrationBuilder.DropForeignKey(
                name: "FK_Veterimerler_AspNetUsers_UserId",
                table: "Veterimerler");

            migrationBuilder.DropIndex(
                name: "IX_Veterimerler_UserId",
                table: "Veterimerler");

            migrationBuilder.DropIndex(
                name: "IX_Müsaitlikler_VeterinerId",
                table: "Müsaitlikler");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Veterimerler");

            migrationBuilder.DropColumn(
                name: "VeterinerId",
                table: "Müsaitlikler");
        }
    }
}
