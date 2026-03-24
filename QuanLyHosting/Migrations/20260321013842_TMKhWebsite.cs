using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyHosting.Migrations
{
    /// <inheritdoc />
    public partial class TMKhWebsite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GoiHostingID",
                table: "Website",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayDangKy",
                table: "Website",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayHetHan",
                table: "Website",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrangThai",
                table: "Website",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DiaChi",
                table: "KhachHang",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Website_GoiHostingID",
                table: "Website",
                column: "GoiHostingID");

            migrationBuilder.AddForeignKey(
                name: "FK_Website_GoiHosting_GoiHostingID",
                table: "Website",
                column: "GoiHostingID",
                principalTable: "GoiHosting",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Website_GoiHosting_GoiHostingID",
                table: "Website");

            migrationBuilder.DropIndex(
                name: "IX_Website_GoiHostingID",
                table: "Website");

            migrationBuilder.DropColumn(
                name: "GoiHostingID",
                table: "Website");

            migrationBuilder.DropColumn(
                name: "NgayDangKy",
                table: "Website");

            migrationBuilder.DropColumn(
                name: "NgayHetHan",
                table: "Website");

            migrationBuilder.DropColumn(
                name: "TrangThai",
                table: "Website");

            migrationBuilder.DropColumn(
                name: "DiaChi",
                table: "KhachHang");
        }
    }
}
