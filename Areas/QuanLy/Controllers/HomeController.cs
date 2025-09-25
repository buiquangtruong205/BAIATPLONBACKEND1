using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanPhuKienDienThoai.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace QuanLyBanPhuKienDienThoai.Areas.QuanLy.Controllers
{
    [Area("QuanLy")]
    [Authorize]
    public class HomeController : Controller
    {
        private readonly QuanLyBanPhuKienDienThoaiContext _context;

        public HomeController(QuanLyBanPhuKienDienThoaiContext context)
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

        public IActionResult HienThiSP()
        {
            var sanPhams = _context.SanPhams
                .Include(sp => sp.MaLoaiNavigation)
                .Include(sp => sp.MaThuongHieuNavigation)
                .ToList();
            return View(sanPhams);
        }
        public IActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var sanPham = _context.SanPhams.FirstOrDefault(sp => sp.MaSp == id);
            if (sanPham == null)
                return NotFound();

            ViewBag.LoaiSanPham = _context.LoaiSanPhams.ToList();
            ViewBag.ThuongHieu = _context.ThuongHieus.ToList();

            return View(sanPham);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, SanPham sanPham, IFormFile AnhMoi)
        {
            if (id != sanPham.MaSp)
                return NotFound();

            if (!ModelState.IsValid)
            {
                // Ghi log lỗi từng trường bị sai
                foreach (var entry in ModelState)
                {
                    var key = entry.Key;
                    var errors = entry.Value.Errors;
                    foreach (var error in errors)
                    {
                        Console.WriteLine($"Lỗi tại '{key}': {error.ErrorMessage}");
                    }
                }

                // Gửi lỗi qua ViewBag để hiển thị trong View (nếu muốn)
                ViewBag.Errors = ModelState
                    .Where(e => e.Value.Errors.Count > 0)
                    .Select(e => new
                    {
                        Field = e.Key,
                        Errors = e.Value.Errors.Select(err => err.ErrorMessage)
                    }).ToList();

                ViewBag.LoaiSanPham = _context.LoaiSanPhams.ToList();
                ViewBag.ThuongHieu = _context.ThuongHieus.ToList();
                return View(sanPham);
            }

            var spCu = _context.SanPhams.FirstOrDefault(sp => sp.MaSp == id);
            if (spCu == null)
                return NotFound();

            // Cập nhật thông tin sản phẩm
            spCu.TenSp = sanPham.TenSp;
            spCu.MoTa = sanPham.MoTa;
            spCu.Gia = sanPham.Gia;
            spCu.SoLuongTon = sanPham.SoLuongTon;
            spCu.MaLoai = sanPham.MaLoai;
            spCu.MaThuongHieu = sanPham.MaThuongHieu;
            spCu.TrangThai = sanPham.TrangThai;

            // Xử lý ảnh mới
            if (AnhMoi != null && AnhMoi.Length > 0)
            {
                var ext = Path.GetExtension(AnhMoi.FileName);
                var fileName = Guid.NewGuid().ToString() + ext;
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);

                var filePath = Path.Combine(uploads, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    AnhMoi.CopyTo(stream);
                }

                spCu.AnhDaiDien = "/uploads/" + fileName;
            }
            else
            {
                // Giữ lại ảnh cũ nếu không chọn ảnh mới
                spCu.AnhDaiDien = sanPham.AnhDaiDien;
            }

            try
            {
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi khi lưu dữ liệu: " + ex.Message);
                ViewBag.LoaiSanPham = _context.LoaiSanPhams.ToList();
                ViewBag.ThuongHieu = _context.ThuongHieus.ToList();
                return View(sanPham);
            }

            // Thành công thì quay về Index
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["ThongBao"] = "Mã sản phẩm không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            var sp = _context.SanPhams.Find(id);
            if (sp == null)
            {
                TempData["ThongBao"] = $"Không tìm thấy sản phẩm với mã {id}.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                _context.SanPhams.Remove(sp);
                _context.SaveChanges();
                TempData["ThongBao"] = $"Đã xóa sản phẩm mã {id} thành công.";
            }
            catch (Exception ex)
            {
                TempData["ThongBao"] = $"Lỗi khi xóa sản phẩm: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public IActionResult AddProduct()
        {
            ViewBag.LoaiSanPham = _context.LoaiSanPhams.ToList();
            ViewBag.ThuongHieu = _context.ThuongHieus.ToList();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddProduct(SanPham sanPham, IFormFile? AnhMoi)
        {
            // Gỡ bỏ ràng buộc validation với MaSp vì sẽ tự gán
            ModelState.Remove("MaSp");

            if (!ModelState.IsValid)
            {
                ViewBag.LoaiSanPham = _context.LoaiSanPhams.ToList();
                ViewBag.ThuongHieu = _context.ThuongHieus.ToList();
                return View(sanPham);
            }

            // Tự sinh mã sản phẩm: SP001, SP002...
            var maxMaSp = _context.SanPhams
                .Where(sp => sp.MaSp.StartsWith("SP"))
                .OrderByDescending(sp => sp.MaSp)
                .Select(sp => sp.MaSp)
                .FirstOrDefault();

            int nextNumber = 1;
            if (!string.IsNullOrEmpty(maxMaSp))
            {
                if (int.TryParse(maxMaSp.Substring(2), out int currentNumber))
                {
                    nextNumber = currentNumber + 1;
                }
            }

            string newMaSp;
            do
            {
                newMaSp = $"SP{nextNumber.ToString("D3")}";
                nextNumber++;
            } while (_context.SanPhams.Any(sp => sp.MaSp == newMaSp));

            sanPham.MaSp = newMaSp;
            sanPham.NgayTao = DateTime.Now;

            // Xử lý ảnh đại diện nếu có
            if (AnhMoi != null && AnhMoi.Length > 0)
            {
                var ext = Path.GetExtension(AnhMoi.FileName);
                var fileName = Guid.NewGuid().ToString() + ext;
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    AnhMoi.CopyTo(stream);
                }

                sanPham.AnhDaiDien = "/uploads/" + fileName;
            }

            // Thêm sản phẩm vào DB
            _context.SanPhams.Add(sanPham);
            _context.SaveChanges();

            // Gửi thông báo và chuyển về Index
            TempData["ThongBao"] = $"Đã thêm sản phẩm mới với mã <strong>{sanPham.MaSp}</strong> thành công.";
            return RedirectToAction(nameof(Index));
        }

    }
}
