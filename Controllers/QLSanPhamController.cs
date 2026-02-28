using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLNuoc.Web.API.DTOs;
using QLNuoc.Web.API.Models;
using IWebHostEnvironment = Microsoft.AspNetCore.Hosting.IWebHostEnvironment;

namespace QLNuoc.Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QLSanPhamController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public QLSanPhamController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private async Task<string?> SaveImageFile(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            var uploadPath = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return fileName;
        }

     
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SanPhamDisplayDTO>>> GetAll()
        {
            var products = await _context.SanPhams
                .Include(p => p.LoaiSp)
                .AsNoTracking()
                .ToListAsync();

            return products.Select(ToDisplayDTO).ToList();
        }

    
        [HttpGet("{id}")]
        public async Task<ActionResult<SanPhamDisplayDTO>> GetById(int id)
        {
            var p = await _context.SanPhams
                .Include(p => p.LoaiSp)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.SanPhamId == id);

            if (p == null) return NotFound();
            return ToDisplayDTO(p);
        }

       
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] SanPhamCreateUpdateDTO dto)
        {
            if (dto.LoaiSpId == null)
                return BadRequest("Chưa chọn loại sản phẩm.");

            var loai = await _context.LoaiSanPhams.FindAsync(dto.LoaiSpId.Value);
            if (loai == null)
                return BadRequest("Loại sản phẩm không tồn tại.");

            var fileName = await SaveImageFile(dto.AnhFile);

            var sp = new SanPham
            {
                TenSanPham = dto.TenSanPham,
                LoaiSpid = dto.LoaiSpId.Value,
                Anh = fileName
            };

            _context.SanPhams.Add(sp);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = sp.SanPhamId }, ToDisplayDTO(sp));
        }

      
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] SanPhamCreateUpdateDTO dto)
        {
            var sp = await _context.SanPhams.FindAsync(id);
            if (sp == null) return NotFound();

            if (dto.LoaiSpId == null)
                return BadRequest("Chưa chọn loại sản phẩm.");

            var loai = await _context.LoaiSanPhams.FindAsync(dto.LoaiSpId.Value);
            if (loai == null)
                return BadRequest("Loại sản phẩm không tồn tại.");

            sp.TenSanPham = dto.TenSanPham;
            sp.LoaiSpid = dto.LoaiSpId.Value;

            if (dto.AnhFile != null)
            {
                if (!string.IsNullOrEmpty(sp.Anh))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, "images", sp.Anh);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }
                sp.Anh = await SaveImageFile(dto.AnhFile);
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

       
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var sp = await _context.SanPhams.FindAsync(id);
            if (sp == null) return NotFound();

            if (!string.IsNullOrEmpty(sp.Anh))
            {
                var path = Path.Combine(_env.WebRootPath, "images", sp.Anh);
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _context.SanPhams.Remove(sp);
            await _context.SaveChangesAsync();

            return NoContent();
        }

     
        private SanPhamDisplayDTO ToDisplayDTO(SanPham p)
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}/images/";

            return new SanPhamDisplayDTO
            {
                SanPhamId = p.SanPhamId,
                TenSanPham = p.TenSanPham,
                LoaiSpId = p.LoaiSpid,
                TenLoaiSanPham = p.LoaiSp?.TenLoaiSp,
                Anh = !string.IsNullOrEmpty(p.Anh) ? baseUrl + p.Anh : null
            };
        }
    }
}
