using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GroceryListOrganizerProject.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryToGroceryItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "GroceryItems",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Category",
                table: "GroceryItems");
        }
    }
}
