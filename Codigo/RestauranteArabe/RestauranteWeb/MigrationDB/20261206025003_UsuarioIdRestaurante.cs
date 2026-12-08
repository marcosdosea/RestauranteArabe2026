using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestauranteWeb.MigrationDB
{
    /// <inheritdoc />
    public partial class UsuarioIdRestaurante : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<uint>(
                name: "IdRestaurante",
                table: "AspNetUsers",
                type: "int unsigned",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdRestaurante",
                table: "AspNetUsers");
        }
    }
}
