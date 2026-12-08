using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestauranteWeb.MigrationDB
{
    /// <inheritdoc />
    public partial class AddNomeToUsuarioIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "AspNetUsers",
                newName: "Nome");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "AspNetUsers",
                newName: "Name");
        }
    }
}
