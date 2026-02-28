using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLNuoc.Web.API.DTOs;
using QLNuoc.Web.API.Models;
using System.Linq;

namespace QLNuoc.Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KhachHangController : ControllerBase
    {
        private readonly AppDbContext _context; 

        public KhachHangController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("TaoMoi")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> TaoMoi([FromBody] KhachHangTaoMoiDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (await _context.KhachHangs.AnyAsync(kh => kh.SoDienThoai == dto.SdtKhachHang))
            {
                return Conflict(new { Message = "Số điện thoại này đã tồn tại trong hệ thống tích điểm." });
            }

            var newKhachHang = new KhachHang
            {
                HoTen = dto.TenKhachHang,
                SoDienThoai = dto.SdtKhachHang,
                DiemTichLuy = 0
            };

            _context.KhachHangs.Add(newKhachHang);
            await _context.SaveChangesAsync();

 
            var responseDto = new KhachHangDTO
            {
                KhachHangId = newKhachHang.KhachHangId,
                TenKhachHang = newKhachHang.HoTen,
                SoDienThoai = newKhachHang.SoDienThoai,
                DiemHienCo = newKhachHang.DiemTichLuy ?? 0
            };

            return CreatedAtAction(nameof(TraCuu), new { sdt = responseDto.SoDienThoai }, responseDto);
        }

        [HttpGet("TraCuu")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<KhachHangDTO>> TraCuu([FromQuery] string sdt)
        {
            if (string.IsNullOrWhiteSpace(sdt))
            {
                return BadRequest(new { Message = "Vui lòng cung cấp số điện thoại để tra cứu." });
            }

            var khachHang = await _context.KhachHangs
                                           .FirstOrDefaultAsync(kh => kh.SoDienThoai == sdt);

            if (khachHang == null)
            {
                return NotFound(new { Message = "Không tìm thấy khách hàng với số điện thoại này." });
            }

            var responseDto = new KhachHangDTO
            {
                KhachHangId = khachHang.KhachHangId,
                TenKhachHang = khachHang.HoTen,
                SoDienThoai = khachHang.SoDienThoai,
                DiemHienCo = khachHang.DiemTichLuy ?? 0
            };

            return Ok(responseDto);
        }
    }
}