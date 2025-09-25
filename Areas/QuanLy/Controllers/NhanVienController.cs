using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanPhuKienDienThoai.Models;
using System;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace QuanLyBanPhuKienDienThoai.Areas.QuanLy.Controllers
{
    [Area("QuanLy")]
    public class NhanVienController : Controller
    {
        private readonly QuanLyBanPhuKienDienThoaiContext _context;

        public NhanVienController(QuanLyBanPhuKienDienThoaiContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            return View(new NhanVien { TrangThai = true });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(NhanVien nv)
        {
            if (!ModelState.IsValid)
            {
                return View(nv);
            }
            if (_context.NhanViens.Any(n => n.TenDangNhap == nv.TenDangNhap))
            {
                ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã tồn tại");
                return View(nv);
            }
            if (!string.IsNullOrEmpty(nv.Email) && _context.NhanViens.Any(n => n.Email == nv.Email))
            {
                ModelState.AddModelError("Email", "Email đã được sử dụng");
                return View(nv);
            }
            var max = _context.NhanViens
                .OrderByDescending(x => x.MaNv)
                .Select(x => x.MaNv)
                .FirstOrDefault();

            string newMa = "NV001";
            if (!string.IsNullOrEmpty(max))
            {
                int number = int.Parse(max.Substring(2)) + 1;
                newMa = "NV" + number.ToString("D3");
            }

            nv.MaNv = newMa;
            nv.MatKhau = HashPassword(nv.MatKhau);

            nv.TrangThai ??= true;
            nv.NgayVaoLam ??= DateTime.Now;

            _context.NhanViens.Add(nv);
            _context.SaveChanges();

            TempData["ThongBao"] = "Đăng ký thành công!";
            return RedirectToAction("Login");
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string tenDangNhap, string matKhau)
        {
            var hash = HashPassword(matKhau);
            var nv = _context.NhanViens.FirstOrDefault(n => n.TenDangNhap == tenDangNhap && n.MatKhau == hash);

            if (nv != null && nv.TrangThai != false)
            {
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, nv.TenDangNhap),
            new Claim(ClaimTypes.GivenName, nv.HoTen),
            new Claim("MaNv", nv.MaNv)
        };

                var identity = new ClaimsIdentity(claims, "CookieAuth");
                var principal = new ClaimsPrincipal(identity);

                HttpContext.SignInAsync("CookieAuth", principal).GetAwaiter().GetResult();
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu.";
            return View();
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }
}
