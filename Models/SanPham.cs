using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class SanPham
{
    public int SanPhamId { get; set; }

    public string TenSanPham { get; set; } = null!;

    public int? LoaiSpid { get; set; }

    public string? Anh { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual LoaiSanPham? LoaiSp { get; set; }

    public virtual ICollection<MenuChiNhanh> MenuChiNhanhs { get; set; } = new List<MenuChiNhanh>();
}
