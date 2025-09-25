using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using QuanLyBanPhuKienDienThoai.Models;
using System;
using System.Linq;

namespace QuanLyBanPhuKienDienThoai.Controllers
{
    public class DonHangController : Controller
    {
        private readonly QuanLyBanPhuKienDienThoaiContext _context;

        public DonHangController(QuanLyBanPhuKienDienThoaiContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var maKh = HttpContext.Session.GetString("MaKh");
            if (string.IsNullOrEmpty(maKh))
                return RedirectToAction("Login", "Account");

            var donHangs = _context.DonHangs
                .Where(d => d.MaKh == maKh)
                .OrderByDescending(d => d.NgayDat)
                .ToList();

            return View(donHangs);
        }

        [HttpPost]
        public IActionResult XacNhanDaNhanHang(string maDh)
        {
            if (string.IsNullOrEmpty(maDh))
            {
                TempData["ErrorMessage"] = "Mã đơn hàng không hợp lệ.";
                return RedirectToAction("Index");
            }

            var donHang = _context.DonHangs.FirstOrDefault(d => d.MaDh == maDh);
            if (donHang == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction("Index");
            }

            var danhSachMaSp = _context.ChiTietDonHangs
                .Where(c => c.MaDh == maDh)
                .Select(c => c.MaSp)
                .Distinct()
                .ToList();

            if (!danhSachMaSp.Any())
            {
                TempData["ErrorMessage"] = "Đơn hàng không có sản phẩm để đánh giá.";
                return RedirectToAction("Index");
            }
            var maKh = HttpContext.Session.GetString("MaKh");

            var spChuaDanhGia = danhSachMaSp
                .Where(maSp => !_context.DanhGia.Any(dg => dg.MaSp == maSp && dg.MaKh == maKh))
                .ToList();

            if (spChuaDanhGia.Any())
            {
                HttpContext.Session.SetString("DanhGia_DanhSach", JsonConvert.SerializeObject(spChuaDanhGia));
                return RedirectToAction("DanhGiaTiepTheo", "DanhGia");
            }
            donHang.TinhTrang = "Đã hoàn thành";
            _context.Update(donHang);
            _context.SaveChanges();

            TempData["SuccessMessage"] = "Bạn đã xác nhận đơn hàng và đánh giá đầy đủ.";
            return RedirectToAction("Index");
        }


    }
}
