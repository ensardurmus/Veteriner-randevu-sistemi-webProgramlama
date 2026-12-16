using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace g231210064_veteriner.Migrations
{
    /// <inheritdoc />
    public partial class HizmetDuzenlemesi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Hizmetler_Klinikler_KlinikId",
                table: "Hizmetler");

            migrationBuilder.AlterColumn<decimal>(
                name: "Ucret",
                table: "Hizmetler",
                type: "numeric(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(float),
                oldType: "real",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<int>(
                name: "KlinikId",
                table: "Hizmetler",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Hizmetler_Klinikler_KlinikId",
                table: "Hizmetler",
                column: "KlinikId",
                principalTable: "Klinikler",
                principalColumn: "KlinikId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Hizmetler_Klinikler_KlinikId",
                table: "Hizmetler");

            migrationBuilder.AlterColumn<float>(
                name: "Ucret",
                table: "Hizmetler",
                type: "real",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AlterColumn<int>(
                name: "KlinikId",
                table: "Hizmetler",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_Hizmetler_Klinikler_KlinikId",
                table: "Hizmetler",
                column: "KlinikId",
                principalTable: "Klinikler",
                principalColumn: "KlinikId");
        }
    }
}
