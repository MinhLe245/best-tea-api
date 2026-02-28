using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class DonHang
{
    public int DonHangId { get; set; }

    public int? ChiNhanhId { get; set; }

    public int? KhachHangId { get; set; }

    public int? NhanVienOrder { get; set; }

    public DateTime ThoiGianDat { get; set; }

    public int? DiemSuDung { get; set; }

    public int? DiemTichLuy { get; set; }

    public decimal TongTienTruocGiam { get; set; }

    public decimal? ChiPhiKhac { get; set; }

    public decimal TongTienThanhToan { get; set; }

    public string TrangThai { get; set; } = null!;

    public string PhuongThucTt { get; set; } = null!;

    public string LoaiDonHang { get; set; } = null!;

    public string TenKhachHang { get; set; } = null!;

    public string? SdtKhachHang { get; set; }

    public string? GhiChuChung { get; set; }

    public decimal? KhuyenMai { get; set; }

    public virtual ICollection<ApDungKhuyenMai> ApDungKhuyenMais { get; set; } = new List<ApDungKhuyenMai>();

    public virtual ChiNhanh? ChiNhanh { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual KhachHang? KhachHang { get; set; }

    public virtual NhanVien? NhanVienOrderNavigation { get; set; }
}
