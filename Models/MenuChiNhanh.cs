using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class MenuChiNhanh
{
    public int MenuId { get; set; }

    public int ChiNhanhId { get; set; }

    public int SanPhamId { get; set; }

    public bool TrangThaiHienThi { get; set; }

    public int? KichCoId { get; set; }

    public decimal GiaBanCoBan { get; set; }

    public virtual ChiNhanh ChiNhanh { get; set; } = null!;

    public virtual KichCo? KichCo { get; set; }

    public virtual SanPham SanPham { get; set; } = null!;
}
