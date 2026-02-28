using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class TonKho
{
    public int TonKhoId { get; set; }

    public int? ChiNhanhId { get; set; }

    public int? NguyenLieuId { get; set; }

    public decimal SoLuongTon { get; set; }

    public DateOnly? NgayHetHan { get; set; }

    public virtual ChiNhanh? ChiNhanh { get; set; }

    public virtual NguyenLieu? NguyenLieu { get; set; }
}
