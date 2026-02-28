public class TaoDonHangDTO
{
    public int ChiNhanhID { get; set; }
    public int NhanVienOrder { get; set; }
    public string LoaiDonHang { get; set; }
    public string TrangThai { get; set; }       
    public decimal TongTienThanhToan { get; set; }
    public decimal TongTienTruocGiam { get; set; } 
    public int DiemTichLuy { get; set; }        
    public decimal? ChiPhiKhac { get; set; }
    public int? DiemSuDung { get; set; }
    public string PhuongThucTT { get; set; }

    public string TenKhachHang { get; set; }
    public string SdtKhachHang { get; set; }
    public string GhiChuChung { get; set; }
    public decimal? KhuyenMai { get; set; }
    public int? BanID { get; set; }
    public int? KhachHangID { get; set; }

    public List<ChiTietDonHangDTO> DanhSachChiTiet { get; set; }
}