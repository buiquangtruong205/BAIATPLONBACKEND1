using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanPhuKienDienThoai.Models;

namespace QuanLyBanPhuKienDienThoai.Areas.QuanLy.Controllers
{
    [Area("QuanLy")]
    [Authorize]
    public class KhachHangController : Controller
    {
        private readonly QuanLyBanPhuKienDienThoaiContext _context;

        public KhachHangController(QuanLyBanPhuKienDienThoaiContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var khachHangs = _context.KhachHangs.ToList();
            return View(khachHangs);
        }
    }
}
