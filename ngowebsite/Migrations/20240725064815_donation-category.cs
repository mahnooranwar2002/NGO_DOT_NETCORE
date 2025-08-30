using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ngowebsite.Migrations
{
    /// <inheritdoc />
    public partial class donationcategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_niche",
                columns: table => new
                {
                    niche_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    niche_name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_niche", x => x.niche_id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_donate",
                columns: table => new
                {
                    donate_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    donate_amount = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    nic_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_donate", x => x.donate_id);
                    table.ForeignKey(
                        name: "FK_tbl_donate_tbl_niche_nic_id",
                        column: x => x.nic_id,
                        principalTable: "tbl_niche",
                        principalColumn: "niche_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_donate_nic_id",
                table: "tbl_donate",
                column: "nic_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_donate");

            migrationBuilder.DropTable(
                name: "tbl_niche");
        }
    }
}
