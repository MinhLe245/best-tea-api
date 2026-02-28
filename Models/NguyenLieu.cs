using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class NguyenLieu
{
    public int NguyenLieuId { get; set; }

    public string TenNguyenLieu { get; set; } = null!;

    public string DonViTinh { get; set; } = null!;

    public virtual ICollection<TonKho> TonKhos { get; set; } = new List<TonKho>();
}
