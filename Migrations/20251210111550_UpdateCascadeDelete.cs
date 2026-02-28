using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLNuoc.Web.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CaLamViec",
                columns: table => new
                {
                    CaLamViecID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenCa = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GioBatDau = table.Column<TimeOnly>(type: "time", nullable: false),
                    GioKetThuc = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__CaLamVie__D7E8733EF24FE66D", x => x.CaLamViecID);
                });

            migrationBuilder.CreateTable(
                name: "ChiNhanh",
                columns: table => new
                {
                    ChiNhanhID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenChiNhanh = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DiaChi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ChiNhanh__0AC14C8ECDC4F0B5", x => x.ChiNhanhID);
                });

            migrationBuilder.CreateTable(
                name: "KhachHang",
                columns: table => new
                {
                    KhachHangID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoDienThoai = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    DiemTichLuy = table.Column<int>(type: "int", nullable: true, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__KhachHan__880F211B3BC32C02", x => x.KhachHangID);
                });

            migrationBuilder.CreateTable(
                name: "KhuyenMai",
                columns: table => new
                {
                    KMID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKhuyenMai = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LoaiKM = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    GiaTriGiam = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    NgayKetThuc = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__KhuyenMa__BFEB29DCC8D2A1A3", x => x.KMID);
                });

            migrationBuilder.CreateTable(
                name: "KichCo",
                columns: table => new
                {
                    KichCoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenKichCo = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KichCo", x => x.KichCoID);
                });

            migrationBuilder.CreateTable(
                name: "LoaiSanPham",
                columns: table => new
                {
                    LoaiSPID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenLoaiSP = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiSanPham", x => x.LoaiSPID);
                });

            migrationBuilder.CreateTable(
                name: "NguyenLieu",
                columns: table => new
                {
                    NguyenLieuID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenNguyenLieu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DonViTinh = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__NguyenLi__2D08AB5997853981", x => x.NguyenLieuID);
                });

            migrationBuilder.CreateTable(
                name: "TuyChonThem",
                columns: table => new
                {
                    TuyChonThemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenTuyChon = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LoaiTuyChon = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    GiaThem = table.Column<decimal>(type: "decimal(10,2)", nullable: true, defaultValue: 0m)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TuyChonT__33C71C15F5444EAE", x => x.TuyChonThemID);
                });

            migrationBuilder.CreateTable(
                name: "NhanVien",
                columns: table => new
                {
                    NhanVienID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SoDienThoai = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    VaiTro = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ChiNhanhID = table.Column<int>(type: "int", nullable: true),
                    NgaySinh = table.Column<DateOnly>(type: "date", nullable: false, defaultValue: new DateOnly(1900, 1, 1))
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__NhanVien__E27FD7EAB8B71673", x => x.NhanVienID);
                    table.ForeignKey(
                        name: "FK__NhanVien__ChiNha__173876EA",
                        column: x => x.ChiNhanhID,
                        principalTable: "ChiNhanh",
                        principalColumn: "ChiNhanhID");
                });

            migrationBuilder.CreateTable(
                name: "SanPham",
                columns: table => new
                {
                    SanPhamID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenSanPham = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    LoaiSPID = table.Column<int>(type: "int", nullable: true),
                    Anh = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SanPham", x => x.SanPhamID);
                    table.ForeignKey(
                        name: "FK_SanPham_LoaiSanPham_LoaiSPID",
                        column: x => x.LoaiSPID,
                        principalTable: "LoaiSanPham",
                        principalColumn: "LoaiSPID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TonKho",
                columns: table => new
                {
                    TonKhoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChiNhanhID = table.Column<int>(type: "int", nullable: true),
                    NguyenLieuID = table.Column<int>(type: "int", nullable: true),
                    SoLuongTon = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    NgayHetHan = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TonKho__41E26080AAAC6588", x => x.TonKhoID);
                    table.ForeignKey(
                        name: "FK__TonKho__ChiNhanh__36B12243",
                        column: x => x.ChiNhanhID,
                        principalTable: "ChiNhanh",
                        principalColumn: "ChiNhanhID");
                    table.ForeignKey(
                        name: "FK__TonKho__NguyenLi__37A5467C",
                        column: x => x.NguyenLieuID,
                        principalTable: "NguyenLieu",
                        principalColumn: "NguyenLieuID");
                });

            migrationBuilder.CreateTable(
                name: "DonHang",
                columns: table => new
                {
                    DonHangID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChiNhanhID = table.Column<int>(type: "int", nullable: true),
                    KhachHangID = table.Column<int>(type: "int", nullable: true),
                    NhanVienOrder = table.Column<int>(type: "int", nullable: true),
                    ThoiGianDat = table.Column<DateTime>(type: "datetime", nullable: false),
                    DiemSuDung = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    DiemTichLuy = table.Column<int>(type: "int", nullable: true, defaultValue: 0),
                    TongTienTruocGiam = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    ChiPhiKhac = table.Column<decimal>(type: "decimal(10,2)", nullable: true, defaultValue: 0m),
                    TongTienThanhToan = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    TrangThai = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    PhuongThucTT = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DonHang__D159F4DE1954329E", x => x.DonHangID);
                    table.ForeignKey(
                        name: "FK__DonHang__ChiNhan__4222D4EF",
                        column: x => x.ChiNhanhID,
                        principalTable: "ChiNhanh",
                        principalColumn: "ChiNhanhID");
                    table.ForeignKey(
                        name: "FK__DonHang__KhachHa__4316F928",
                        column: x => x.KhachHangID,
                        principalTable: "KhachHang",
                        principalColumn: "KhachHangID");
                    table.ForeignKey(
                        name: "FK__DonHang__NhanVie__440B1D61",
                        column: x => x.NhanVienOrder,
                        principalTable: "NhanVien",
                        principalColumn: "NhanVienID");
                });

            migrationBuilder.CreateTable(
                name: "LichLamViec",
                columns: table => new
                {
                    LichLamID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanVienID = table.Column<int>(type: "int", nullable: true),
                    ChiNhanhID = table.Column<int>(type: "int", nullable: true),
                    CaLamViecID = table.Column<int>(type: "int", nullable: true),
                    NgayLam = table.Column<DateOnly>(type: "date", nullable: false),
                    VaiTroCa = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__LichLamV__33008C1131768147", x => x.LichLamID);
                    table.ForeignKey(
                        name: "FK__LichLamVi__CaLam__239E4DCF",
                        column: x => x.CaLamViecID,
                        principalTable: "CaLamViec",
                        principalColumn: "CaLamViecID");
                    table.ForeignKey(
                        name: "FK__LichLamVi__ChiNh__22AA2996",
                        column: x => x.ChiNhanhID,
                        principalTable: "ChiNhanh",
                        principalColumn: "ChiNhanhID");
                    table.ForeignKey(
                        name: "FK__LichLamVi__NhanV__21B6055D",
                        column: x => x.NhanVienID,
                        principalTable: "NhanVien",
                        principalColumn: "NhanVienID");
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoan",
                columns: table => new
                {
                    TaiKhoanID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDangNhap = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    MatKhauHash = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    NhanVienID = table.Column<int>(type: "int", nullable: true),
                    VaiTro = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TaiKhoan__9A124B650FBBA7B3", x => x.TaiKhoanID);
                    table.ForeignKey(
                        name: "FK__TaiKhoan__NhanVi__1BFD2C07",
                        column: x => x.NhanVienID,
                        principalTable: "NhanVien",
                        principalColumn: "NhanVienID");
                });

            migrationBuilder.CreateTable(
                name: "GiaTheoKichCo",
                columns: table => new
                {
                    SanPhamID = table.Column<int>(type: "int", nullable: false),
                    KichCoID = table.Column<int>(type: "int", nullable: false),
                    GiaBanCoBan = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaTheoKichCo", x => new { x.SanPhamID, x.KichCoID });
                    table.ForeignKey(
                        name: "FK_GiaTheoKichCo_KichCo_KichCoID",
                        column: x => x.KichCoID,
                        principalTable: "KichCo",
                        principalColumn: "KichCoID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GiaTheoKichCo_SanPham_SanPhamID",
                        column: x => x.SanPhamID,
                        principalTable: "SanPham",
                        principalColumn: "SanPhamID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ApDungKhuyenMai",
                columns: table => new
                {
                    DonHangID = table.Column<int>(type: "int", nullable: false),
                    KMID = table.Column<int>(type: "int", nullable: false),
                    SoTienGiam = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ApDungKh__0AA7464397CCA680", x => new { x.DonHangID, x.KMID });
                    table.ForeignKey(
                        name: "FK__ApDungKhu__DonHa__5070F446",
                        column: x => x.DonHangID,
                        principalTable: "DonHang",
                        principalColumn: "DonHangID");
                    table.ForeignKey(
                        name: "FK__ApDungKhuy__KMID__5165187F",
                        column: x => x.KMID,
                        principalTable: "KhuyenMai",
                        principalColumn: "KMID");
                });

            migrationBuilder.CreateTable(
                name: "ChiTietDonHang",
                columns: table => new
                {
                    DonHangID = table.Column<int>(type: "int", nullable: false),
                    STT = table.Column<int>(type: "int", nullable: false),
                    SanPhamID = table.Column<int>(type: "int", nullable: true),
                    KichCoID = table.Column<int>(type: "int", nullable: true),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    GiaBanTaiThoiDiem = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ChiTietD__CDF81FB7E045ADD7", x => new { x.DonHangID, x.STT });
                    table.ForeignKey(
                        name: "FK__ChiTietDo__DonHa__46E78A0C",
                        column: x => x.DonHangID,
                        principalTable: "DonHang",
                        principalColumn: "DonHangID");
                    table.ForeignKey(
                        name: "FK__ChiTietDo__KichC__48CFD27E",
                        column: x => x.KichCoID,
                        principalTable: "KichCo",
                        principalColumn: "KichCoID");
                    table.ForeignKey(
                        name: "FK__ChiTietDo__SanPh__47DBAE45",
                        column: x => x.SanPhamID,
                        principalTable: "SanPham",
                        principalColumn: "SanPhamID");
                });

            migrationBuilder.CreateTable(
                name: "TuyChonDat",
                columns: table => new
                {
                    DonHangID = table.Column<int>(type: "int", nullable: false),
                    STT = table.Column<int>(type: "int", nullable: false),
                    TuyChonThemID = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<int>(type: "int", nullable: false, defaultValue: 1)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TuyChonD__D9CBD8AB1B37133B", x => new { x.DonHangID, x.STT, x.TuyChonThemID });
                    table.ForeignKey(
                        name: "FK__TuyChonDa__TuyCh__4D94879B",
                        column: x => x.TuyChonThemID,
                        principalTable: "TuyChonThem",
                        principalColumn: "TuyChonThemID");
                    table.ForeignKey(
                        name: "FK__TuyChonDat__4CA06362",
                        columns: x => new { x.DonHangID, x.STT },
                        principalTable: "ChiTietDonHang",
                        principalColumns: new[] { "DonHangID", "STT" });
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApDungKhuyenMai_KMID",
                table: "ApDungKhuyenMai",
                column: "KMID");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDonHang_KichCoID",
                table: "ChiTietDonHang",
                column: "KichCoID");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDonHang_SanPhamID",
                table: "ChiTietDonHang",
                column: "SanPhamID");

            migrationBuilder.CreateIndex(
                name: "IX_DonHang_ChiNhanhID",
                table: "DonHang",
                column: "ChiNhanhID");

            migrationBuilder.CreateIndex(
                name: "IX_DonHang_KhachHangID",
                table: "DonHang",
                column: "KhachHangID");

            migrationBuilder.CreateIndex(
                name: "IX_DonHang_NhanVienOrder",
                table: "DonHang",
                column: "NhanVienOrder");

            migrationBuilder.CreateIndex(
                name: "IX_GiaTheoKichCo_KichCoID",
                table: "GiaTheoKichCo",
                column: "KichCoID");

            migrationBuilder.CreateIndex(
                name: "UQ__KhachHan__0389B7BDFE21A3BD",
                table: "KhachHang",
                column: "SoDienThoai",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LichLamViec_CaLamViecID",
                table: "LichLamViec",
                column: "CaLamViecID");

            migrationBuilder.CreateIndex(
                name: "IX_LichLamViec_ChiNhanhID",
                table: "LichLamViec",
                column: "ChiNhanhID");

            migrationBuilder.CreateIndex(
                name: "IX_LichLamViec_NhanVienID",
                table: "LichLamViec",
                column: "NhanVienID");

            migrationBuilder.CreateIndex(
                name: "IX_NhanVien_ChiNhanhID",
                table: "NhanVien",
                column: "ChiNhanhID");

            migrationBuilder.CreateIndex(
                name: "IX_SanPham_LoaiSPID",
                table: "SanPham",
                column: "LoaiSPID");

            migrationBuilder.CreateIndex(
                name: "UQ__TaiKhoan__55F68FC063EEDC98",
                table: "TaiKhoan",
                column: "TenDangNhap",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__TaiKhoan__E27FD7EBADB4FA50",
                table: "TaiKhoan",
                column: "NhanVienID",
                unique: true,
                filter: "[NhanVienID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TonKho_ChiNhanhID",
                table: "TonKho",
                column: "ChiNhanhID");

            migrationBuilder.CreateIndex(
                name: "IX_TonKho_NguyenLieuID",
                table: "TonKho",
                column: "NguyenLieuID");

            migrationBuilder.CreateIndex(
                name: "IX_TuyChonDat_TuyChonThemID",
                table: "TuyChonDat",
                column: "TuyChonThemID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApDungKhuyenMai");

            migrationBuilder.DropTable(
                name: "GiaTheoKichCo");

            migrationBuilder.DropTable(
                name: "LichLamViec");

            migrationBuilder.DropTable(
                name: "TaiKhoan");

            migrationBuilder.DropTable(
                name: "TonKho");

            migrationBuilder.DropTable(
                name: "TuyChonDat");

            migrationBuilder.DropTable(
                name: "KhuyenMai");

            migrationBuilder.DropTable(
                name: "CaLamViec");

            migrationBuilder.DropTable(
                name: "NguyenLieu");

            migrationBuilder.DropTable(
                name: "TuyChonThem");

            migrationBuilder.DropTable(
                name: "ChiTietDonHang");

            migrationBuilder.DropTable(
                name: "DonHang");

            migrationBuilder.DropTable(
                name: "KichCo");

            migrationBuilder.DropTable(
                name: "SanPham");

            migrationBuilder.DropTable(
                name: "KhachHang");

            migrationBuilder.DropTable(
                name: "NhanVien");

            migrationBuilder.DropTable(
                name: "LoaiSanPham");

            migrationBuilder.DropTable(
                name: "ChiNhanh");
        }
    }
}
