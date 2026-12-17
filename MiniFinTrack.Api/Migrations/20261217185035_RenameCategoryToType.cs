using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniFinTrack.Api.Migrations
{
    /// <inheritdoc />
    public partial class RenameCategoryToType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Category",
                table: "Transactions",
                newName: "Type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Transactions",
                newName: "Category");
        }
    }
}
