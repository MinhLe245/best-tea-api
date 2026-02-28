namespace QLNuoc.Web.API.DTOs.ThongKe
{
    public class TongQuanDto
    {
        public int TotalBranches { get; set; }
        public int ActiveEmployees { get; set; }
        public decimal TotalRevenuePeriod { get; set; }
    }

    public class TopProductDto
    {
        public int? SanPhamId { get; set; }
        public int? KichCoId { get; set; }
        public string TenSanPham { get; set; }
        public string TenKichCo { get; set; }
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}