using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using QuanLyBanPhuKienDienThoai.Models;

namespace QuanLyBanPhuKienDienThoai.Areas.QuanLy.Controllers
{
    [Area("QuanLy")]
    [Authorize]
    public class DonHangController : Controller
    {
        private readonly QuanLyBanPhuKienDienThoaiContext _context;

        public DonHangController(QuanLyBanPhuKienDienThoaiContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var danhSach = _context.DonHangs
                .Include(d => d.MaThongTinNhanNavigation) 
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.MaSpNavigation) 
                .ToList();

            return View(danhSach);
        }
        [HttpPost]
        public IActionResult CapNhatTinhTrang(string maDh, string tinhTrangMoi)
        {
            var donHang = _context.DonHangs.FirstOrDefault(d => d.MaDh == maDh);
            if (donHang != null)
            {
                donHang.TinhTrang = tinhTrangMoi;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

    }
}
