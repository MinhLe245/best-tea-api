using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class KichCo
{
    public int KichCoId { get; set; }

    public string TenKichCo { get; set; } = null!;

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<MenuChiNhanh> MenuChiNhanhs { get; set; } = new List<MenuChiNhanh>();
}
