using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ExamWeb_DangMinhNghia.Migrations
{
    /// <inheritdoc />
    public partial class TaoLuocDo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DiaNhacs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TuaCD = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    NgheSi = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TrongNuoc = table.Column<bool>(type: "bit", nullable: false),
                    GiaBan = table.Column<double>(type: "float", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiaNhacs", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "DiaNhacs",
                columns: new[] { "Id", "GiaBan", "NgheSi", "SoLuong", "TrongNuoc", "TuaCD" },
                values: new object[,]
                {
                    { 1, 105000.0, "Duy Khánh", 20, true, "CD Nỗi buồn gác trọ" },
                    { 2, 250000.0, "Lệ Quyên", 15, true, "CD Bài tình ca đêm" },
                    { 3, 230000.0, "BABYMONSTER", 10, false, "CD BABYMONSTER" },
                    { 4, 150000.0, "Hương Lan", 30, true, "CD Chuyện chúng mình" },
                    { 5, 27000.0, "Nhiều ca sĩ", 10, false, "CD Today's US-UK Hit" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DiaNhacs");
        }
    }
}
