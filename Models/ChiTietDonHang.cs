using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class ChiTietDonHang
{
    public int DonHangId { get; set; }

    public int Stt { get; set; }

    public int? SanPhamId { get; set; }

    public int? KichCoId { get; set; }

    public int SoLuong { get; set; }

    public decimal GiaBanTaiThoiDiem { get; set; }

    public string? GhiChu { get; set; }

    public virtual DonHang DonHang { get; set; } = null!;

    public virtual KichCo? KichCo { get; set; }

    public virtual SanPham? SanPham { get; set; }

    public virtual ICollection<TuyChonDat> TuyChonDats { get; set; } = new List<TuyChonDat>();
}
