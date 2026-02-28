
using System.Collections.Generic;

namespace QLNuoc.Web.API.DTOs
{
    public class KichCoGiaDTO
    {
        public int KichCoId { get; set; }
        public string TenKichCo { get; set; } = null!;
        public decimal GiaBanCoBan { get; set; }
    }

    public class SanPhamDisplayDTO
    {
        public int SanPhamId { get; set; }
        public string TenSanPham { get; set; } = null!;
        public int? LoaiSpId { get; set; }
        public string? TenLoaiSanPham { get; set; }
        public string? Anh { get; set; }
        public List<KichCoGiaDTO> GiaTheoKichCos { get; set; } = new List<KichCoGiaDTO>();
        public decimal? GiaThapNhat { get; set; }
        public decimal? GiaCaoNhat { get; set; }
    }

    public class SanPhamCreateUpdateDTO
    {
        public string TenSanPham { get; set; } = null!;
        public int? LoaiSpId { get; set; }
        public IFormFile? AnhFile { get; set; }
        public string GiaTheoKichCosJson { get; set; } = "[]";
    }
}
