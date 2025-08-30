using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ngowebsite.Migrations
{
    /// <inheritdoc />
    public partial class tablengo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_ngo",
                columns: table => new
                {
                    ngo_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ngo_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ngo_contact = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ngo_description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ngo_image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ngo_url = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_ngo", x => x.ngo_id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_ngo");
        }
    }
}
