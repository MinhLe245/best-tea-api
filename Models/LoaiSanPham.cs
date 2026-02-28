using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class LoaiSanPham
{
    public int LoaiSpid { get; set; }

    public string TenLoaiSp { get; set; } = null!;

    public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
}
