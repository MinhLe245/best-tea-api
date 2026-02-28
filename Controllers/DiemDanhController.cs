using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLNuoc.Web.API.Models;
using QLNuoc.Web.API.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace QLNuoc.Web.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DiemDanhController : ControllerBase
{
    private readonly AppDbContext _context;

    public DiemDanhController(AppDbContext context)
    {
        _context = context;
    }


    [HttpGet("ChiNhanh/{chiNhanhId}/TuNgay/{startDateString}")]
    public async Task<ActionResult<IEnumerable<DiemDanhViewModel>>> GetDiemDanh(int chiNhanhId, string startDateString)
    {
        if (!DateOnly.TryParse(startDateString, out var startDate))
        {
            return BadRequest(new { message = "Ngày bắt đầu không hợp lệ." });
        }

        var endDate = startDate.AddDays(13);

        try
        {
            var results = await _context.DiemDanhs
                .Where(d => d.ChiNhanhId == chiNhanhId && d.NgayLam >= startDate && d.NgayLam <= endDate)
                .Include(d => d.NhanVien)
                .Select(d => new DiemDanhViewModel
                {
                    DiemDanhId = d.DiemDanhId,
                    NhanVienId = d.NhanVienId,
                    HoTenNhanVien = d.NhanVien.HoTen,
                    TenCa = d.TenCa,
                    NgayLam = d.NgayLam,
                    VaiTro = d.NhanVien.VaiTro, 
                    GioVaoThucTe = d.GioVaoThucTe,
                    GioRaThucTe = d.GioRaThucTe,
                    ChiNhanhId = d.ChiNhanhId,
                    LoaiDiemDanh = d.LoaiDiemDanh
                })
                .ToListAsync();

            return Ok(results);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Lỗi truy vấn điểm danh: {ex.Message}");
            return StatusCode(500, new { message = "Lỗi Server khi tải lịch điểm danh. Vui lòng kiểm tra log Server." });
        }
    }


    [HttpPut("CapNhatGio")]
    public async Task<IActionResult> CapNhatGio([FromBody] CapNhatDiemDanhRequest request)
    {
        if (!ModelState.IsValid ||
            !TimeSpan.TryParse(request.GioVao, out var timeVao) ||
            !TimeSpan.TryParse(request.GioRa, out var timeRa))
        {
            return BadRequest(new { message = "Dữ liệu Giờ Vào/Ra hoặc tham số không hợp lệ. Cần HH:mm." });
        }

    
        var ngayLamDate = request.NgayLam.ToDateTime(TimeOnly.MinValue);
        var gioVaoThucTe = ngayLamDate.Add(timeVao);
        var gioRaThucTe = ngayLamDate.Add(timeRa);

        if (gioRaThucTe <= gioVaoThucTe)
        {
            return BadRequest(new { message = "Giờ kết thúc phải sau Giờ bắt đầu." });
        }

        try
        {
           
            var diemDanh = await _context.DiemDanhs
                .FirstOrDefaultAsync(d => d.NhanVienId == request.NhanVienId &&
                                          d.TenCa == request.TenCa &&
                                          d.NgayLam == request.NgayLam);

            if (diemDanh == null)
            {
             
                if (!await _context.NhanViens.AnyAsync(n => n.NhanVienId == request.NhanVienId && n.ChiNhanhId == request.ChiNhanhId))
                {
                    return NotFound(new { message = "Nhân viên không tồn tại hoặc không thuộc Chi nhánh này." });
                }

                diemDanh = new DiemDanh
                {
                    NhanVienId = request.NhanVienId,
                    ChiNhanhId = request.ChiNhanhId,
                    TenCa = request.TenCa,
                    NgayLam = request.NgayLam,
                    GioVaoThucTe = gioVaoThucTe,
                    GioRaThucTe = gioRaThucTe,
                    LoaiDiemDanh = "HoanThanh",
                    LuongId = null
                };
                _context.DiemDanhs.Add(diemDanh);
            }
            else
            {
      
                diemDanh.GioVaoThucTe = gioVaoThucTe;
                diemDanh.GioRaThucTe = gioRaThucTe;
                diemDanh.LoaiDiemDanh = "HoanThanh";
                _context.DiemDanhs.Update(diemDanh);
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Cập nhật giờ làm thủ công thành công.",
                diemDanhId = diemDanh.DiemDanhId,
                gioVaoThucTe = diemDanh.GioVaoThucTe,
                gioRaThucTe = diemDanh.GioRaThucTe
            });
        }
        catch (DbUpdateException ex)
        {
        
            return Conflict(new { message = "Lỗi DB: Bản ghi điểm danh cho nhân viên này, ca này đã tồn tại.", details = ex.InnerException?.Message });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Lỗi Cập nhật giờ làm: {ex.Message}");
            return StatusCode(500, new { message = "Lỗi Server khi xử lý cập nhật giờ làm." });
        }
    }
}