using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using QLNuoc.Web.API.Models;
using QLNuoc.Web.API.DTOs.ThongKe;

namespace QLNuoc.Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ThongKeController : ControllerBase
    {
        private readonly AppDbContext _context;
        private const string STATUS_COMPLETED = "Hoàn Thành";

        public ThongKeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("TongQuan")]
        public async Task<ActionResult<TongQuanDto>> GetTongQuan()
        {
            try
            {
                var totalBranches = await _context.ChiNhanhs.CountAsync();
                var activeEmployees = await _context.NhanViens.CountAsync();
                var sevenDaysAgo = DateTime.Today.AddDays(-6);

                var totalRevenuePeriod = await _context.DonHangs
                    .Where(dh => dh.ThoiGianDat >= sevenDaysAgo && dh.ThoiGianDat < DateTime.Today.AddDays(1) && dh.TrangThai == STATUS_COMPLETED)
                    .SumAsync(dh => dh.TongTienThanhToan);

                var result = new TongQuanDto
                {
                    TotalBranches = totalBranches,
                    ActiveEmployees = activeEmployees,
                    TotalRevenuePeriod = totalRevenuePeriod
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("DoanhThuTheoNgay")]
        public async Task<ActionResult<IEnumerable<dynamic>>> GetDoanhThuTheoNgay(
            [FromQuery] DateTime tuNgay,
            [FromQuery] DateTime denNgay)
        {
            try
            {
                var exclusiveDenNgay = denNgay.AddDays(1);

         
                var revenueData = await _context.DonHangs
                    .Where(dh => dh.TrangThai == STATUS_COMPLETED
                                 && dh.ThoiGianDat >= tuNgay
                                 && dh.ThoiGianDat < exclusiveDenNgay)
                    .GroupBy(dh => dh.ThoiGianDat.Date) 
                    .Select(g => new
                    {
                        Ngay = g.Key,
                        TongDoanhThu = g.Sum(dh => dh.TongTienThanhToan)
                    })
                    .ToListAsync(); 

             
                var chartData = Enumerable.Range(0, (exclusiveDenNgay - tuNgay).Days)
                    .Select(offset => tuNgay.AddDays(offset).Date)
                    .Where(date => date < exclusiveDenNgay)
                    .Select(date =>
                    {
                        var revenueEntry = revenueData.FirstOrDefault(d => d.Ngay == date);
                        var revenue = revenueEntry?.TongDoanhThu ?? 0;

                        IDictionary<string, object> dailyData = new System.Dynamic.ExpandoObject();
                        dailyData["name"] = date.ToString("yyyy-MM-dd");
                   
                        dailyData["TotalRevenue"] = revenue;

                        return dailyData;
                    })
                    .ToList();

                return Ok(chartData);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi API DoanhThuTheoNgay: {ex.Message}");
                return StatusCode(500, $"Internal server error in chart API: {ex.Message}");
            }
        }

     
        [HttpGet("ChiNhanh/danhsach")]
        public async Task<ActionResult<IEnumerable<dynamic>>> GetChiNhanhList()
        {
            var branches = await _context.ChiNhanhs
                .Select(cn => new { cn.ChiNhanhId, cn.TenChiNhanh })
                .ToListAsync();

            return Ok(branches);
        }
    }
}