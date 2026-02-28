using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLNuoc.Web.API.DTOs;
using QLNuoc.Web.API.Models;

namespace QLNuoc.Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuChiNhanhController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MenuChiNhanhController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet("ChiNhanh/{chiNhanhId}")]
        public async Task<ActionResult<IEnumerable<MenuChiNhanhDTO>>> GetMenuChiNhanh(int chiNhanhId)
        {
           
            var allSizes = await _context.KichCos.AsNoTracking().ToListAsync();

            var menus = await _context.MenuChiNhanhs
                .Where(x => x.ChiNhanhId == chiNhanhId)
                .Include(x => x.SanPham).ThenInclude(sp => sp.LoaiSp)
                .Include(x => x.KichCo)
                .AsNoTracking()
                .ToListAsync();

            var result = menus
                .GroupBy(x => x.SanPhamId)
                .Select(g =>
                {
                    var first = g.First();

                    return new MenuChiNhanhDTO
                    {
                        SanPhamId = first.SanPhamId,
                        ChiNhanhId = first.ChiNhanhId,
                        TenSanPham = first.SanPham.TenSanPham,
                        HinhAnh = first.SanPham.Anh,
                        TenLoaiSanPham = first.SanPham.LoaiSp!.TenLoaiSp,
                        TrangThaiHienThi = first.TrangThaiHienThi,

                        GiaTheoKichCos = allSizes.Select(size =>
                        {
                            var row = g.FirstOrDefault(x => x.KichCoId == size.KichCoId);

                            return new MenuGiaTheoKichCoDTO
                            {
                                SanPhamId = first.SanPhamId,
                                ChiNhanhId = first.ChiNhanhId,
                                KichCoId = size.KichCoId,
                                TenKichCo = size.TenKichCo,
                                GiaBanCoBan = row?.GiaBanCoBan ?? 0
                            };
                        }).ToList()
                    };
                }).ToList();

            return Ok(result);
        }

     
        [HttpPost]
        public async Task<IActionResult> AddSanPhamMenu(MenuChiNhanhCreateDTO dto)
        {
            var exists = await _context.MenuChiNhanhs.AnyAsync(x =>
                x.SanPhamId == dto.SanPhamId &&
                x.ChiNhanhId == dto.ChiNhanhId);

            if (exists)
                return BadRequest("Sản phẩm đã tồn tại");

        
            _context.MenuChiNhanhs.Add(new MenuChiNhanh
            {
                SanPhamId = dto.SanPhamId,
                ChiNhanhId = dto.ChiNhanhId,
                TrangThaiHienThi = dto.TrangThaiHienThi,
                KichCoId = null,
                GiaBanCoBan = 0
            });

            await _context.SaveChangesAsync();
            return Ok();
        }



        [HttpDelete("{sanPhamId}/{chiNhanhId}")]
        public async Task<ActionResult> DeleteSanPhamMenu(int sanPhamId, int chiNhanhId)
        {
            var menu = await _context.MenuChiNhanhs
                .FirstOrDefaultAsync(m => m.SanPhamId == sanPhamId && m.ChiNhanhId == chiNhanhId);

            if (menu == null) return NotFound("Không tìm thấy sản phẩm trong menu.");

            _context.MenuChiNhanhs.Remove(menu);
            await _context.SaveChangesAsync();
            return Ok();
        }

    
      
        [HttpPut("Gia")]
        public async Task<IActionResult> UpsertGia(MenuGiaTheoKichCoDTO dto)
        {
           
            if (!dto.SanPhamId.HasValue || !dto.ChiNhanhId.HasValue || !dto.KichCoId.HasValue)
            {
              
                return BadRequest(new { Message = "Thiếu một trong các khóa chính: SanPhamId, ChiNhanhId, hoặc KichCoId." });
            }

            var sanPhamId = dto.SanPhamId.Value;
            var chiNhanhId = dto.ChiNhanhId.Value;
            var kichCoId = dto.KichCoId.Value;

         
            var giaBanCoBan = dto.GiaBanCoBan ?? 0;

      
            var parentRow = await _context.MenuChiNhanhs.FirstOrDefaultAsync(x =>
                x.SanPhamId == sanPhamId &&
                x.ChiNhanhId == chiNhanhId &&
                x.KichCoId == null);

            if (parentRow != null)
            {
                _context.MenuChiNhanhs.Remove(parentRow);
            }

         
            var row = await _context.MenuChiNhanhs.FirstOrDefaultAsync(x =>
                x.SanPhamId == sanPhamId &&
                x.ChiNhanhId == chiNhanhId &&
                x.KichCoId == kichCoId);

            if (row != null)
            {
                row.GiaBanCoBan = giaBanCoBan;
            }
            else
            {
                _context.MenuChiNhanhs.Add(new MenuChiNhanh
                {
                    SanPhamId = sanPhamId,
                    ChiNhanhId = chiNhanhId,
                    KichCoId = kichCoId,
                    GiaBanCoBan = giaBanCoBan,
                    TrangThaiHienThi = true
                });
            }

           
            try
            {
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (DbUpdateException ex)
            {
             
       
                return BadRequest(new { Message = "Lỗi Database: Không thể cập nhật/thêm dữ liệu. Kiểm tra ID sản phẩm/chi nhánh/kích cỡ có tồn tại không.", Detail = ex.InnerException?.Message });
            }
        }
    }
}