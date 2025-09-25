using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanPhuKienDienThoai.Models
{
    public partial class QuanLyBanPhuKienDienThoaiContext : DbContext
    {
        public QuanLyBanPhuKienDienThoaiContext()
        {
        }

        public QuanLyBanPhuKienDienThoaiContext(DbContextOptions<QuanLyBanPhuKienDienThoaiContext> options)
            : base(options)
        {
        }

        public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

        public virtual DbSet<DanhGia> DanhGia { get; set; }

        public virtual DbSet<DonHang> DonHangs { get; set; }

        public virtual DbSet<KhachHang> KhachHangs { get; set; }

        public virtual DbSet<LoaiSanPham> LoaiSanPhams { get; set; }

        public virtual DbSet<MaGiamGium> MaGiamGia { get; set; }

        public virtual DbSet<NhanVien> NhanViens { get; set; }

        public virtual DbSet<SanPham> SanPhams { get; set; }

        public virtual DbSet<ThongTinNguoiNhan> ThongTinNguoiNhans { get; set; }

        public virtual DbSet<ThuongHieu> ThuongHieus { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
            => optionsBuilder.UseSqlServer("Server=LAPTOP-6V53PCBI;Database=QuanLyBanPhuKienDienThoai;User Id=sa;Password=admin;TrustServerCertificate=True;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ChiTietDonHang>(entity =>
            {
                entity.HasKey(e => e.MaCtdh).HasName("PK__ChiTietD__1E4E40F0EC5EB5FA");

                entity.ToTable("ChiTietDonHang");

                entity.Property(e => e.MaCtdh)
                    .HasMaxLength(15)
                    .HasColumnName("MaCTDH");
                entity.Property(e => e.DonGia).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MaDh)
                    .HasMaxLength(15)
                    .HasColumnName("MaDH");
                entity.Property(e => e.MaSp)
                    .HasMaxLength(15)
                    .HasColumnName("MaSP");
                entity.Property(e => e.TongTien).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.MaDhNavigation).WithMany(p => p.ChiTietDonHangs)
                    .HasForeignKey(d => d.MaDh)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__ChiTietDon__MaDH__59063A47");

                entity.HasOne(d => d.MaSpNavigation).WithMany(p => p.ChiTietDonHangs)
                    .HasForeignKey(d => d.MaSp)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__ChiTietDon__MaSP__59FA5E80");
            });

            modelBuilder.Entity<DanhGia>(entity =>
            {
                entity.HasKey(e => e.MaLh).HasName("PK__DanhGia__2725C77F02D3B829");

                entity.Property(e => e.MaLh)
                    .HasMaxLength(15)
                    .HasColumnName("MaLH");
                entity.Property(e => e.MaKh)
                    .HasMaxLength(15)
                    .HasColumnName("MaKH");
                entity.Property(e => e.MaSp)
                    .HasMaxLength(15)
                    .HasColumnName("MaSP");
                entity.Property(e => e.NgayGui)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");

                entity.HasOne(d => d.MaKhNavigation).WithMany(p => p.DanhGia)
                    .HasForeignKey(d => d.MaKh)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__DanhGia__MaKH__5DCAEF64");

                entity.HasOne(d => d.MaSpNavigation).WithMany(p => p.DanhGia)
                    .HasForeignKey(d => d.MaSp)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__DanhGia__MaSP__5EBF139D");
            });

            modelBuilder.Entity<DonHang>(entity =>
            {
                entity.HasKey(e => e.MaDh).HasName("PK__DonHang__27258661C4EA4575");

                entity.ToTable("DonHang");

                entity.Property(e => e.MaDh)
                    .HasMaxLength(15)
                    .HasColumnName("MaDH");
                entity.Property(e => e.MaKh)
                    .HasMaxLength(15)
                    .HasColumnName("MaKH");
                entity.Property(e => e.MaThongTinNhan).HasMaxLength(15);
                entity.Property(e => e.NgayDat)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.NgayGiaoHangDuKien).HasColumnType("datetime");
                entity.Property(e => e.PhuongThucThanhToan).HasMaxLength(50);
                entity.Property(e => e.TinhTrang)
                    .HasMaxLength(50)
                    .HasDefaultValue("Ch? xác nh?n");
                entity.Property(e => e.TongTien).HasColumnType("decimal(18, 2)");

                entity.HasOne(d => d.MaKhNavigation).WithMany(p => p.DonHangs)
                    .HasForeignKey(d => d.MaKh)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__DonHang__MaKH__5535A963");

                entity.HasOne(d => d.MaThongTinNhanNavigation).WithMany(p => p.DonHangs)
                    .HasForeignKey(d => d.MaThongTinNhan)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__DonHang__MaThong__5629CD9C");
            });

            modelBuilder.Entity<KhachHang>(entity =>
            {
                entity.HasKey(e => e.MaKh).HasName("PK__KhachHan__2725CF1E6F1106E9");

                entity.ToTable("KhachHang");

                entity.HasIndex(e => e.TenDangNhap, "UQ__KhachHan__55F68FC0E331B6CE").IsUnique();

                entity.HasIndex(e => e.Email, "UQ__KhachHan__A9D105342E007C4E").IsUnique();

                entity.Property(e => e.MaKh)
                    .HasMaxLength(15)
                    .HasColumnName("MaKH");
                entity.Property(e => e.DiaChi).HasMaxLength(255);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.HoTen).HasMaxLength(100);
                entity.Property(e => e.MatKhau).HasMaxLength(255);
                entity.Property(e => e.NgayDangKy)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.SoDienThoai).HasMaxLength(15);
                entity.Property(e => e.TenDangNhap).HasMaxLength(50);
                entity.Property(e => e.TrangThai).HasDefaultValue(true);
            });

            modelBuilder.Entity<LoaiSanPham>(entity =>
            {
                entity.HasKey(e => e.MaLoai).HasName("PK__LoaiSanP__730A5759094B7C79");

                entity.ToTable("LoaiSanPham");

                entity.HasIndex(e => e.TenLoai, "UQ__LoaiSanP__E29B10422E9D2C19").IsUnique();

                entity.Property(e => e.MaLoai).HasMaxLength(15);
                entity.Property(e => e.TenLoai).HasMaxLength(100);
            });

            modelBuilder.Entity<MaGiamGium>(entity =>
            {
                entity.HasKey(e => e.MaGiamGia).HasName("PK__MaGiamGi__EF9458E41F6D3C13");

                entity.Property(e => e.MaGiamGia).HasMaxLength(50);
                entity.Property(e => e.DieuKienToiThieu)
                    .HasDefaultValue(0.00m)
                    .HasColumnType("decimal(18, 2)");
                entity.Property(e => e.GiaTriGiam).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.LoaiGiamGia).HasMaxLength(20);
                entity.Property(e => e.NgayBatDau).HasColumnType("datetime");
                entity.Property(e => e.NgayKetThuc).HasColumnType("datetime");
                entity.Property(e => e.TenMaGiamGia).HasMaxLength(100);
            });

            modelBuilder.Entity<NhanVien>(entity =>
            {
                entity.HasKey(e => e.MaNv).HasName("PK__NhanVien__2725D70A4E01368D");

                entity.ToTable("NhanVien");

                entity.HasIndex(e => e.TenDangNhap, "UQ__NhanVien__55F68FC070D1CFCC").IsUnique();

                entity.HasIndex(e => e.Email, "UQ__NhanVien__A9D10534760F8F18").IsUnique();

                entity.Property(e => e.MaNv)
                    .HasMaxLength(15)
                    .HasColumnName("MaNV");
                entity.Property(e => e.ChucVu).HasMaxLength(50);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.HoTen).HasMaxLength(100);
                entity.Property(e => e.MatKhau).HasMaxLength(255);
                entity.Property(e => e.NgayVaoLam)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.SoDienThoai).HasMaxLength(15);
                entity.Property(e => e.TenDangNhap).HasMaxLength(50);
                entity.Property(e => e.TrangThai).HasDefaultValue(true);
            });

            modelBuilder.Entity<SanPham>(entity =>
            {
                entity.HasKey(e => e.MaSp).HasName("PK__SanPham__2725081CC27C299A");

                entity.ToTable("SanPham");

                entity.Property(e => e.MaSp)
                    .HasMaxLength(15)
                    .HasColumnName("MaSP");
                entity.Property(e => e.AnhDaiDien).HasMaxLength(255);
                entity.Property(e => e.Gia).HasColumnType("decimal(18, 2)");
                entity.Property(e => e.MaLoai).HasMaxLength(15);
                entity.Property(e => e.MaThuongHieu).HasMaxLength(15);
                entity.Property(e => e.NgayTao)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
                entity.Property(e => e.TenSp)
                    .HasMaxLength(255)
                    .HasColumnName("TenSP");
                entity.Property(e => e.TrangThai).HasDefaultValue(true);

                entity.HasOne(d => d.MaLoaiNavigation).WithMany(p => p.SanPhams)
                    .HasForeignKey(d => d.MaLoai)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK__SanPham__MaLoai__4BAC3F29");

                entity.HasOne(d => d.MaThuongHieuNavigation).WithMany(p => p.SanPhams)
                    .HasForeignKey(d => d.MaThuongHieu)
                    .HasConstraintName("FK__SanPham__MaThuon__4CA06362");
            });

            modelBuilder.Entity<ThongTinNguoiNhan>(entity =>
            {
                entity.HasKey(e => e.MaThongTinNhan).HasName("PK__ThongTin__E5F9D2A5210E3B27");

                entity.ToTable("ThongTinNguoiNhan");

                entity.Property(e => e.MaThongTinNhan).HasMaxLength(15);
                entity.Property(e => e.DiaChiNhan).HasMaxLength(255);
                entity.Property(e => e.MaKh)
                    .HasMaxLength(15)
                    .HasColumnName("MaKH");
                entity.Property(e => e.SdtNguoiNhan).HasMaxLength(15);
                entity.Property(e => e.TenNguoiNhan).HasMaxLength(100);

                entity.HasOne(d => d.MaKhNavigation).WithMany(p => p.ThongTinNguoiNhans)
                    .HasForeignKey(d => d.MaKh)
                    .HasConstraintName("FK__ThongTinNg__MaKH__4F7CD00D");
            });

            modelBuilder.Entity<ThuongHieu>(entity =>
            {
                entity.HasKey(e => e.MaThuongHieu).HasName("PK__ThuongHi__A3733E2C0B0EBEF9");

                entity.ToTable("ThuongHieu");

                entity.HasIndex(e => e.TenThuongHieu, "UQ__ThuongHi__98D6A83489644FC5").IsUnique();

                entity.Property(e => e.MaThuongHieu).HasMaxLength(15);
                entity.Property(e => e.QuocGia).HasMaxLength(50);
                entity.Property(e => e.TenThuongHieu).HasMaxLength(100);
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
