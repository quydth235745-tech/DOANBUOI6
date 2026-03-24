using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyHosting.Migrations
{
    /// <inheritdoc />
    public partial class ChanceTM : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NhaCungCap",
                table: "TenMien");

            migrationBuilder.AddColumn<int>(
                name: "NhaCungCapID",
                table: "TenMien",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_TenMien_NhaCungCapID",
                table: "TenMien",
                column: "NhaCungCapID");

            migrationBuilder.AddForeignKey(
                name: "FK_TenMien_NhaCungCap_NhaCungCapID",
                table: "TenMien",
                column: "NhaCungCapID",
                principalTable: "NhaCungCap",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TenMien_NhaCungCap_NhaCungCapID",
                table: "TenMien");

            migrationBuilder.DropIndex(
                name: "IX_TenMien_NhaCungCapID",
                table: "TenMien");

            migrationBuilder.DropColumn(
                name: "NhaCungCapID",
                table: "TenMien");

            migrationBuilder.AddColumn<string>(
                name: "NhaCungCap",
                table: "TenMien",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
