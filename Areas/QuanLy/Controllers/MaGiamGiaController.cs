using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyBanPhuKienDienThoai.Models;
using System.Linq;

namespace QuanLyBanPhuKienDienThoai.Areas.QuanLy.Controllers
{
    [Area("QuanLy")]
    [Authorize]
    public class MaGiamGiaController : Controller
    {
        private readonly QuanLyBanPhuKienDienThoaiContext _context;

        public MaGiamGiaController(QuanLyBanPhuKienDienThoaiContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var danhSach = _context.MaGiamGia.OrderByDescending(m => m.NgayBatDau).ToList();
            return View(danhSach);
        }

        public IActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var ma = _context.MaGiamGia.FirstOrDefault(m => m.MaGiamGia == id);
            if (ma == null) return NotFound();

            return View(ma);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(MaGiamGium ma)
        {
            if (!ModelState.IsValid) return View(ma);

            if (_context.MaGiamGia.Any(m => m.MaGiamGia == ma.MaGiamGia))
            {
                ModelState.AddModelError("MaGiamGia", "Mã đã tồn tại.");
                return View(ma);
            }

            _context.MaGiamGia.Add(ma);
            _context.SaveChanges();
            TempData["ThongBao"] = "Tạo mã giảm giá thành công.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var ma = _context.MaGiamGia.Find(id);
            if (ma == null) return NotFound();

            return View(ma);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, MaGiamGium ma)
        {
            if (id != ma.MaGiamGia) return NotFound();
            if (!ModelState.IsValid) return View(ma);

            try
            {
                _context.Update(ma);
                _context.SaveChanges();
                TempData["ThongBao"] = "Cập nhật thành công.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.MaGiamGia.Any(e => e.MaGiamGia == id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(id)) return NotFound();

            var ma = _context.MaGiamGia.FirstOrDefault(m => m.MaGiamGia == id);
            if (ma == null) return NotFound();

            return View(ma);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            var ma = _context.MaGiamGia.Find(id);
            if (ma != null)
            {
                _context.MaGiamGia.Remove(ma);
                _context.SaveChanges();
                TempData["ThongBao"] = "Đã xóa mã.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
