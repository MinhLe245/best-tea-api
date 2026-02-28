using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLNuoc.Web.API.DTOs;
using QLNuoc.Web.API.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace QLNuoc.Web.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DonHangController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DonHangController(AppDbContext context)
        {
            _context = context;
        }

        private const string STATUS_COMPLETED = "Hoàn Thành";
        private const string STATUS_NEW = "Mới";
        private const string PAYMENT_CASH = "Tiền mặt";
        private const string PAYMENT_TRANSFER = "Online";

        [HttpPost("TaoDonHang")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> TaoDonHang([FromBody] TaoDonHangDTO dto)
        {
            if (!ModelState.IsValid || dto.DanhSachChiTiet == null || dto.DanhSachChiTiet.Count == 0)
            {
                return BadRequest(new { Message = "Dữ liệu đơn hàng hoặc chi tiết không hợp lệ." });
            }

       
            var nhanVien = await _context.NhanViens
                .AsNoTracking()
                .FirstOrDefaultAsync(nv => nv.NhanVienId == dto.NhanVienOrder);

            if (nhanVien == null)
            {
                return BadRequest(new { Message = "ID Nhân viên Order không tồn tại." });
            }

          
            if (nhanVien.ChiNhanhId != dto.ChiNhanhID)
            {
        
                return StatusCode(StatusCodes.Status403Forbidden, new
                {
                    Message = $"Lỗi phân quyền: Nhân viên ID {dto.NhanVienOrder} chỉ được phép order cho chi nhánh ID {nhanVien.ChiNhanhId}, không phải chi nhánh ID {dto.ChiNhanhID}."
                });
            }

       
            string trangThaiOrder = string.IsNullOrEmpty(dto.PhuongThucTT) ? STATUS_NEW : STATUS_COMPLETED;

            var tenKhachHang = dto.TenKhachHang ?? "Khách vãng lai";
            var sdtKhachHang = dto.SdtKhachHang ?? string.Empty;

    
            var chiTietIds = dto.DanhSachChiTiet
                .Select(ct => new { ct.SanPhamId, ct.KichCoId })
                .Distinct()
                .ToList();

            var menuItems = await _context.MenuChiNhanhs
                .Where(m => m.ChiNhanhId == dto.ChiNhanhID)
                .ToListAsync();

            var giaMenu = menuItems
                .Where(m => chiTietIds.Any(id => id.SanPhamId == m.SanPhamId && id.KichCoId == m.KichCoId))
                .ToDictionary(m => (m.SanPhamId, m.KichCoId), m => m.GiaBanCoBan);

            if (giaMenu.Count != chiTietIds.Count)
            {
                return BadRequest(new { Message = "Có sản phẩm hoặc kích cỡ không hợp lệ/không có trong menu của chi nhánh này." });
            }

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                
                    decimal tongTienTruocGiam = 0;
                    int totalProductQuantity = 0;

                    foreach (var chiTiet in dto.DanhSachChiTiet)
                    {
                        var key = (chiTiet.SanPhamId, chiTiet.KichCoId);
                        if (!giaMenu.TryGetValue(key, out decimal giaChinhXac))
                        {
                            await transaction.RollbackAsync();
                            return BadRequest(new { Message = $"Sản phẩm {chiTiet.SanPhamId} ({chiTiet.KichCoId}) không có giá bán hợp lệ." });
                        }
                      
                        chiTiet.GiaBanTaiThoiDiem = giaChinhXac;

                        tongTienTruocGiam += chiTiet.SoLuong * giaChinhXac;
                        totalProductQuantity += chiTiet.SoLuong;
                    }

                
                    decimal diemSuDungVal = (decimal)(dto.DiemSuDung ?? 0);
                    decimal chiPhiKhacVal = dto.ChiPhiKhac ?? 0m;
                    decimal khuyenMaiPhanTram = dto.KhuyenMai ?? 0m;

                    decimal tienGiamTuKhuyenMai = tongTienTruocGiam * (khuyenMaiPhanTram / 100m);
                    decimal tyLeGiamDiem = diemSuDungVal / 100m;
                    decimal soTienGiamTuDiem = tongTienTruocGiam * tyLeGiamDiem;
                    decimal tongTienGiam = tienGiamTuKhuyenMai + soTienGiamTuDiem;
                    decimal tongTienThanhToan = tongTienTruocGiam - tongTienGiam + chiPhiKhacVal;

                    int diemTichLuyOrder = trangThaiOrder == STATUS_COMPLETED ? totalProductQuantity : 0;

              
                    var newDonHang = new DonHang
                    {
                        ChiNhanhId = dto.ChiNhanhID,
                        NhanVienOrder = dto.NhanVienOrder,
                        ThoiGianDat = DateTime.Now,

                        KhachHangId = dto.KhachHangID,

                        DiemSuDung = (int)diemSuDungVal,
                        DiemTichLuy = diemTichLuyOrder,

                        KhuyenMai = khuyenMaiPhanTram,

                        TongTienTruocGiam = tongTienTruocGiam,
                        ChiPhiKhac = chiPhiKhacVal,
                        TongTienThanhToan = tongTienThanhToan,

                        TrangThai = trangThaiOrder,
                        PhuongThucTt = dto.PhuongThucTT ?? string.Empty, 
                        LoaiDonHang = dto.LoaiDonHang,

                        TenKhachHang = tenKhachHang,
                        SdtKhachHang = sdtKhachHang,
                        GhiChuChung = dto.GhiChuChung
                    };

                    _context.DonHangs.Add(newDonHang);
                    await _context.SaveChangesAsync();

         
                    if (newDonHang.KhachHangId.HasValue && newDonHang.KhachHangId.Value > 0 && trangThaiOrder == STATUS_COMPLETED)
                    {
                        var khachHangId = newDonHang.KhachHangId.Value;
                        var khachHangModel = await _context.KhachHangs.FirstOrDefaultAsync(k => k.KhachHangId == khachHangId);

                        if (khachHangModel != null)
                        {
                            int currentDiem = khachHangModel.DiemTichLuy ?? 0;

               
                            currentDiem -= (newDonHang.DiemSuDung ?? 0);

             
                            currentDiem += (newDonHang.DiemTichLuy ?? 0);

                            khachHangModel.DiemTichLuy = Math.Max(0, currentDiem);

                     
                            _context.Entry(khachHangModel).Property(k => k.DiemTichLuy).IsModified = true;
                            await _context.SaveChangesAsync();
                        }
                    }

             
                    var chiTietList = dto.DanhSachChiTiet.Select((ct, index) =>
                    {
                        return new ChiTietDonHang
                        {
                            DonHangId = newDonHang.DonHangId,
                            Stt = index + 1,
                            SanPhamId = ct.SanPhamId,
                            KichCoId = ct.KichCoId,
                            SoLuong = ct.SoLuong,
           
                            GiaBanTaiThoiDiem = ct.GiaBanTaiThoiDiem,
                            GhiChu = ct.GhiChu ?? string.Empty,
                        };
                    }).ToList();

                    _context.ChiTietDonHangs.AddRange(chiTietList);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

      
                    return CreatedAtAction(nameof(LayChiTietDonHang), new { id = newDonHang.DonHangId },
                                            new { Message = "Tạo đơn hàng thành công.", DonHangId = newDonHang.DonHangId });
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();

                    var innerException = ex.InnerException?.Message;

                    Console.Error.WriteLine($"Lỗi khi tạo đơn hàng: {ex.Message}");
                    Console.Error.WriteLine($"Inner Exception SQL: {innerException}");

                    return StatusCode(500, new
                    {
                        Message = "Lỗi Server khi lưu dữ liệu. Hãy xem InnerSqlError để debug CSDL.",
                        ErrorDetail = ex.Message,
                        InnerSqlError = innerException
                    });
                }
            }
        }

    
        [HttpGet("{id}")]
        public async Task<ActionResult<DonHang>> LayChiTietDonHang(int id)
        {
            var donHang = await _context.DonHangs
                                            .Include(dh => dh.ChiTietDonHangs)
                                            .FirstOrDefaultAsync(dh => dh.DonHangId == id);

            if (donHang == null)
            {
                return NotFound();
            }

            return donHang;
        }
    }
}