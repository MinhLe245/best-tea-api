using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class NhanVien
{
    public int NhanVienId { get; set; }

    public string HoTen { get; set; } = null!;

    public string? SoDienThoai { get; set; }

    public string? VaiTro { get; set; }

    public int? ChiNhanhId { get; set; }

    public DateOnly NgaySinh { get; set; }

    public virtual ChiNhanh? ChiNhanh { get; set; }

    public virtual ICollection<DiemDanh> DiemDanhs { get; set; } = new List<DiemDanh>();

    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();

    public virtual TaiKhoan? TaiKhoan { get; set; }
}
