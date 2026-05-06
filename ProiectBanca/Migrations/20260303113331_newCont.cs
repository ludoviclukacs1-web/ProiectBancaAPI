using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProiectBanca.Migrations
{
    /// <inheritdoc />
    public partial class newCont : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Sold",
                table: "utilizator",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Sold",
                table: "utilizator");
        }
    }
}
