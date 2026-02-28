using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLNuoc.Web.API.Models; 
using QLNuoc.Web.API.DTO; 

[Route("api/[controller]")]
[ApiController]
public class ChiNhanhController : ControllerBase
{
    private readonly AppDbContext _context;

    public ChiNhanhController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ChiNhanhDTO>>> GetChiNhanhs()
    {
        if (_context.ChiNhanhs == null)
        {
            return NotFound("Dịch vụ Chi nhánh chưa sẵn sàng hoặc dữ liệu rỗng.");
        }

        var chiNhanhDTOs = await _context.ChiNhanhs
            .Select(cn => new ChiNhanhDTO
            {
                ChiNhanhId = cn.ChiNhanhId,
                TenChiNhanh = cn.TenChiNhanh,
                DiaChi = cn.DiaChi
            })
            .ToListAsync();

        return Ok(chiNhanhDTOs);
    }

    [HttpPost]
    public async Task<ActionResult<ChiNhanhDTO>> PostChiNhanh(ChiNhanhDTO chiNhanhDTO)
    {
        if (_context.ChiNhanhs == null)
        {
            return Problem("Entity set 'QLNuocDbContext.ChiNhanhs' is null.");
        }

     
        var chiNhanh = new ChiNhanh
        {
            TenChiNhanh = chiNhanhDTO.TenChiNhanh,
            DiaChi = chiNhanhDTO.DiaChi,
          
        };

        _context.ChiNhanhs.Add(chiNhanh);
        await _context.SaveChangesAsync();

       
        chiNhanhDTO.ChiNhanhId = chiNhanh.ChiNhanhId;

        return CreatedAtAction(nameof(GetChiNhanhs), new { id = chiNhanhDTO.ChiNhanhId }, chiNhanhDTO);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutChiNhanh(int id, ChiNhanhDTO chiNhanhDTO)
    {
      
        if (id != chiNhanhDTO.ChiNhanhId)
        {
            return BadRequest("ID trong URL không khớp với ID trong dữ liệu chi nhánh.");
        }

        var chiNhanh = await _context.ChiNhanhs.FindAsync(id);
        if (chiNhanh == null)
        {
            return NotFound($"Không tìm thấy Chi nhánh với ID = {id}");
        }

     
        chiNhanh.TenChiNhanh = chiNhanhDTO.TenChiNhanh;
        chiNhanh.DiaChi = chiNhanhDTO.DiaChi;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
          
            if (!_context.ChiNhanhs.Any(e => e.ChiNhanhId == id))
            {
                return NotFound($"Chi nhánh với ID = {id} không tồn tại.");
            }
            else
            {
                throw;
            }
        }

      
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteChiNhanh(int id)
    {
        if (_context.ChiNhanhs == null)
        {
            return NotFound("Entity set 'QLNuocDbContext.ChiNhanhs' is null.");
        }

     
        var chiNhanh = await _context.ChiNhanhs.FindAsync(id);
        if (chiNhanh == null)
        {
            return NotFound($"Không tìm thấy Chi nhánh với ID = {id}");
        }

      
        _context.ChiNhanhs.Remove(chiNhanh);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}