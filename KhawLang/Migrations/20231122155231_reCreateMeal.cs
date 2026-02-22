using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KhawLang.Migrations
{
    /// <inheritdoc />
    public partial class reCreateMeal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Amount",
                table: "Meals");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Amount",
                table: "Meals",
                type: "int",
                nullable: true);
        }
    }
}
