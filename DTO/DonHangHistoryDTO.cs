// File: DonHangHistoryDTO.cs (Không thay đổi)

using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.DTOs
{
    public class DonHangHistoryDTO
    {
        // === THÔNG TIN CƠ BẢN ===
        public int DonHangId { get; set; }
        public DateTime ThoiGianDat { get; set; }
        public string TrangThai { get; set; } = null!;
        public string LoaiDonHang { get; set; } = null!;
        public string PhuongThucTt { get; set; } = null!;

        // === KHÁCH HÀNG ===
        public string TenKhachHang { get; set; } = null!;
        public string? SdtKhachHang { get; set; }

        public decimal TongTienThanhToan { get; set; }
        public decimal TongTienTruocGiam { get; set; }
        public decimal? KhuyenMaiPhanTram { get; set; }
        public int? DiemSuDung { get; set; }

        public ICollection<ChiTietDonHangDTO> ChiTietDonHangs { get; set; } = new List<ChiTietDonHangDTO>();

        public string TenNhanVienOrder { get; set; } = string.Empty;
        public string TenChiNhanh { get; set; } = string.Empty;
        public decimal? ChiPhiKhac { get; internal set; }
    }
}