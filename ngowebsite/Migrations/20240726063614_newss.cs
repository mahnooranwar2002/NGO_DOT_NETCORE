using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ngowebsite.Migrations
{
    /// <inheritdoc />
    public partial class newss : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "crad_no",
                table: "tbl_donate",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "cvv",
                table: "tbl_donate",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "email",
                table: "tbl_donate",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "expiry_date",
                table: "tbl_donate",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "crad_no",
                table: "tbl_donate");

            migrationBuilder.DropColumn(
                name: "cvv",
                table: "tbl_donate");

            migrationBuilder.DropColumn(
                name: "email",
                table: "tbl_donate");

            migrationBuilder.DropColumn(
                name: "expiry_date",
                table: "tbl_donate");
        }
    }
}
