using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NguyenVanThanh_231230903_de02.Migrations
{
    /// <inheritdoc />
    public partial class v1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NvtCatalog",
                columns: table => new
                {
                    hvtId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    hvtCateName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    hvtCatePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    hvtCateQty = table.Column<int>(type: "int", nullable: false),
                    hvtPicture = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    hvtCateActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NvtCatalog", x => x.hvtId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NvtCatalog");
        }
    }
}
