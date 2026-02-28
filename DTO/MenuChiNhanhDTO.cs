using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QLNuoc.Web.API.DTOs
{

    public class MenuChiNhanhDTO
    {
        public int SanPhamId { get; set; }
        public int ChiNhanhId { get; set; }
        public string TenSanPham { get; set; } = null!;
        public string? HinhAnh { get; set; }
        public string? TenLoaiSanPham { get; set; }
        public bool TrangThaiHienThi { get; set; }

        public List<MenuGiaTheoKichCoDTO> GiaTheoKichCos { get; set; } = new();
    }


    public class MenuGiaTheoKichCoDTO
    {
   
        [Required]
        public int? SanPhamId { get; set; }
        [Required]
        public int? ChiNhanhId { get; set; }
        [Required]
        public int? KichCoId { get; set; }


        public decimal? GiaBanCoBan { get; set; }

 
        public string? TenKichCo { get; set; }
    }

  
    public class MenuChiNhanhCreateDTO
    {
        public int SanPhamId { get; set; }
        public int ChiNhanhId { get; set; }
        public bool TrangThaiHienThi { get; set; } = true;


        public class MenuGiaTheoKichCoDTO
        {
            
            public int? SanPhamId { get; set; }
            public int? ChiNhanhId { get; set; }
            public int? KichCoId { get; set; }

      
            public decimal? GiaBanCoBan { get; set; }

       
            public string? TenKichCo { get; set; }
        }

    }
}