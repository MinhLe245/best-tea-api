using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLNuoc.Web.API.Models; // Đảm bảo bạn có Model ChiTietDonHang
using QLNuoc.Web.API.DTOs;    // Đảm bảo bạn có DTO ChiTietDonHangDTO

namespace QLNuoc.Web.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ChiTietDonHangController : ControllerBase
{
    private readonly AppDbContext _context; // Giả định tên DbContext là QLNuocContext

    public ChiTietDonHangController(AppDbContext context)
    {
        _context = context;
    }


    /// <param name="donHangId">ID của Đơn hàng.</param>
    [HttpGet("ByDonHang/{donHangId}")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ChiTietDonHangDTO>))]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<ChiTietDonHangDTO>>> GetChiTietByDonHangId(int donHangId)
    {
        if (_context.ChiTietDonHangs == null)
        {
            return NotFound("Không tìm thấy bảng ChiTietDonHangs trong DB Context.");
        }

        var chiTietList = await _context.ChiTietDonHangs
            .Where(ct => ct.DonHangId == donHangId)
            .Select(ct => new ChiTietDonHangDTO
            {
                SanPhamId = ct.SanPhamId ?? 0,
                Stt = ct.Stt,
                KichCoId = ct.KichCoId ?? 0,  
                SoLuong = ct.SoLuong,
                GiaBanTaiThoiDiem = ct.GiaBanTaiThoiDiem,
                GhiChu = ct.GhiChu
            })
            .ToListAsync();

        if (chiTietList == null || !chiTietList.Any())
        {
            return NotFound($"Không tìm thấy chi tiết nào cho Đơn hàng ID: {donHangId}");
        }

        return Ok(chiTietList);
    }
}