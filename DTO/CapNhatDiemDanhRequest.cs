using System;
using System.ComponentModel.DataAnnotations;

namespace QLNuoc.Web.API.Models.DTOs;

public class CapNhatDiemDanhRequest
{

    public int DiemDanhId { get; set; }

    [Required]
    public int NhanVienId { get; set; }

    [Required]
    public int ChiNhanhId { get; set; }

    [Required]
    public string TenCa { get; set; } = null!; 

    [Required]
    public DateOnly NgayLam { get; set; }

    [Required]
    [StringLength(5)]
    public string GioVao { get; set; } = null!;

    [Required]
    [StringLength(5)]
    public string GioRa { get; set; } = null!; 
}