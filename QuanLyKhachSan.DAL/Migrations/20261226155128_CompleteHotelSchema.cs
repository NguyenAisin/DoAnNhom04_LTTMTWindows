using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyKhachSan.DAL.Migrations
{
    /// <inheritdoc />
    public partial class CompleteHotelSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Giữ ngày nhận thực tế nếu CSDL cũ đã chạy script 05.
            migrationBuilder.Sql("""
                DROP INDEX IF EXISTS IX_HoaDon_MaPhong_MaPDP ON dbo.HoaDon;
                IF COL_LENGTH('dbo.CTPhieuDatPhong','NgayNhanThucTe') IS NULL
                BEGIN
                    ALTER TABLE dbo.CTPhieuDatPhong ADD NgayNhanThucTe date NULL;
                    EXEC(N'UPDATE c SET NgayNhanThucTe=p.NgayNhanPhong
                        FROM dbo.CTPhieuDatPhong c JOIN dbo.PhieuDatPhong p ON p.MaPDP=c.MaPDP
                        WHERE p.NgayNhanPhong <= CAST(GETDATE() AS date)');
                END
                ALTER TABLE dbo.Phong DROP CONSTRAINT IF EXISTS CK_Phong_DonGia;
                ALTER TABLE dbo.Phong DROP CONSTRAINT IF EXISTS CK_Phong_SoNguoiO;
                ALTER TABLE dbo.PhieuThuDV DROP CONSTRAINT IF EXISTS CK_PhieuThuDV_ThanhTien;
                ALTER TABLE dbo.PhieuSuDung DROP CONSTRAINT IF EXISTS CK_PhieuSuDung_SL;
                ALTER TABLE dbo.PhieuDenBu DROP CONSTRAINT IF EXISTS CK_PhieuDenBu_ThanhTien;
                ALTER TABLE dbo.PhieuDatPhong DROP CONSTRAINT IF EXISTS CK_PhieuDatPhong_HopLe;
                ALTER TABLE dbo.HoaDon DROP CONSTRAINT IF EXISTS CK_HoaDon_ThanhTien;
                ALTER TABLE dbo.DichVu DROP CONSTRAINT IF EXISTS CK_DichVu_DonGia;
                ALTER TABLE dbo.CTPhieuSuDung DROP CONSTRAINT IF EXISTS CK_CTPhieuSuDung_SL_DonGia;
                """);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Phong_DonGia",
                table: "Phong",
                sql: "DonGia IS NULL OR DonGia >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Phong_SoNguoiO",
                table: "Phong",
                sql: "SoNguoiO IS NULL OR SoNguoiO >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PhieuThuDV_ThanhTien",
                table: "PhieuThuDV",
                sql: "ThanhTien IS NULL OR ThanhTien >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PhieuSuDung_SL",
                table: "PhieuSuDung",
                sql: "SL IS NULL OR SL >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PhieuDenBu_ThanhTien",
                table: "PhieuDenBu",
                sql: "ThanhTien IS NULL OR ThanhTien >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PhieuDatPhong_HopLe",
                table: "PhieuDatPhong",
                sql: "(TienCoc IS NULL OR TienCoc >= 0) AND (NgayNhanPhong IS NULL OR NgayTraPhong IS NULL OR NgayTraPhong > NgayNhanPhong)");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDon_MaPhong_MaPDP",
                table: "HoaDon",
                columns: new[] { "MaPhong", "MaPDP" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_HoaDon_ThanhTien",
                table: "HoaDon",
                sql: "(DonGia IS NULL OR DonGia >= 0) AND (ThanhTien IS NULL OR ThanhTien >= 0)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_DichVu_DonGia",
                table: "DichVu",
                sql: "DonGia IS NULL OR DonGia >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_CTPhieuSuDung_SL_DonGia",
                table: "CTPhieuSuDung",
                sql: "(SL IS NULL OR SL > 0) AND (DonGia IS NULL OR DonGia >= 0)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Phong_DonGia",
                table: "Phong");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Phong_SoNguoiO",
                table: "Phong");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PhieuThuDV_ThanhTien",
                table: "PhieuThuDV");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PhieuSuDung_SL",
                table: "PhieuSuDung");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PhieuDenBu_ThanhTien",
                table: "PhieuDenBu");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PhieuDatPhong_HopLe",
                table: "PhieuDatPhong");

            migrationBuilder.DropIndex(
                name: "IX_HoaDon_MaPhong_MaPDP",
                table: "HoaDon");

            migrationBuilder.DropCheckConstraint(
                name: "CK_HoaDon_ThanhTien",
                table: "HoaDon");

            migrationBuilder.DropCheckConstraint(
                name: "CK_DichVu_DonGia",
                table: "DichVu");

            migrationBuilder.DropCheckConstraint(
                name: "CK_CTPhieuSuDung_SL_DonGia",
                table: "CTPhieuSuDung");

            migrationBuilder.DropColumn(
                name: "NgayNhanThucTe",
                table: "CTPhieuDatPhong");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDon_MaPhong_MaPDP",
                table: "HoaDon",
                columns: new[] { "MaPhong", "MaPDP" });
        }
    }
}
