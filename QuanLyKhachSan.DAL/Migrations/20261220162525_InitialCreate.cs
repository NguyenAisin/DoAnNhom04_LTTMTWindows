using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyKhachSan.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DichVu",
                columns: table => new
                {
                    MaDV = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    TenDV = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DVT = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DonGia = table.Column<decimal>(type: "decimal(18,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_DichVu", x => x.MaDV);
                });

            migrationBuilder.CreateTable(
                name: "KhachHang",
                columns: table => new
                {
                    MaKH = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    TenKH = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SDT = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_KhachHang", x => x.MaKH);
                });

            migrationBuilder.CreateTable(
                name: "KhuVuc",
                columns: table => new
                {
                    MaKV = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    TenKV = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_KhuVuc", x => x.MaKV);
                });

            migrationBuilder.CreateTable(
                name: "LoaiTN",
                columns: table => new
                {
                    MaLoai = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    TenLoai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_LoaiTN", x => x.MaLoai);
                });

            migrationBuilder.CreateTable(
                name: "NhanVien",
                columns: table => new
                {
                    MaNV = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SDT = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_NhanVien", x => x.MaNV);
                });

            migrationBuilder.CreateTable(
                name: "PhieuDatPhong",
                columns: table => new
                {
                    MaPDP = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    SoPDP = table.Column<int>(type: "int", nullable: true),
                    NgayNhanPhong = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NgayTraPhong = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TienCoc = table.Column<decimal>(type: "decimal(18,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_PhieuDatPhong", x => x.MaPDP);
                });

            migrationBuilder.CreateTable(
                name: "PhieuSuDung",
                columns: table => new
                {
                    MaPhieuSD = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    NgayLap = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SL = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_PhieuSuDung", x => x.MaPhieuSD);
                });

            migrationBuilder.CreateTable(
                name: "Phong",
                columns: table => new
                {
                    MaPhong = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    SoPhong = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SoNguoiO = table.Column<int>(type: "int", nullable: true),
                    DonGia = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    MaKV = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_Phong", x => x.MaPhong);
                    table.ForeignKey(
                        name: "Relationship4",
                        column: x => x.MaKV,
                        principalTable: "KhuVuc",
                        principalColumn: "MaKV",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TienNghi",
                columns: table => new
                {
                    MaTN = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    TenTN = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    STT = table.Column<int>(type: "int", nullable: true),
                    MaLoai = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_TienNghi", x => x.MaTN);
                    table.ForeignKey(
                        name: "Relationship8",
                        column: x => x.MaLoai,
                        principalTable: "LoaiTN",
                        principalColumn: "MaLoai",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CTPhieuSuDung",
                columns: table => new
                {
                    MaPhieuSD = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    MaDV = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    SL = table.Column<int>(type: "int", nullable: true),
                    DonGia = table.Column<decimal>(type: "decimal(18,0)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_CTPhieuSuDung", x => new { x.MaPhieuSD, x.MaDV });
                    table.ForeignKey(
                        name: "Relationship13",
                        column: x => x.MaPhieuSD,
                        principalTable: "PhieuSuDung",
                        principalColumn: "MaPhieuSD",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "Relationship14",
                        column: x => x.MaDV,
                        principalTable: "DichVu",
                        principalColumn: "MaDV",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhieuThuDV",
                columns: table => new
                {
                    MaPhieuThu = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    NgayThu = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThanhTien = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    MaPhieuSD = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_PhieuThuDV", x => x.MaPhieuThu);
                    table.ForeignKey(
                        name: "Relationship15",
                        column: x => x.MaPhieuSD,
                        principalTable: "PhieuSuDung",
                        principalColumn: "MaPhieuSD",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CTPhieuDatPhong",
                columns: table => new
                {
                    MaPhong = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    MaPDP = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    MaKH = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    MaPhieuSD = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_CTPhieuDatPhong", x => new { x.MaPhong, x.MaPDP });
                    table.ForeignKey(
                        name: "Relationship10",
                        column: x => x.MaPDP,
                        principalTable: "PhieuDatPhong",
                        principalColumn: "MaPDP",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "Relationship11",
                        column: x => x.MaKH,
                        principalTable: "KhachHang",
                        principalColumn: "MaKH",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "Relationship18",
                        column: x => x.MaPhieuSD,
                        principalTable: "PhieuSuDung",
                        principalColumn: "MaPhieuSD",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "Relationship9",
                        column: x => x.MaPhong,
                        principalTable: "Phong",
                        principalColumn: "MaPhong",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhieuLapDat",
                columns: table => new
                {
                    MaPLD = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    NgayLD = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MaPhong = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_PhieuLapDat", x => x.MaPLD);
                    table.ForeignKey(
                        name: "Relationship5",
                        column: x => x.MaPhong,
                        principalTable: "Phong",
                        principalColumn: "MaPhong",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HoaDon",
                columns: table => new
                {
                    MaHD = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    NgayLap = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DonGia = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    ThanhTien = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    MaNV = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    MaPhong = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    MaPDP = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_HoaDon", x => x.MaHD);
                    table.ForeignKey(
                        name: "Relationship16",
                        column: x => x.MaNV,
                        principalTable: "NhanVien",
                        principalColumn: "MaNV",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "Relationship17",
                        columns: x => new { x.MaPhong, x.MaPDP },
                        principalTable: "CTPhieuDatPhong",
                        principalColumns: new[] { "MaPhong", "MaPDP" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PhieuDenBu",
                columns: table => new
                {
                    MaPDB = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    NgayLap = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThanhTien = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    MaPhong = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    MaPDP = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_PhieuDenBu", x => x.MaPDB);
                    table.ForeignKey(
                        name: "Relationship12",
                        columns: x => new { x.MaPhong, x.MaPDP },
                        principalTable: "CTPhieuDatPhong",
                        principalColumns: new[] { "MaPhong", "MaPDP" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CTPhieuLD",
                columns: table => new
                {
                    MaPLD = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    MaTN = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_CTPhieuLD", x => new { x.MaPLD, x.MaTN });
                    table.ForeignKey(
                        name: "Relationship6",
                        column: x => x.MaPLD,
                        principalTable: "PhieuLapDat",
                        principalColumn: "MaPLD",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "Relationship7",
                        column: x => x.MaTN,
                        principalTable: "TienNghi",
                        principalColumn: "MaTN",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CTPhieuDatPhong_MaKH",
                table: "CTPhieuDatPhong",
                column: "MaKH");

            migrationBuilder.CreateIndex(
                name: "IX_CTPhieuDatPhong_MaPDP",
                table: "CTPhieuDatPhong",
                column: "MaPDP");

            migrationBuilder.CreateIndex(
                name: "IX_CTPhieuDatPhong_MaPhieuSD",
                table: "CTPhieuDatPhong",
                column: "MaPhieuSD");

            migrationBuilder.CreateIndex(
                name: "IX_CTPhieuLD_MaTN",
                table: "CTPhieuLD",
                column: "MaTN");

            migrationBuilder.CreateIndex(
                name: "IX_CTPhieuSuDung_MaDV",
                table: "CTPhieuSuDung",
                column: "MaDV");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDon_MaNV",
                table: "HoaDon",
                column: "MaNV");

            migrationBuilder.CreateIndex(
                name: "IX_HoaDon_MaPhong_MaPDP",
                table: "HoaDon",
                columns: new[] { "MaPhong", "MaPDP" });

            migrationBuilder.CreateIndex(
                name: "IX_PhieuDenBu_MaPhong_MaPDP",
                table: "PhieuDenBu",
                columns: new[] { "MaPhong", "MaPDP" });

            migrationBuilder.CreateIndex(
                name: "IX_PhieuLapDat_MaPhong",
                table: "PhieuLapDat",
                column: "MaPhong");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuThuDV_MaPhieuSD",
                table: "PhieuThuDV",
                column: "MaPhieuSD");

            migrationBuilder.CreateIndex(
                name: "IX_Phong_MaKV",
                table: "Phong",
                column: "MaKV");

            migrationBuilder.CreateIndex(
                name: "IX_TienNghi_MaLoai",
                table: "TienNghi",
                column: "MaLoai");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CTPhieuLD");

            migrationBuilder.DropTable(
                name: "CTPhieuSuDung");

            migrationBuilder.DropTable(
                name: "HoaDon");

            migrationBuilder.DropTable(
                name: "PhieuDenBu");

            migrationBuilder.DropTable(
                name: "PhieuThuDV");

            migrationBuilder.DropTable(
                name: "PhieuLapDat");

            migrationBuilder.DropTable(
                name: "TienNghi");

            migrationBuilder.DropTable(
                name: "DichVu");

            migrationBuilder.DropTable(
                name: "NhanVien");

            migrationBuilder.DropTable(
                name: "CTPhieuDatPhong");

            migrationBuilder.DropTable(
                name: "LoaiTN");

            migrationBuilder.DropTable(
                name: "PhieuDatPhong");

            migrationBuilder.DropTable(
                name: "KhachHang");

            migrationBuilder.DropTable(
                name: "PhieuSuDung");

            migrationBuilder.DropTable(
                name: "Phong");

            migrationBuilder.DropTable(
                name: "KhuVuc");
        }
    }
}
