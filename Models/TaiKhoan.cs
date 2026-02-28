using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class TaiKhoan
{
    public int TaiKhoanId { get; set; }

    public string TenDangNhap { get; set; } = null!;

    public string MatKhauHash { get; set; } = null!;

    public int? NhanVienId { get; set; }

    public string? VaiTro { get; set; }

    public int? ChiNhanhId { get; set; }

    public virtual ChiNhanh? ChiNhanh { get; set; }

    public virtual NhanVien? NhanVien { get; set; }
}
