
using QLNuoc.Web.API.DTOs;

public class DonHangGroupedByDateDTO
{
    public DateTime NgayDatHang { get; set; }
    public int SoLuongDonHang { get; set; }
    public decimal TongDoanhThuNgay { get; set; }
    public List<DonHangHistoryDTO> ChiTietDonHangTrongNgay { get; set; } 
}