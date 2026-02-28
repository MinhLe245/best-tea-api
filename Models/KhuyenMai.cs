using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class KhuyenMai
{
    public int Kmid { get; set; }

    public string TenKhuyenMai { get; set; } = null!;

    public string? LoaiKm { get; set; }

    public decimal GiaTriGiam { get; set; }

    public DateOnly? NgayKetThuc { get; set; }

    public virtual ICollection<ApDungKhuyenMai> ApDungKhuyenMais { get; set; } = new List<ApDungKhuyenMai>();
}
