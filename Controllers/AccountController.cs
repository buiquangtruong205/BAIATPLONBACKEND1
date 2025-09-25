using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyBanPhuKienDienThoai.Models;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanPhuKienDienThoai.Controllers
{
    public class AccountController : Controller
    {
        private readonly QuanLyBanPhuKienDienThoaiContext _context;

        public AccountController(QuanLyBanPhuKienDienThoaiContext context)
        {
            _context = context;
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(KhachHang model)
        {
            var maxMaKh = _context.KhachHangs.OrderByDescending(k => k.MaKh).Select(k => k.MaKh).FirstOrDefault();
            string newMaKh = "KH001";
            if (!string.IsNullOrEmpty(maxMaKh) && maxMaKh.StartsWith("KH") && int.TryParse(maxMaKh.Substring(2), out int number))
                newMaKh = "KH" + (number + 1).ToString("D3");

            model.MaKh = newMaKh;
            ModelState.Remove("MaKh");

            if (_context.KhachHangs.Any(k => k.TenDangNhap == model.TenDangNhap))
            {
                ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã tồn tại.");
                return View(model);
            }

            model.MatKhau = HashPassword(model.MatKhau);
            model.NgayDangKy = DateTime.Now;
            model.TrangThai = true;

            if (!ModelState.IsValid)
                return View(model);

            _context.KhachHangs.Add(model);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string TenDangNhap, string MatKhau)
        {
            string hashedPassword = HashPassword(MatKhau);
            var khachHang = _context.KhachHangs.FirstOrDefault(kh => kh.TenDangNhap == TenDangNhap && kh.MatKhau == hashedPassword);

            if (khachHang != null)
            {
                HttpContext.Session.SetString("MaKh", khachHang.MaKh);
                HttpContext.Session.SetString("HoTen", khachHang.HoTen);
                HttpContext.Session.SetString("Role", "KhachHang");
                HttpContext.Session.SetString("TenDangNhap", khachHang.TenDangNhap);
                HttpContext.Session.SetString("Email", khachHang.Email ?? "");
                HttpContext.Session.SetString("SoDienThoai", khachHang.SoDienThoai ?? "");
                HttpContext.Session.SetString("DiaChi", khachHang.DiaChi ?? "");

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}