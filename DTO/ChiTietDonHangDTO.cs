public class ChiTietDonHangDTO
{

    public int SanPhamId { get; set; }
    public int Stt { get; set; }
    public int KichCoId { get; set; }
    public int SoLuong { get; set; }
    public decimal GiaBanTaiThoiDiem { get; set; }

    public string GhiChu { get; set; }
    public string? TenSanPham { get; internal set; }
}