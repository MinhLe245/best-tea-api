using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class DiemDanh
{
    public int DiemDanhId { get; set; }

    public int NhanVienId { get; set; }

    public int ChiNhanhId { get; set; }

    public string TenCa { get; set; } = null!;

    public int? LuongId { get; set; }

    public DateOnly NgayLam { get; set; }

    public DateTime GioVaoThucTe { get; set; }

    public DateTime? GioRaThucTe { get; set; }

    public string? LoaiDiemDanh { get; set; }

    public virtual ChiNhanh ChiNhanh { get; set; } = null!;

    public virtual Luong? Luong { get; set; }

    public virtual NhanVien NhanVien { get; set; } = null!;
}
