using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class ChiNhanh
{
    public int ChiNhanhId { get; set; }

    public string TenChiNhanh { get; set; } = null!;

    public string DiaChi { get; set; } = null!;

    public virtual ICollection<DiemDanh> DiemDanhs { get; set; } = new List<DiemDanh>();

    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();

    public virtual ICollection<MenuChiNhanh> MenuChiNhanhs { get; set; } = new List<MenuChiNhanh>();

    public virtual ICollection<NhanVien> NhanViens { get; set; } = new List<NhanVien>();

    public virtual ICollection<TaiKhoan> TaiKhoans { get; set; } = new List<TaiKhoan>();

    public virtual ICollection<TonKho> TonKhos { get; set; } = new List<TonKho>();
}
