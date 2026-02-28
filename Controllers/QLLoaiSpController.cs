using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLNuoc.Web.API.DTOs;
using QLNuoc.Web.API.Models;

namespace QLNuoc.Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QLLoaiSpController : ControllerBase
    {
        private readonly AppDbContext _context;
        public QLLoaiSpController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoaiSanPhamDTO>>> GetAll()
        {
            return await _context.LoaiSanPhams
                .Select(c => new LoaiSanPhamDTO
                {
                    LoaiSpId = c.LoaiSpid,
                    TenLoaiSp = c.TenLoaiSp
                }).ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<LoaiSanPhamDTO>> Create(LoaiSanPhamDTO dto)
        {
            var c = new LoaiSanPham { TenLoaiSp = dto.TenLoaiSp };
            _context.LoaiSanPhams.Add(c);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = c.LoaiSpid }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, LoaiSanPhamDTO dto)
        {
            var c = await _context.LoaiSanPhams.FindAsync(id);
            if (c == null) return NotFound();
            c.TenLoaiSp = dto.TenLoaiSp;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
       
            var loai = await _context.LoaiSanPhams
                .Include(l => l.SanPhams) 
                .FirstOrDefaultAsync(l => l.LoaiSpid == id);

            if (loai == null) return NotFound();

            
            if (loai.SanPhams.Any())
            {
                _context.SanPhams.RemoveRange(loai.SanPhams);
            }

     
            _context.LoaiSanPhams.Remove(loai);

            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
