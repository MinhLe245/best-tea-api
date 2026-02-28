using System;
using System.ComponentModel.DataAnnotations;

namespace QLNuoc.Web.API.Models.DTOs
{
    public class PhanCaRequest
    {
        [Required]
        public int NhanVienId { get; set; }

        [Required]
        public int ChiNhanhId { get; set; }

        [Required]
        public int CaLamViecId { get; set; }

        [Required]
        public DateOnly NgayLam { get; set; }

        [Required]
        [StringLength(100)]
        public string VaiTroCa { get; set; } = null!;
    }
}