using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DAL.Entities;
using QuanLyKhachSan.DAL.Models;

namespace QuanLyKhachSan.DAL
{
    /// <summary>
    /// DbContext trung tâm của Entity Framework Core (Bài 5 mục 5.3.1 & Bài 6 mục 6.1).
    /// Ánh xạ chính xác 16 bảng và 15 quan hệ khóa ngoại (Relationship4 -> Relationship18) của ERD.
    /// </summary>
    public class QLKhachSanDbContext : DbContext
    {
        private readonly string? _customConnectionString;

        public QLKhachSanDbContext() { }

        public QLKhachSanDbContext(string connectionString)
        {
            _customConnectionString = connectionString;
        }

        public DbSet<KhuVuc> KhuVucs { get; set; }
        public DbSet<Phong> Phongs { get; set; }
        public DbSet<LoaiTN> LoaiTNs { get; set; }
        public DbSet<TienNghi> TienNghis { get; set; }
        public DbSet<PhieuLapDat> PhieuLapDats { get; set; }
        public DbSet<CTPhieuLD> CTPhieuLDs { get; set; }
        public DbSet<DichVu> DichVus { get; set; }
        public DbSet<PhieuSuDung> PhieuSuDungs { get; set; }
        public DbSet<CTPhieuSuDung> CTPhieuSuDungs { get; set; }
        public DbSet<PhieuThuDV> PhieuThuDVs { get; set; }
        public DbSet<KhachHang> KhachHangs { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<PhieuDatPhong> PhieuDatPhongs { get; set; }
        public DbSet<CTPhieuDatPhong> CTPhieuDatPhongs { get; set; }
        public DbSet<PhieuDenBu> PhieuDenBus { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                if (!string.IsNullOrWhiteSpace(_customConnectionString))
                {
                    optionsBuilder.UseSqlServer(_customConnectionString);
                }
                else if (DatabaseConfig.HasCustomSavedConfig())
                {
                    optionsBuilder.UseSqlServer(DatabaseConfig.Load().BuildConnectionString());
                }
                else
                {
                    // Sửa lại Server=... bên dưới cho đúng máy của bạn khi tải code về chạy thử (hoặc cấu hình qua giao diện)
                    optionsBuilder.UseSqlServer(
                        @"Server=.\SQLEXPRESS;Database=QLKhachSan;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"
                    );
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KhuVuc>(e =>
            {
                e.ToTable("KhuVuc");
                e.HasKey(x => x.MaKV).HasName("pk_KhuVuc");
                e.Property(x => x.MaKV).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.TenKV).HasMaxLength(100);
            });

            modelBuilder.Entity<Phong>(e =>
            {
                e.ToTable("Phong", t =>
                {
                    t.HasCheckConstraint("CK_Phong_SoNguoiO", "SoNguoiO IS NULL OR SoNguoiO >= 0");
                    t.HasCheckConstraint("CK_Phong_DonGia", "DonGia IS NULL OR DonGia >= 0");
                });
                e.HasKey(x => x.MaPhong).HasName("pk_Phong");
                e.Property(x => x.MaPhong).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.SoPhong).HasMaxLength(20);
                e.Property(x => x.DonGia).HasColumnType("decimal(18,0)");
                e.Property(x => x.MaKV).HasMaxLength(20).IsUnicode(false);
                e.HasOne(x => x.KhuVuc).WithMany(k => k.Phongs).HasForeignKey(x => x.MaKV)
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship4");
            });

            modelBuilder.Entity<LoaiTN>(e =>
            {
                e.ToTable("LoaiTN");
                e.HasKey(x => x.MaLoai).HasName("pk_LoaiTN");
                e.Property(x => x.MaLoai).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.TenLoai).HasMaxLength(100);
            });

            modelBuilder.Entity<TienNghi>(e =>
            {
                e.ToTable("TienNghi");
                e.HasKey(x => x.MaTN).HasName("pk_TienNghi");
                e.Property(x => x.MaTN).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.TenTN).HasMaxLength(100);
                e.Property(x => x.MaLoai).HasMaxLength(20).IsUnicode(false);
                e.HasOne(x => x.LoaiTN).WithMany(l => l.TienNghis).HasForeignKey(x => x.MaLoai)
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship8");
            });

            modelBuilder.Entity<PhieuLapDat>(e =>
            {
                e.ToTable("PhieuLapDat");
                e.HasKey(x => x.MaPLD).HasName("pk_PhieuLapDat");
                e.Property(x => x.MaPLD).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.TrangThai).HasMaxLength(100);
                e.Property(x => x.MaPhong).HasMaxLength(20).IsUnicode(false);
                e.HasOne(x => x.Phong).WithMany(p => p.PhieuLapDats).HasForeignKey(x => x.MaPhong)
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship5");
            });

            modelBuilder.Entity<CTPhieuLD>(e =>
            {
                e.ToTable("CTPhieuLD");
                e.HasKey(x => new { x.MaPLD, x.MaTN }).HasName("pk_CTPhieuLD");
                e.Property(x => x.MaPLD).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.MaTN).HasMaxLength(20).IsUnicode(false);
                e.HasOne(x => x.PhieuLapDat).WithMany(p => p.CTPhieuLDs).HasForeignKey(x => x.MaPLD)
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship6");
                e.HasOne(x => x.TienNghi).WithMany(t => t.CTPhieuLDs).HasForeignKey(x => x.MaTN)
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship7");
            });

            modelBuilder.Entity<DichVu>(e =>
            {
                e.ToTable("DichVu", t =>
                {
                    t.HasCheckConstraint("CK_DichVu_DonGia", "DonGia IS NULL OR DonGia >= 0");
                });
                e.HasKey(x => x.MaDV).HasName("pk_DichVu");
                e.Property(x => x.MaDV).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.TenDV).HasMaxLength(100);
                e.Property(x => x.DVT).HasMaxLength(50);
                e.Property(x => x.DonGia).HasColumnType("decimal(18,0)");
            });

            modelBuilder.Entity<PhieuSuDung>(e =>
            {
                e.ToTable("PhieuSuDung", t =>
                {
                    t.HasCheckConstraint("CK_PhieuSuDung_SL", "SL IS NULL OR SL >= 0");
                });
                e.HasKey(x => x.MaPhieuSD).HasName("pk_PhieuSuDung");
                e.Property(x => x.MaPhieuSD).HasMaxLength(20).IsUnicode(false);
            });

            modelBuilder.Entity<CTPhieuSuDung>(e =>
            {
                e.ToTable("CTPhieuSuDung", t =>
                {
                    t.HasCheckConstraint("CK_CTPhieuSuDung_SL_DonGia", "(SL IS NULL OR SL > 0) AND (DonGia IS NULL OR DonGia >= 0)");
                });
                e.HasKey(x => new { x.MaPhieuSD, x.MaDV }).HasName("pk_CTPhieuSuDung");
                e.Property(x => x.MaPhieuSD).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.MaDV).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.DonGia).HasColumnType("decimal(18,0)");
                e.HasOne(x => x.PhieuSuDung).WithMany(p => p.CTPhieuSuDungs).HasForeignKey(x => x.MaPhieuSD)
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship13");
                e.HasOne(x => x.DichVu).WithMany(d => d.CTPhieuSuDungs).HasForeignKey(x => x.MaDV)
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship14");
            });

            modelBuilder.Entity<PhieuThuDV>(e =>
            {
                e.ToTable("PhieuThuDV", t =>
                {
                    t.HasCheckConstraint("CK_PhieuThuDV_ThanhTien", "ThanhTien IS NULL OR ThanhTien >= 0");
                });
                e.HasKey(x => x.MaPhieuThu).HasName("pk_PhieuThuDV");
                e.Property(x => x.MaPhieuThu).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.ThanhTien).HasColumnType("decimal(18,0)");
                e.Property(x => x.MaPhieuSD).HasMaxLength(20).IsUnicode(false);
                e.HasOne(x => x.PhieuSuDung).WithMany(p => p.PhieuThuDVs).HasForeignKey(x => x.MaPhieuSD)
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship15");
            });

            modelBuilder.Entity<KhachHang>(e =>
            {
                e.ToTable("KhachHang");
                e.HasKey(x => x.MaKH).HasName("pk_KhachHang");
                e.Property(x => x.MaKH).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.TenKH).HasMaxLength(100);
                e.Property(x => x.SDT).HasMaxLength(20).IsUnicode(false);
            });

            modelBuilder.Entity<NhanVien>(e =>
            {
                e.ToTable("NhanVien");
                e.HasKey(x => x.MaNV).HasName("pk_NhanVien");
                e.Property(x => x.MaNV).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.HoTen).HasMaxLength(100);
                e.Property(x => x.SDT).HasMaxLength(20).IsUnicode(false);
            });

            modelBuilder.Entity<PhieuDatPhong>(e =>
            {
                e.ToTable("PhieuDatPhong", t =>
                {
                    t.HasCheckConstraint("CK_PhieuDatPhong_HopLe", "(TienCoc IS NULL OR TienCoc >= 0) AND (NgayNhanPhong IS NULL OR NgayTraPhong IS NULL OR NgayTraPhong > NgayNhanPhong)");
                });
                e.HasKey(x => x.MaPDP).HasName("pk_PhieuDatPhong");
                e.Property(x => x.MaPDP).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.TienCoc).HasColumnType("decimal(18,0)");
            });

            modelBuilder.Entity<CTPhieuDatPhong>(e =>
            {
                e.ToTable("CTPhieuDatPhong");
                e.Property(x => x.NgayNhanThucTe).HasColumnType("date");
                e.HasKey(x => new { x.MaPhong, x.MaPDP }).HasName("pk_CTPhieuDatPhong");
                e.Property(x => x.MaPhong).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.MaPDP).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.MaKH).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.MaPhieuSD).HasMaxLength(20).IsUnicode(false);
                e.HasOne(x => x.Phong).WithMany(p => p.CTPhieuDatPhongs).HasForeignKey(x => x.MaPhong)
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship9");
                e.HasOne(x => x.PhieuDatPhong).WithMany(p => p.CTPhieuDatPhongs).HasForeignKey(x => x.MaPDP)
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship10");
                e.HasOne(x => x.KhachHang).WithMany(k => k.CTPhieuDatPhongs).HasForeignKey(x => x.MaKH)
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship11");
                e.HasOne(x => x.PhieuSuDung).WithMany(s => s.CTPhieuDatPhongs).HasForeignKey(x => x.MaPhieuSD)
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship18");
            });

            modelBuilder.Entity<PhieuDenBu>(e =>
            {
                e.ToTable("PhieuDenBu", t =>
                {
                    t.HasCheckConstraint("CK_PhieuDenBu_ThanhTien", "ThanhTien IS NULL OR ThanhTien >= 0");
                });
                e.HasKey(x => x.MaPDB).HasName("pk_PhieuDenBu");
                e.Property(x => x.MaPDB).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.ThanhTien).HasColumnType("decimal(18,0)");
                e.Property(x => x.MaPhong).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.MaPDP).HasMaxLength(20).IsUnicode(false);
                e.HasOne(x => x.CTPhieuDatPhong).WithMany(c => c.PhieuDenBus)
                    .HasForeignKey(x => new { x.MaPhong, x.MaPDP })
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship12");
            });

            modelBuilder.Entity<HoaDon>(e =>
            {
                e.ToTable("HoaDon", t =>
                {
                    t.HasCheckConstraint("CK_HoaDon_ThanhTien", "(DonGia IS NULL OR DonGia >= 0) AND (ThanhTien IS NULL OR ThanhTien >= 0)");
                });
                e.HasIndex(x => new { x.MaPhong, x.MaPDP }).IsUnique();
                e.HasKey(x => x.MaHD).HasName("pk_HoaDon");
                e.Property(x => x.MaHD).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.DonGia).HasColumnType("decimal(18,0)");
                e.Property(x => x.ThanhTien).HasColumnType("decimal(18,0)");
                e.Property(x => x.MaNV).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.MaPhong).HasMaxLength(20).IsUnicode(false);
                e.Property(x => x.MaPDP).HasMaxLength(20).IsUnicode(false);
                e.HasOne(x => x.NhanVien).WithMany(n => n.HoaDons).HasForeignKey(x => x.MaNV)
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship16");
                e.HasOne(x => x.CTPhieuDatPhong).WithMany(c => c.HoaDons)
                    .HasForeignKey(x => new { x.MaPhong, x.MaPDP })
                    .OnDelete(DeleteBehavior.Restrict).HasConstraintName("Relationship17");
            });
        }
    }
}
