
using System.Collections.Generic;

public class DonHangSummaryDTO
{

    public int TotalOrdersToday { get; set; }
    public decimal TotalRevenueToday { get; set; }

    public List<DonHangGroupedByDateDTO> GroupedOrders { get; set; }


}