using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class ApDungKhuyenMai
{
    public int DonHangId { get; set; }

    public int Kmid { get; set; }

    public decimal SoTienGiam { get; set; }

    public virtual DonHang DonHang { get; set; } = null!;

    public virtual KhuyenMai Km { get; set; } = null!;
}
