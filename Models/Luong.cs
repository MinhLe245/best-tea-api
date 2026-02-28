using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class Luong
{
    public int LuongId { get; set; }

    public int? NhanVienId { get; set; }

    public DateOnly NgayBatDauKy { get; set; }

    public DateOnly NgayKetThucKy { get; set; }

    public decimal TongSoGioLam { get; set; }

    public decimal LuongCoBan { get; set; }

    public decimal PhuCap { get; set; }

    public decimal KhauTru { get; set; }

    public decimal LuongThucNhan { get; set; }

    public string TrangThai { get; set; } = null!;

    public string? GhiChu { get; set; }

    public virtual ICollection<DiemDanh> DiemDanhs { get; set; } = new List<DiemDanh>();
}
