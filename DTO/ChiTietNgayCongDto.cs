using System;

namespace QLNuoc.Web.API.DTOs
{
    public class ChiTietNgayCongDto
    {
        public DateOnly NgayLam { get; set; }
        public string TenCa { get; set; } = null!;
        public DateTime GioVao { get; set; }
        public DateTime? GioRa { get; set; }
        public decimal SoGioLam { get; set; }   
}
