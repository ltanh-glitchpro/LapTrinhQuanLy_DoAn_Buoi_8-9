using System;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace QLBanHang.Data
{
    public partial class QLBHDbContext : DbContext
    {
        public virtual DbSet<ChatLieu> ChatLieus { get; set; }
        public virtual DbSet<ChiTietHoaDonBan> ChiTietHoaDonBans { get; set; }
        public virtual DbSet<ChiTietPhieuNhap> ChiTietPhieuNhaps { get; set; }
        public virtual DbSet<ChucVu> ChucVus { get; set; }
        public virtual DbSet<DoiTraHang> DoiTraHangs { get; set; }
        public virtual DbSet<HinhThucThanhToan> HinhThucThanhToans { get; set; }
        public virtual DbSet<HoaDonBan> HoaDonBans { get; set; }
        public virtual DbSet<KhachHang> KhachHangs { get; set; }
        public virtual DbSet<KhuyenMai> KhuyenMais { get; set; }
        public virtual DbSet<NhaCungCap> NhaCungCaps { get; set; }
        public virtual DbSet<NhanVien> NhanViens { get; set; }
        public virtual DbSet<PhieuNhapKho> PhieuNhapKhos { get; set; }
        public virtual DbSet<SanPham> SanPhams { get; set; }
        public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["QLBHConnection"].ConnectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Khai báo khóa chính và map tên bảng theo schema DB
            modelBuilder.Entity<ChatLieu>().HasKey(e => e.MaChatLieu);
            modelBuilder.Entity<ChatLieu>().ToTable("ChatLieu");

            modelBuilder.Entity<ChiTietHoaDonBan>().HasKey(e => new { e.MaHoaDon, e.MaSanPham });
            modelBuilder.Entity<ChiTietHoaDonBan>().ToTable("ChiTietHoaDonBan");

            modelBuilder.Entity<ChiTietPhieuNhap>().HasKey(e => new { e.MaPhieuNhap, e.MaSanPham });
            modelBuilder.Entity<ChiTietPhieuNhap>().ToTable("ChiTietPhieuNhap");

            modelBuilder.Entity<DoiTraHang>().HasKey(e => e.MaDoiTra);
            modelBuilder.Entity<DoiTraHang>().ToTable("DoiTraHang");

            modelBuilder.Entity<HinhThucThanhToan>().HasKey(e => e.MaHttt);
            modelBuilder.Entity<HinhThucThanhToan>().ToTable("HinhThucThanhToan");

            modelBuilder.Entity<HoaDonBan>().HasKey(e => e.MaHoaDon);
            modelBuilder.Entity<HoaDonBan>().ToTable("HoaDonBan");

            modelBuilder.Entity<KhachHang>().HasKey(e => e.MaKhachHang);
            modelBuilder.Entity<KhachHang>().ToTable("KhachHang");

            modelBuilder.Entity<KhuyenMai>().HasKey(e => e.MaKhuyenMai);
            modelBuilder.Entity<KhuyenMai>().ToTable("KhuyenMai");

            modelBuilder.Entity<NhaCungCap>().HasKey(e => e.MaNcc);
            modelBuilder.Entity<NhaCungCap>().ToTable("NhaCungCap");

            modelBuilder.Entity<ChucVu>().HasKey(e => e.MaChucVu);
            modelBuilder.Entity<ChucVu>().ToTable("ChucVu");

            modelBuilder.Entity<NhanVien>().HasKey(e => e.MaNhanVien);
            modelBuilder.Entity<NhanVien>().ToTable("NhanVien");

            modelBuilder.Entity<PhieuNhapKho>().HasKey(e => e.MaPhieuNhap);
            modelBuilder.Entity<PhieuNhapKho>().ToTable("PhieuNhapKho");

            modelBuilder.Entity<SanPham>().HasKey(e => e.MaSanPham);
            modelBuilder.Entity<SanPham>().ToTable("SanPham");

            modelBuilder.Entity<TaiKhoan>(entity =>
            {
                entity.HasKey(e => e.MaNhanVien); 
                entity.ToTable("TaiKhoan");

                entity.HasOne(t => t.MaNhanVienNavigation)
                    .WithMany(nv => nv.TaiKhoans)
                    .HasForeignKey(t => t.MaNhanVien)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<ChiTietHoaDonBan>()
                .HasOne(ct => ct.MaHoaDonNavigation)
                .WithMany(hd => hd.ChiTietHoaDonBans)
                .HasForeignKey(ct => ct.MaHoaDon)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChiTietHoaDonBan>()
                .HasOne(ct => ct.MaSanPhamNavigation)
                .WithMany(sp => sp.ChiTietHoaDonBans)
                .HasForeignKey(ct => ct.MaSanPham)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChiTietPhieuNhap>()
                .HasOne(ct => ct.MaPhieuNhapNavigation)
                .WithMany(pn => pn.ChiTietPhieuNhaps)
                .HasForeignKey(ct => ct.MaPhieuNhap)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DoiTraHang>()
                .HasOne(d => d.MaHoaDonNavigation)
                .WithMany(hd => hd.DoiTraHangs)
                .HasForeignKey(d => d.MaHoaDon)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<HoaDonBan>()
                .HasOne(hd => hd.MaNhanVienNavigation)
                .WithMany(nv => nv.HoaDonBans)
                .HasForeignKey(hd => hd.MaNhanVien)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<HoaDonBan>()
                .HasOne(hd => hd.MaKhachHangNavigation)
                .WithMany(kh => kh.HoaDonBans)
                .HasForeignKey(hd => hd.MaKhachHang)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HoaDonBan>()
                .HasOne(hd => hd.MaKhuyenMaiNavigation)
                .WithMany(km => km.HoaDonBans)
                .HasForeignKey(hd => hd.MaKhuyenMai)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<HoaDonBan>()
                .HasOne(hd => hd.MaHtttNavigation)
                .WithMany(ht => ht.HoaDonBans)
                .HasForeignKey(hd => hd.MaHttt)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PhieuNhapKho>()
                .HasOne(pn => pn.MaNccNavigation)
                .WithMany(nc => nc.PhieuNhapKhos)
                .HasForeignKey(pn => pn.MaNcc)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PhieuNhapKho>()
                .HasOne(pn => pn.MaNhanVienNavigation)
                .WithMany(nv => nv.PhieuNhapKhos)
                .HasForeignKey(pn => pn.MaNhanVien)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SanPham>()
                .HasOne(sp => sp.MaChatLieuNavigation)
                .WithMany(cl => cl.SanPhams)
                .HasForeignKey(sp => sp.MaChatLieu)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<NhanVien>()
                .HasOne(nv => nv.MaChucVuNavigation)
                .WithMany(cv => cv.NhanViens)
                .HasForeignKey(nv => nv.MaChucVu)
                .OnDelete(DeleteBehavior.SetNull);

            base.OnModelCreating(modelBuilder);
        }
    }
}
