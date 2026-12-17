using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace g231210064_veteriner.Migrations
{
    /// <inheritdoc />
    public partial class McpAnahtariEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "McpAnahtarHash",
                table: "AspNetUsers",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "McpAnahtarHash",
                table: "AspNetUsers");
        }
    }
}
