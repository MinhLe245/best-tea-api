
using System;

namespace QLNuoc.Web.API.DTOs
{
    public class KhachHangDTO
    {
        public int KhachHangId { get; set; }
        public string TenKhachHang { get; set; } = null!; 
        public string SoDienThoai { get; set; } = null!;
        public int DiemHienCo { get; set; } 
    }
}