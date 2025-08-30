using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ngowebsite.Migrations
{
    /// <inheritdoc />
    public partial class amna : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "text",
                table: "tbl_career",
                newName: "image");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "image",
                table: "tbl_career",
                newName: "text");
        }
    }
}
