using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace g231210064_veteriner.Migrations
{
    /// <inheritdoc />
    public partial class EvcilHayvanSahipIliskisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_EvcilHayvanlar_SahipId",
                table: "EvcilHayvanlar",
                column: "SahipId");

            migrationBuilder.AddForeignKey(
                name: "FK_EvcilHayvanlar_AspNetUsers_SahipId",
                table: "EvcilHayvanlar",
                column: "SahipId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EvcilHayvanlar_AspNetUsers_SahipId",
                table: "EvcilHayvanlar");

            migrationBuilder.DropIndex(
                name: "IX_EvcilHayvanlar_SahipId",
                table: "EvcilHayvanlar");
        }
    }
}
