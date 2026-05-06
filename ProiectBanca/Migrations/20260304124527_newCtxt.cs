using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProiectBanca.Migrations
{
    /// <inheritdoc />
    public partial class newCtxt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "SoldEuro",
                table: "utilizator",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SoldLireSterline",
                table: "utilizator",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SoldEuro",
                table: "utilizator");

            migrationBuilder.DropColumn(
                name: "SoldLireSterline",
                table: "utilizator");
        }
    }
}
