using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLNuoc.Web.API.DTOs;
using QLNuoc.Web.API.Models;

namespace QLNuoc.Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QLKichCoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public QLKichCoController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<KichCoDTO>>> GetAll()
        {
            return await _context.KichCos
                .Select(k => new KichCoDTO
                {
                    KichCoId = k.KichCoId,
                    TenKichCo = k.TenKichCo
                }).ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<KichCoDTO>> Create(KichCoDTO dto)
        {
            var k = new KichCo { TenKichCo = dto.TenKichCo };
            _context.KichCos.Add(k);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = k.KichCoId }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, KichCoDTO dto)
        {
            var k = await _context.KichCos.FindAsync(id);
            if (k == null) return NotFound();
            k.TenKichCo = dto.TenKichCo;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var k = await _context.KichCos.FindAsync(id);
            if (k == null) return NotFound();
            _context.KichCos.Remove(k);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
