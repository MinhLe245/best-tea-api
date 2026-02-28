using System;

namespace QLNuoc.Web.API.Models.DTOs;

public class DiemDanhViewModel
{
    public int DiemDanhId { get; set; }
    public int NhanVienId { get; set; }
    public string HoTenNhanVien { get; set; } = null!;
    public int ChiNhanhId { get; set; }
    public string TenCa { get; set; } = null!;
    public DateOnly NgayLam { get; set; }
    public string VaiTro { get; set; } = null!;

    public DateTime GioVaoThucTe { get; set; }
    public DateTime? GioRaThucTe { get; set; }
    public string? LoaiDiemDanh { get; set; }
}