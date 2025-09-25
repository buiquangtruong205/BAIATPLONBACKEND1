using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanPhuKienDienThoai.Models;
using System.Diagnostics;

namespace QuanLyBanPhuKienDienThoai.Controllers
{
    public class HomeController : Controller
    {
        private readonly QuanLyBanPhuKienDienThoaiContext _context;

        public HomeController(QuanLyBanPhuKienDienThoaiContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var sanPhams = _context.SanPhams.ToList();
            return View(sanPhams);
        }

        public IActionResult GioiThieu()
        {
            return View();
        }
        public IActionResult DanhGia()
        {
            var danhGias = _context.DanhGia.Include(d => d.MaKhNavigation).Include(d => d.MaSpNavigation).ToList();
            return View(danhGias);
        }
        [HttpGet]
        public IActionResult Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                ViewBag.ThongBao = "Vui lòng nhập từ khóa tìm kiếm.";
                return View("Search", new List<SanPham>());
            }

            var ketQua = _context.SanPhams
                .Where(sp => sp.TenSp.Contains(q))
                .ToList();

            ViewBag.TuKhoa = q;
            ViewBag.SoLuong = ketQua.Count;

            return View("Search", ketQua);
        }
        public IActionResult SanPhamTheoLoai(string maLoai)
        {
            if (string.IsNullOrEmpty(maLoai))
            {
                return RedirectToAction("Index", "Home");
            }

            var sanPhams = _context.SanPhams
                .Where(sp => sp.MaLoai == maLoai)
                .ToList();

            var tenLoai = _context.LoaiSanPhams
                .Where(l => l.MaLoai == maLoai)
                .Select(l => l.TenLoai)
                .FirstOrDefault() ?? "Sản phẩm";

            ViewBag.TenLoai = tenLoai;

            return View(sanPhams);
        }
        public IActionResult ChiTiet(string maSp)
        {
            if (string.IsNullOrEmpty(maSp))
            {
                TempData["InfoMessage"] = "Không tìm thấy mã sản phẩm.";
                return RedirectToAction("Index");
            }

            var sanPham = _context.SanPhams
                .Include(sp => sp.MaLoaiNavigation)
                .Include(sp => sp.MaThuongHieuNavigation)
                .FirstOrDefault(sp => sp.MaSp == maSp);

            if (sanPham == null)
            {
                return NotFound();
            }

            return View(sanPham);
        }

    }
}
