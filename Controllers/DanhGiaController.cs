using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using QuanLyBanPhuKienDienThoai.Models;
using System;
using System.Linq;
using System.Collections.Generic;

namespace QuanLyBanPhuKienDienThoai.Controllers
{
    public class DanhGiaController : Controller
    {
        private readonly QuanLyBanPhuKienDienThoaiContext _context;

        public DanhGiaController(QuanLyBanPhuKienDienThoaiContext context)
        {
            _context = context;
        }
        public IActionResult DanhGiaTiepTheo()
        {
            var maKh = HttpContext.Session.GetString("MaKh");
            if (string.IsNullOrEmpty(maKh))
                return RedirectToAction("Login", "Account");

            var json = HttpContext.Session.GetString("DanhGia_DanhSach");
            if (string.IsNullOrEmpty(json))
            {
                TempData["SuccessMessage"] = "Bạn đã đánh giá xong toàn bộ sản phẩm.";
                return RedirectToAction("Index", "DonHang");
            }

            var danhSach = JsonConvert.DeserializeObject<List<string>>(json);
            if (!danhSach.Any())
            {
                HttpContext.Session.Remove("DanhGia_DanhSach");
                TempData["SuccessMessage"] = "Bạn đã đánh giá xong toàn bộ sản phẩm.";
                return RedirectToAction("Index", "DonHang");
            }

            var maSpTiepTheo = danhSach.First();

            bool daDanhGia = _context.DanhGia.Any(dg => dg.MaKh == maKh && dg.MaSp == maSpTiepTheo);
            if (daDanhGia)
            {
                danhSach.Remove(maSpTiepTheo);
                HttpContext.Session.SetString("DanhGia_DanhSach", JsonConvert.SerializeObject(danhSach));
                return RedirectToAction("DanhGiaTiepTheo");
            }

            return RedirectToAction("Create", new { maSp = maSpTiepTheo });
        }

        [HttpGet]
        public IActionResult Create(string maSp)
        {
            var maKh = HttpContext.Session.GetString("MaKh");
            if (string.IsNullOrEmpty(maKh))
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrEmpty(maSp) || !_context.SanPhams.Any(sp => sp.MaSp == maSp))
                return BadRequest("Sản phẩm không tồn tại.");

            if (_context.DanhGia.Any(dg => dg.MaKh == maKh && dg.MaSp == maSp))
            {
                return RedirectToAction("DanhGiaTiepTheo");
            }

            var maxMa = _context.DanhGia.OrderByDescending(d => d.MaLh).Select(d => d.MaLh).FirstOrDefault();
            var newMaLh = "LH001";
            if (!string.IsNullOrEmpty(maxMa) && maxMa.StartsWith("LH") && int.TryParse(maxMa.Substring(2), out int number))
                newMaLh = "LH" + (number + 1).ToString("D3");

            var danhGia = new DanhGia
            {
                MaLh = newMaLh,
                MaKh = maKh,
                MaSp = maSp
            };

            return View(danhGia);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DanhGia model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Loi = "Vui lòng nhập đầy đủ và hợp lệ!";
                return View(model);
            }

            var maKh = HttpContext.Session.GetString("MaKh");
            if (string.IsNullOrEmpty(maKh))
                return RedirectToAction("Login", "Account");

            model.MaKh = maKh;
            model.NgayGui = DateTime.Now;

            if (_context.DanhGia.Any(d => d.MaKh == model.MaKh && d.MaSp == model.MaSp))
            {
                return RedirectToAction("DanhGiaTiepTheo");
            }

            try
            {
                _context.DanhGia.Add(model);
                _context.SaveChanges();
                return RedirectToAction("DanhGiaTiepTheo");
            }
            catch (Exception ex)
            {
                ViewBag.Loi = "Lỗi khi lưu dữ liệu: " + ex.Message;
                return View(model);
            }
        }
    }
}
