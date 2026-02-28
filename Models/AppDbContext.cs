using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace QLNuoc.Web.API.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ApDungKhuyenMai> ApDungKhuyenMais { get; set; }

    public virtual DbSet<ChiNhanh> ChiNhanhs { get; set; }

    public virtual DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }

    public virtual DbSet<DiemDanh> DiemDanhs { get; set; }

    public virtual DbSet<DonHang> DonHangs { get; set; }

    public virtual DbSet<KhachHang> KhachHangs { get; set; }

    public virtual DbSet<KhuyenMai> KhuyenMais { get; set; }

    public virtual DbSet<KichCo> KichCos { get; set; }

    public virtual DbSet<LoaiSanPham> LoaiSanPhams { get; set; }

    public virtual DbSet<Luong> Luongs { get; set; }

    public virtual DbSet<MenuChiNhanh> MenuChiNhanhs { get; set; }

    public virtual DbSet<NguyenLieu> NguyenLieus { get; set; }

    public virtual DbSet<NhanVien> NhanViens { get; set; }

    public virtual DbSet<SanPham> SanPhams { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    public virtual DbSet<TonKho> TonKhos { get; set; }

    public virtual DbSet<TuyChonDat> TuyChonDats { get; set; }

    public virtual DbSet<TuyChonThem> TuyChonThems { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ApDungKhuyenMai>(entity =>
        {
            entity.HasKey(e => new { e.DonHangId, e.Kmid }).HasName("PK__ApDungKh__0AA7464397CCA680");

            entity.ToTable("ApDungKhuyenMai");

            entity.Property(e => e.DonHangId).HasColumnName("DonHangID");
            entity.Property(e => e.Kmid).HasColumnName("KMID");
            entity.Property(e => e.SoTienGiam).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.DonHang).WithMany(p => p.ApDungKhuyenMais)
                .HasForeignKey(d => d.DonHangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ApDungKhu__DonHa__5070F446");

            entity.HasOne(d => d.Km).WithMany(p => p.ApDungKhuyenMais)
                .HasForeignKey(d => d.Kmid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ApDungKhuy__KMID__5165187F");
        });

        modelBuilder.Entity<ChiNhanh>(entity =>
        {
            entity.HasKey(e => e.ChiNhanhId).HasName("PK__ChiNhanh__0AC14C8ECDC4F0B5");

            entity.ToTable("ChiNhanh");

            entity.Property(e => e.ChiNhanhId).HasColumnName("ChiNhanhID");
            entity.Property(e => e.TenChiNhanh).HasMaxLength(100);
        });

        modelBuilder.Entity<ChiTietDonHang>(entity =>
        {
            entity.HasKey(e => new { e.DonHangId, e.Stt }).HasName("PK__ChiTietD__CDF81FB7E045ADD7");

            entity.ToTable("ChiTietDonHang");

            entity.Property(e => e.DonHangId).HasColumnName("DonHangID");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.GiaBanTaiThoiDiem).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.KichCoId).HasColumnName("KichCoID");
            entity.Property(e => e.SanPhamId).HasColumnName("SanPhamID");

            entity.HasOne(d => d.DonHang).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.DonHangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ChiTietDo__DonHa__46E78A0C");

            entity.HasOne(d => d.KichCo).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.KichCoId)
                .HasConstraintName("FK__ChiTietDo__KichC__48CFD27E");

            entity.HasOne(d => d.SanPham).WithMany(p => p.ChiTietDonHangs)
                .HasForeignKey(d => d.SanPhamId)
                .HasConstraintName("FK__ChiTietDo__SanPh__47DBAE45");
        });

        modelBuilder.Entity<DiemDanh>(entity =>
        {
            entity.HasKey(e => e.DiemDanhId).HasName("PK__DiemDanh__972C4F63DCFC5023");

            entity.ToTable("DiemDanh");

            entity.HasIndex(e => new { e.NhanVienId, e.TenCa, e.NgayLam }, "UQ_DiemDanh_TenCaNgayNV").IsUnique();

            entity.Property(e => e.GioRaThucTe).HasColumnType("datetime");
            entity.Property(e => e.GioVaoThucTe).HasColumnType("datetime");
            entity.Property(e => e.LoaiDiemDanh).HasMaxLength(50);
            entity.Property(e => e.TenCa).HasMaxLength(50);

            entity.HasOne(d => d.ChiNhanh).WithMany(p => p.DiemDanhs)
                .HasForeignKey(d => d.ChiNhanhId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DiemDanh_ChiNhanh");

            entity.HasOne(d => d.Luong).WithMany(p => p.DiemDanhs)
                .HasForeignKey(d => d.LuongId)
                .HasConstraintName("FK_DiemDanh_Luong");

            entity.HasOne(d => d.NhanVien).WithMany(p => p.DiemDanhs)
                .HasForeignKey(d => d.NhanVienId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DiemDanh_NhanVien");
        });

        modelBuilder.Entity<DonHang>(entity =>
        {
            entity.HasKey(e => e.DonHangId).HasName("PK__DonHang__D159F4DE1954329E");

            entity.ToTable("DonHang");

            entity.Property(e => e.DonHangId).HasColumnName("DonHangID");
            entity.Property(e => e.ChiNhanhId).HasColumnName("ChiNhanhID");
            entity.Property(e => e.ChiPhiKhac)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DiemSuDung).HasDefaultValue(0);
            entity.Property(e => e.DiemTichLuy).HasDefaultValue(0);
            entity.Property(e => e.GhiChuChung).HasMaxLength(500);
            entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");
            entity.Property(e => e.KhuyenMai).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.LoaiDonHang)
                .HasMaxLength(20)
                .HasDefaultValue("MangVe");
            entity.Property(e => e.PhuongThucTt)
                .HasMaxLength(20)
                .IsUnicode(true)
                .HasColumnName("PhuongThucTT");
            entity.Property(e => e.SdtKhachHang).HasMaxLength(20);
            entity.Property(e => e.TenKhachHang)
                .HasMaxLength(100)
                .HasDefaultValue("Khách vãng lai");
            entity.Property(e => e.ThoiGianDat).HasColumnType("datetime");
            entity.Property(e => e.TongTienThanhToan).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TongTienTruocGiam).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.ChiNhanh).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.ChiNhanhId)
                .HasConstraintName("FK__DonHang__ChiNhan__4222D4EF");

            entity.HasOne(d => d.KhachHang).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.KhachHangId)
                .HasConstraintName("FK__DonHang__KhachHa__4316F928");

            entity.HasOne(d => d.NhanVienOrderNavigation).WithMany(p => p.DonHangs)
                .HasForeignKey(d => d.NhanVienOrder)
                .HasConstraintName("FK__DonHang__NhanVie__440B1D61");
        });

        modelBuilder.Entity<KhachHang>(entity =>
        {
            entity.HasKey(e => e.KhachHangId).HasName("PK__KhachHan__880F211B3BC32C02");

            entity.ToTable("KhachHang");

            entity.HasIndex(e => e.SoDienThoai, "UQ__KhachHan__0389B7BDFE21A3BD").IsUnique();

            entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");
            entity.Property(e => e.DiemTichLuy).HasDefaultValue(0);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<KhuyenMai>(entity =>
        {
            entity.HasKey(e => e.Kmid).HasName("PK__KhuyenMa__BFEB29DCC8D2A1A3");

            entity.ToTable("KhuyenMai");

            entity.Property(e => e.Kmid).HasColumnName("KMID");
            entity.Property(e => e.GiaTriGiam).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.LoaiKm)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("LoaiKM");
            entity.Property(e => e.TenKhuyenMai).HasMaxLength(100);
        });

        modelBuilder.Entity<KichCo>(entity =>
        {
            entity.HasKey(e => e.KichCoId).HasName("PK__KichCo__B44040B4A310BCB7");

            entity.ToTable("KichCo");

            entity.Property(e => e.KichCoId).HasColumnName("KichCoID");
            entity.Property(e => e.TenKichCo)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<LoaiSanPham>(entity =>
        {
            entity.HasKey(e => e.LoaiSpid).HasName("PK__LoaiSanP__DA21E5384AE1BC1F");

            entity.ToTable("LoaiSanPham");

            entity.Property(e => e.LoaiSpid).HasColumnName("LoaiSPID");
            entity.Property(e => e.TenLoaiSp)
                .HasMaxLength(100)
                .HasColumnName("TenLoaiSP");
        });

        modelBuilder.Entity<Luong>(entity =>
        {
            entity.HasKey(e => e.LuongId).HasName("PK__Luong__10D2B7F3909E0DF8");

            entity.ToTable("Luong");

            entity.Property(e => e.GhiChu).HasMaxLength(255);
            entity.Property(e => e.KhauTru).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.LuongCoBan).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.LuongThucNhan).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.PhuCap).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.TongSoGioLam).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TrangThai)
                .HasMaxLength(50)
                .HasDefaultValue("Chưa tính");
        });

        modelBuilder.Entity<MenuChiNhanh>(entity =>
        {
            entity.HasKey(e => e.MenuId).HasName("PK__MenuChiN__C99ED250F55C566B");

            entity.ToTable("MenuChiNhanh");

            entity.HasIndex(e => new { e.ChiNhanhId, e.SanPhamId, e.KichCoId }, "UQ_MenuChiNhanh_Composite").IsUnique();

            entity.Property(e => e.MenuId).HasColumnName("MenuID");
            entity.Property(e => e.ChiNhanhId).HasColumnName("ChiNhanhID");
            entity.Property(e => e.GiaBanCoBan).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SanPhamId).HasColumnName("SanPhamID");
            entity.Property(e => e.TrangThaiHienThi).HasDefaultValue(true);

            entity.HasOne(d => d.ChiNhanh).WithMany(p => p.MenuChiNhanhs)
                .HasForeignKey(d => d.ChiNhanhId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MenuChiNhanh_ChiNhanh");

            entity.HasOne(d => d.KichCo).WithMany(p => p.MenuChiNhanhs)
                .HasForeignKey(d => d.KichCoId)
                .HasConstraintName("FK_MenuChiNhanh_KichCo");

            entity.HasOne(d => d.SanPham).WithMany(p => p.MenuChiNhanhs)
                .HasForeignKey(d => d.SanPhamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MenuChiNhanh_SanPham");
        });

        modelBuilder.Entity<NguyenLieu>(entity =>
        {
            entity.HasKey(e => e.NguyenLieuId).HasName("PK__NguyenLi__2D08AB5997853981");

            entity.ToTable("NguyenLieu");

            entity.Property(e => e.NguyenLieuId).HasColumnName("NguyenLieuID");
            entity.Property(e => e.DonViTinh)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TenNguyenLieu).HasMaxLength(100);
        });

        modelBuilder.Entity<NhanVien>(entity =>
        {
            entity.HasKey(e => e.NhanVienId).HasName("PK__NhanVien__E27FD7EAB8B71673");

            entity.ToTable("NhanVien");

            entity.Property(e => e.NhanVienId).HasColumnName("NhanVienID");
            entity.Property(e => e.ChiNhanhId).HasColumnName("ChiNhanhID");
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.NgaySinh).HasDefaultValue(new DateOnly(1900, 1, 1));
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.VaiTro).HasMaxLength(50);

            entity.HasOne(d => d.ChiNhanh).WithMany(p => p.NhanViens)
                .HasForeignKey(d => d.ChiNhanhId)
                .HasConstraintName("FK__NhanVien__ChiNha__173876EA");
        });

        modelBuilder.Entity<SanPham>(entity =>
        {
            entity.HasKey(e => e.SanPhamId).HasName("PK__SanPham__05180FF483BA81D7");

            entity.ToTable("SanPham");

            entity.Property(e => e.SanPhamId).HasColumnName("SanPhamID");
            entity.Property(e => e.Anh).HasMaxLength(500);
            entity.Property(e => e.LoaiSpid).HasColumnName("LoaiSPID");
            entity.Property(e => e.TenSanPham).HasMaxLength(150);

            entity.HasOne(d => d.LoaiSp).WithMany(p => p.SanPhams)
                .HasForeignKey(d => d.LoaiSpid)
                .HasConstraintName("FK__SanPham__LoaiSPI__286302EC");
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.TaiKhoanId).HasName("PK__TaiKhoan__9A124B650FBBA7B3");

            entity.ToTable("TaiKhoan");

            entity.HasIndex(e => e.TenDangNhap, "UQ__TaiKhoan__55F68FC063EEDC98").IsUnique();

            entity.HasIndex(e => e.NhanVienId, "UQ__TaiKhoan__E27FD7EBADB4FA50").IsUnique();

            entity.Property(e => e.TaiKhoanId).HasColumnName("TaiKhoanID");
            entity.Property(e => e.ChiNhanhId).HasColumnName("ChiNhanhID");
            entity.Property(e => e.MatKhauHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NhanVienId).HasColumnName("NhanVienID");
            entity.Property(e => e.TenDangNhap)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.VaiTro).HasMaxLength(50);

            entity.HasOne(d => d.ChiNhanh).WithMany(p => p.TaiKhoans)
                .HasForeignKey(d => d.ChiNhanhId)
                .HasConstraintName("FK_TaiKhoan_ChiNhanh");

            entity.HasOne(d => d.NhanVien).WithOne(p => p.TaiKhoan)
                .HasForeignKey<TaiKhoan>(d => d.NhanVienId)
                .HasConstraintName("FK__TaiKhoan__NhanVi__1BFD2C07");
        });

        modelBuilder.Entity<TonKho>(entity =>
        {
            entity.HasKey(e => e.TonKhoId).HasName("PK__TonKho__41E26080AAAC6588");

            entity.ToTable("TonKho");

            entity.Property(e => e.TonKhoId).HasColumnName("TonKhoID");
            entity.Property(e => e.ChiNhanhId).HasColumnName("ChiNhanhID");
            entity.Property(e => e.NguyenLieuId).HasColumnName("NguyenLieuID");
            entity.Property(e => e.SoLuongTon).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.ChiNhanh).WithMany(p => p.TonKhos)
                .HasForeignKey(d => d.ChiNhanhId)
                .HasConstraintName("FK__TonKho__ChiNhanh__36B12243");

            entity.HasOne(d => d.NguyenLieu).WithMany(p => p.TonKhos)
                .HasForeignKey(d => d.NguyenLieuId)
                .HasConstraintName("FK__TonKho__NguyenLi__37A5467C");
        });

        modelBuilder.Entity<TuyChonDat>(entity =>
        {
            entity.HasKey(e => new { e.DonHangId, e.Stt, e.TuyChonThemId }).HasName("PK__TuyChonD__D9CBD8AB1B37133B");

            entity.ToTable("TuyChonDat");

            entity.Property(e => e.DonHangId).HasColumnName("DonHangID");
            entity.Property(e => e.Stt).HasColumnName("STT");
            entity.Property(e => e.TuyChonThemId).HasColumnName("TuyChonThemID");
            entity.Property(e => e.SoLuong).HasDefaultValue(1);

            entity.HasOne(d => d.TuyChonThem).WithMany(p => p.TuyChonDats)
                .HasForeignKey(d => d.TuyChonThemId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TuyChonDa__TuyCh__4D94879B");

            entity.HasOne(d => d.ChiTietDonHang).WithMany(p => p.TuyChonDats)
                .HasForeignKey(d => new { d.DonHangId, d.Stt })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__TuyChonDat__4CA06362");
        });

        modelBuilder.Entity<TuyChonThem>(entity =>
        {
            entity.HasKey(e => e.TuyChonThemId).HasName("PK__TuyChonT__33C71C15F5444EAE");

            entity.ToTable("TuyChonThem");

            entity.Property(e => e.TuyChonThemId).HasColumnName("TuyChonThemID");
            entity.Property(e => e.GiaThem)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.LoaiTuyChon)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.TenTuyChon).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
