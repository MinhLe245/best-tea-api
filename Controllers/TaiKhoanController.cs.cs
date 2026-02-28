using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLNuoc.Web.API.Models;

namespace QLNuoc.Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaiKhoanController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TaiKhoanController(AppDbContext context)
        {
            _context = context;
        }

   

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] TaiKhoanDTO dto)
        {
            if (dto == null)
            {
                return BadRequest(new { message = "Không có dữ liệu gửi lên!" });
            }

     
            var taiKhoan = await _context.TaiKhoans
                .Include(t => t.ChiNhanh)
                .Include(t => t.NhanVien)
                .FirstOrDefaultAsync(x => x.TenDangNhap == dto.TenDangNhap);

            if (taiKhoan == null)
            {
                return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu!" });
            }

     
            if (taiKhoan.MatKhauHash != dto.MatKhau)
            {
                return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu!" });
            }

            int? nhanVienId = taiKhoan.NhanVienId;
            string tenNhanVien = taiKhoan.NhanVien?.HoTen;

            if ((taiKhoan.VaiTro == "Order" || taiKhoan.VaiTro == "QLChiNhanh") && nhanVienId == null)
            {
                return BadRequest(new
                {
                    message = $"Lỗi: Tài khoản '{taiKhoan.TenDangNhap}' role '{taiKhoan.VaiTro}' chưa được gán Nhân viên. Vui lòng cập nhật trong bảng TaiKhoan."
                });
            }

       
            return Ok(new
            {
                token = "mock-token-123",
                role = taiKhoan.VaiTro, // "Admin", "Order", "QLChiNhanh"
                userName = taiKhoan.TenDangNhap,
                NhanVienId = nhanVienId,
                TenNhanVien = tenNhanVien,
                ChiNhanhId = taiKhoan.ChiNhanhId,
                TenChiNhanh = taiKhoan.ChiNhanh?.TenChiNhanh
            });
        }
     
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.TaiKhoans
                .Include(t => t.ChiNhanh)
                .Include(t => t.NhanVien) 
                .Select(t => new
                {
                    t.TaiKhoanId,
                    t.TenDangNhap,
                    t.VaiTro,
                    t.NhanVienId,
                    TenNhanVien = t.NhanVien != null ? t.NhanVien.HoTen : null, 
                    t.ChiNhanhId,
                    TenChiNhanh = t.ChiNhanh != null ? t.ChiNhanh.TenChiNhanh : null
                })
                .ToListAsync();

            return Ok(list);
        }

        // ================================================
        //               GET BY ID
        // ================================================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tk = await _context.TaiKhoans
                .Include(t => t.ChiNhanh)
                .Include(t => t.NhanVien)
                .FirstOrDefaultAsync(t => t.TaiKhoanId == id);

            if (tk == null)
                return NotFound(new { message = "Không tìm thấy tài khoản!" });

            return Ok(new
            {
                tk.TaiKhoanId,
                tk.TenDangNhap,
                tk.VaiTro,
                tk.NhanVienId,
                TenNhanVien = tk.NhanVien?.HoTen,
                tk.ChiNhanhId,
                TenChiNhanh = tk.ChiNhanh?.TenChiNhanh
            });
        }

        // ================================================
        //                 CREATE
        // ================================================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TaiKhoanDTO dto)
        {
            if (dto == null)
                return BadRequest("Dữ liệu không hợp lệ!");

            // Kiểm tra trùng username
            bool existed = await _context.TaiKhoans
                .AnyAsync(x => x.TenDangNhap == dto.TenDangNhap);

            if (existed)
                return BadRequest("Tên đăng nhập đã tồn tại!");

            // 🔥 VALIDATION: Role Order/QLChiNhanh phải có NhanVienId
            if ((dto.VaiTro == "Order" || dto.VaiTro == "QLChiNhanh") && dto.NhanVienId == null)
            {
                return BadRequest("Tài khoản Order/QLChiNhanh phải được gán Nhân viên!");
            }

            var tk = new TaiKhoan
            {
                TenDangNhap = dto.TenDangNhap,
                MatKhauHash = dto.MatKhau, // ⚠️ Nên hash password
                VaiTro = dto.VaiTro,
                NhanVienId = dto.NhanVienId,
                ChiNhanhId = dto.ChiNhanhId
            };

            _context.TaiKhoans.Add(tk);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tạo tài khoản thành công!", data = tk });
        }

        // ================================================
        //                  UPDATE
        // ================================================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TaiKhoanDTO dto)
        {
            var tk = await _context.TaiKhoans.FindAsync(id);

            if (tk == null)
                return NotFound("Không tìm thấy tài khoản!");

            // 🔥 VALIDATION: Role Order/QLChiNhanh phải có NhanVienId
            if ((dto.VaiTro == "Order" || dto.VaiTro == "QLChiNhanh") && dto.NhanVienId == null)
            {
                return BadRequest("Tài khoản Order/QLChiNhanh phải được gán Nhân viên!");
            }

            tk.TenDangNhap = dto.TenDangNhap;
            tk.VaiTro = dto.VaiTro;
            tk.NhanVienId = dto.NhanVienId;
            tk.ChiNhanhId = dto.ChiNhanhId;

            // Nếu gửi mật khẩu mới thì cập nhật
            if (!string.IsNullOrEmpty(dto.MatKhau))
                tk.MatKhauHash = dto.MatKhau; // ⚠️ Nên hash

            await _context.SaveChangesAsync();

            return Ok(new { message = "Cập nhật thành công!" });
        }

        // ================================================
        //                  DELETE
        // ================================================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var tk = await _context.TaiKhoans.FindAsync(id);

            if (tk == null)
                return NotFound("Không tìm thấy tài khoản!");

            _context.TaiKhoans.Remove(tk);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Xóa tài khoản thành công!" });
        }
    }
}