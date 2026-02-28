using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLNuoc.Web.API.Models;
using QLNuoc.Web.API.DTOs;

namespace QLNuoc.Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NhanVienController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NhanVienController(AppDbContext context)
        {
            _context = context;
        }

   
        [HttpGet]
        public async Task<ActionResult<IEnumerable<NhanVienDTO>>> GetNhanViens()
        {
            return await _context.NhanViens
                .Select(nv => new NhanVienDTO
                {
                    NhanVienId = nv.NhanVienId,
                    HoTen = nv.HoTen,
                    SoDienThoai = nv.SoDienThoai,
                    VaiTro = nv.VaiTro,
                    ChiNhanhId = nv.ChiNhanhId,
                    NgaySinh = nv.NgaySinh
                })
                .ToListAsync();
        }

      
        [HttpGet("ByChiNhanh/{chiNhanhId}")]
        public async Task<ActionResult<IEnumerable<NhanVienDTO>>> GetNhanViensByChiNhanh(int chiNhanhId)
        {
            var nhanViens = await _context.NhanViens
                .Where(nv => nv.ChiNhanhId == chiNhanhId)
                .Select(nv => new NhanVienDTO
                {
                    NhanVienId = nv.NhanVienId,
                    HoTen = nv.HoTen,
                    SoDienThoai = nv.SoDienThoai,
                    VaiTro = nv.VaiTro,
                    ChiNhanhId = nv.ChiNhanhId,
                    NgaySinh = nv.NgaySinh
                })
                .ToListAsync();

            return Ok(nhanViens);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<NhanVienDTO>> GetNhanVien(int id)
        {
            var nv = await _context.NhanViens.FindAsync(id);

            if (nv == null)
            {
                return NotFound();
            }

            return new NhanVienDTO
            {
                NhanVienId = nv.NhanVienId,
                HoTen = nv.HoTen,
                SoDienThoai = nv.SoDienThoai,
                VaiTro = nv.VaiTro,
                ChiNhanhId = nv.ChiNhanhId,
                NgaySinh = nv.NgaySinh
            };
        }

        [HttpPost]
        public async Task<ActionResult<NhanVienDTO>> CreateNhanVien([FromBody] CreateNhanVienDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nv = new NhanVien
            {
                HoTen = dto.HoTen,
                SoDienThoai = dto.SoDienThoai,
                VaiTro = dto.VaiTro,
                ChiNhanhId = dto.ChiNhanhId,
                NgaySinh = dto.NgaySinh
            };

            _context.NhanViens.Add(nv);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
               
                return BadRequest(new
                {
                    message = "Lỗi khi thêm nhân viên.",
                    details = "Dữ liệu vi phạm ràng buộc cơ sở dữ liệu (ví dụ: Số điện thoại đã tồn tại hoặc Chi nhánh không hợp lệ)."
                });
            }

            var result = new NhanVienDTO
            {
                NhanVienId = nv.NhanVienId,
                HoTen = nv.HoTen,
                SoDienThoai = nv.SoDienThoai,
                VaiTro = nv.VaiTro,
                ChiNhanhId = nv.ChiNhanhId,
                NgaySinh = nv.NgaySinh
            };

            return CreatedAtAction(nameof(GetNhanVien), new { id = nv.NhanVienId }, result);
        }

       
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNhanVien(int id, [FromBody] UpdateNhanVienDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var nv = await _context.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();

            nv.HoTen = dto.HoTen;
            nv.SoDienThoai = dto.SoDienThoai;
            nv.VaiTro = dto.VaiTro;
            nv.ChiNhanhId = dto.ChiNhanhId;
            nv.NgaySinh = dto.NgaySinh;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
             
                return BadRequest(new
                {
                    message = "Lỗi khi cập nhật nhân viên.",
                    details = "Dữ liệu vi phạm ràng buộc cơ sở dữ liệu (ví dụ: Số điện thoại đã tồn tại hoặc Chi nhánh không hợp lệ)."
                });
            }

            return NoContent();
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNhanVien(int id)
        {
            var nv = await _context.NhanViens.FindAsync(id);
            if (nv == null) return NotFound();

            _context.NhanViens.Remove(nv);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}   