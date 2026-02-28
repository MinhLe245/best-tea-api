using System;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Models;

public partial class TuyChonThem
{
    public int TuyChonThemId { get; set; }

    public string TenTuyChon { get; set; } = null!;

    public string? LoaiTuyChon { get; set; }

    public decimal? GiaThem { get; set; }

    public virtual ICollection<TuyChonDat> TuyChonDats { get; set; } = new List<TuyChonDat>();
}
