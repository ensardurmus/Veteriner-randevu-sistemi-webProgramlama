using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace g231210064_veteriner.Migrations
{
    /// <inheritdoc />
    public partial class KlinikAdresEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Adres",
                table: "Klinikler",
                type: "character varying(275)",
                maxLength: 275,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Adres",
                table: "Klinikler");
        }
    }
}
