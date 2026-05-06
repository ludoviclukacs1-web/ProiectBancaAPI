using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProiectBanca.Migrations
{
    /// <inheritdoc />
    public partial class newContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "utilizator",
                type: "TEXT",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Parola",
                table: "utilizator",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "utilizator");

            migrationBuilder.DropColumn(
                name: "Parola",
                table: "utilizator");
        }
    }
}
