using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class TuyChonDat
{
    public int DonHangId { get; set; }

    public int Stt { get; set; }

    public int TuyChonThemId { get; set; }

    public int SoLuong { get; set; }

    public virtual ChiTietDonHang ChiTietDonHang { get; set; } = null!;

    public virtual TuyChonThem TuyChonThem { get; set; } = null!;
}
