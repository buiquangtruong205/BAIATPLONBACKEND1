using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanPhuKienDienThoai.Models;

namespace QuanLyBanPhuKienDienThoai.Areas.QuanLy.Controllers
{
    [Area("QuanLy")]
    [Authorize]
    public class ThuNhapController : Controller
    {
        private readonly QuanLyBanPhuKienDienThoaiContext _context;

        public ThuNhapController(QuanLyBanPhuKienDienThoaiContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var tongDonHang = _context.DonHangs.Count();

            var tongDoanhThu = _context.DonHangs
                .Where(d => d.TinhTrang == "Đã giao" || d.TinhTrang == "Đã hoàn thành")
                .Sum(d => (decimal?)d.TongTien) ?? 0;

            var tongKhachHang = _context.KhachHangs.Count();

            var now = DateTime.Now;
            var doanhThuThang = _context.DonHangs
                .Where(d => d.NgayDat.Month == now.Month && d.NgayDat.Year == now.Year
                            && (d.TinhTrang == "Đã giao" || d.TinhTrang == "Đã hoàn thành"))
                .Sum(d => (decimal?)d.TongTien) ?? 0;

            var sanPhamBanChay = _context.ChiTietDonHangs
                .GroupBy(c => c.MaSp)
                .Select(g => new
                {
                    MaSp = g.Key,
                    TongSoLuong = g.Sum(c => c.SoLuong)
                })
                .OrderByDescending(g => g.TongSoLuong)
                .Take(1)
                .Join(_context.SanPhams, g => g.MaSp, sp => sp.MaSp, (g, sp) => new
                {
                    sp.MaSp,
                    sp.TenSp,
                    g.TongSoLuong
                })
                .FirstOrDefault();

            ViewBag.TongDonHang = tongDonHang;
            ViewBag.TongDoanhThu = tongDoanhThu;
            ViewBag.DoanhThuThang = doanhThuThang;
            ViewBag.TongKhachHang = tongKhachHang;
            ViewBag.SanPhamBanChay = sanPhamBanChay;

            return View();
        }
    }
}
