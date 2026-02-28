using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLNuoc.Web.API.DTOs;
using QLNuoc.Web.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace QLNuoc.Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LichSuDonHangController : ControllerBase
    {
        private readonly AppDbContext _context;

        private const string STATUS_COMPLETED = "Hoàn Thành";
        private const string CONTROLLER_ROUTE = "LichSuDonHang";

        public LichSuDonHangController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("danhsach")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DonHangSummaryDTO>> LayLichSuDonHang(
            [FromQuery] int chiNhanhId,
            [FromQuery] DateTime? tuNgay,
            [FromQuery] DateTime? denNgay)
        {
        

            TimeZoneInfo vietnamTimeZone;
            try
            {
                vietnamTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            }
            catch (TimeZoneNotFoundException)
            {
                try
                {
                    vietnamTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");
                }
                catch
                {
                    vietnamTimeZone = TimeZoneInfo.Local;
                }
            }
        
            var todayVietnam = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, vietnamTimeZone).Date;



            var startOfDay = tuNgay?.Date ?? todayVietnam;

            var exclusiveEndOfDay = denNgay?.Date.AddDays(1) ?? todayVietnam.AddDays(1);


         
            var query = _context.DonHangs
                .Include(dh => dh.NhanVienOrderNavigation)
                .Include(dh => dh.ChiNhanh)
                .Include(dh => dh.ChiTietDonHangs)
                    .ThenInclude(ct => ct.SanPham)
       
                .Where(dh => dh.ChiNhanhId == chiNhanhId
                             && dh.ThoiGianDat >= startOfDay
                             && dh.ThoiGianDat < exclusiveEndOfDay);

            var orders = await query.ToListAsync();

            if (!orders.Any())
            {
                return Ok(new DonHangSummaryDTO { TotalOrdersToday = 0, TotalRevenueToday = 0, GroupedOrders = new List<DonHangGroupedByDateDTO>() });
            }

 
            var totalOrders = orders.Count;
            var totalRevenue = orders
                .Where(dh => dh.TrangThai == STATUS_COMPLETED)
                .Sum(dh => dh.TongTienThanhToan);

  
            var historyDtos = orders.Select(dh => new DonHangHistoryDTO
            {
     
                DonHangId = dh.DonHangId,
                ThoiGianDat = dh.ThoiGianDat,
                TrangThai = dh.TrangThai,
                LoaiDonHang = dh.LoaiDonHang,
                PhuongThucTt = dh.PhuongThucTt,

                TenKhachHang = dh.TenKhachHang,
                SdtKhachHang = dh.SdtKhachHang,

       
                TongTienThanhToan = dh.TongTienThanhToan,
                TongTienTruocGiam = dh.TongTienTruocGiam,
                KhuyenMaiPhanTram = dh.KhuyenMai,
                DiemSuDung = dh.DiemSuDung,
                ChiPhiKhac = dh.ChiPhiKhac,

             
                TenNhanVienOrder = dh.NhanVienOrderNavigation?.HoTen ?? "N/A",
                TenChiNhanh = dh.ChiNhanh?.TenChiNhanh ?? "N/A",

      
                ChiTietDonHangs = dh.ChiTietDonHangs.Select(ct => new ChiTietDonHangDTO
                {
                    SanPhamId = (int)ct.SanPhamId,
                    TenSanPham = ct.SanPham?.TenSanPham ?? "Không rõ",
                    Stt = ct.Stt,
                    KichCoId = (int)ct.KichCoId,
                    SoLuong = ct.SoLuong,
                    GiaBanTaiThoiDiem = ct.GiaBanTaiThoiDiem,
                    GhiChu = ct.GhiChu ?? string.Empty
                }).ToList()
            }).ToList();


       
            var groupedOrders = historyDtos
                .GroupBy(dh => dh.ThoiGianDat.Date)
                .Select(group => new DonHangGroupedByDateDTO
                {
                    NgayDatHang = group.Key,
                    SoLuongDonHang = group.Count(),

                    TongDoanhThuNgay = group
                        .Where(dh => dh.TrangThai == STATUS_COMPLETED)
                        .Sum(dh => dh.TongTienThanhToan),

                    ChiTietDonHangTrongNgay = group.ToList()
                })
                .OrderByDescending(g => g.NgayDatHang)
                .ToList();

       
            return Ok(new DonHangSummaryDTO
            {
                TotalOrdersToday = totalOrders,
                TotalRevenueToday = totalRevenue,
                GroupedOrders = groupedOrders
            });
        }
    }
}