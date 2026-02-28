namespace QLNuoc.Web.API.DTOs
{
    public class NhanVienDTO
    {
        public int NhanVienId { get; set; }
        public string HoTen { get; set; } = null!;
        public string? SoDienThoai { get; set; }
        public string? VaiTro { get; set; }
        public int? ChiNhanhId { get; set; }
        public DateOnly NgaySinh { get; set; }
    }

    public class CreateNhanVienDTO
    {
        public string HoTen { get; set; } = null!;
        public string? SoDienThoai { get; set; }
        public string? VaiTro { get; set; }
        public int? ChiNhanhId { get; set; }
        public DateOnly NgaySinh { get; set; }
    }

    public class UpdateNhanVienDTO
    {
        public string HoTen { get; set; } = null!;
        public string? SoDienThoai { get; set; }
        public string? VaiTro { get; set; }
        public int? ChiNhanhId { get; set; }
        public DateOnly NgaySinh { get; set; }
    }
}
