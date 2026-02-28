
using System.ComponentModel.DataAnnotations;

namespace QLNuoc.Web.API.DTOs
{
    public class KhachHangTaoMoiDTO
    {
        [Required(ErrorMessage = "Tên khách hàng là bắt buộc.")]
        public string TenKhachHang { get; set; } = null!;

        [Required(ErrorMessage = "Số điện thoại là bắt buộc.")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string SdtKhachHang { get; set; } = null!; 
    }
}