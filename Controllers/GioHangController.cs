using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using QuanLyBanPhuKienDienThoai.Models;
using System.Collections.Generic;
using System.Linq;
using System;

namespace QuanLyBanPhuKienDienThoai.Controllers
{
    public class GioHangController : Controller
    {
        private readonly QuanLyBanPhuKienDienThoaiContext _context;

        public GioHangController(QuanLyBanPhuKienDienThoaiContext context)
        {
            _context = context;
        }

        private List<GioHangItem> LayGioHang()
        {
            var sessionData = HttpContext.Session.GetString("GioHang");
            if (!string.IsNullOrEmpty(sessionData))
                return JsonConvert.DeserializeObject<List<GioHangItem>>(sessionData) ?? new List<GioHangItem>();
            return new List<GioHangItem>();
        }

        private void LuuGioHang(List<GioHangItem> cart)
        {
            var jsonData = JsonConvert.SerializeObject(cart);
            HttpContext.Session.SetString("GioHang", jsonData);
        }

        private string TaoMaCTDH()
        {
            var maxMa = _context.ChiTietDonHangs.OrderByDescending(c => c.MaCtdh).Select(c => c.MaCtdh).FirstOrDefault();
            if (string.IsNullOrEmpty(maxMa)) return "CTHD001";
            int number = int.TryParse(maxMa.Substring(4), out var n) ? n : 0;
            return "CTHD" + (number + 1).ToString("D3");
        }

        private string TaoMaDonHang()
        {
            var maxMa = _context.DonHangs.OrderByDescending(d => d.MaDh).Select(d => d.MaDh).FirstOrDefault();
            if (string.IsNullOrEmpty(maxMa)) return "DH001";
            int number = int.TryParse(maxMa.Substring(2), out var n) ? n : 0;
            return "DH" + (number + 1).ToString("D3");
        }

        private string TaoMaThongTinNhan()
        {
            var maxMa = _context.ThongTinNguoiNhans.OrderByDescending(t => t.MaThongTinNhan).Select(t => t.MaThongTinNhan).FirstOrDefault();
            if (string.IsNullOrEmpty(maxMa)) return "TT001";
            int number = int.TryParse(maxMa.Substring(2), out var n) ? n : 0;
            return "TT" + (number + 1).ToString("D3");
        }

        [HttpPost]
        public IActionResult ThemVaoGio(string maSp, int soLuong = 1)
        {
            var maKh = HttpContext.Session.GetString("MaKh");
            if (string.IsNullOrEmpty(maKh))
            {
                TempData["Loi"] = "Bạn cần đăng nhập trước khi thêm sản phẩm vào giỏ hàng.";
                return RedirectToAction("Login", "Account");
            }

            var sp = _context.SanPhams.FirstOrDefault(s => s.MaSp == maSp && s.TrangThai == true);
            if (sp == null) return NotFound();

            var cart = LayGioHang();
            var existing = cart.FirstOrDefault(x => x.MaSp == maSp);

            if (existing != null)
                existing.SoLuong += soLuong;
            else
                cart.Add(new GioHangItem
                {
                    MaSp = sp.MaSp,
                    TenSp = sp.TenSp,
                    Gia = sp.Gia,
                    SoLuong = soLuong,
                    AnhDaiDien = sp.AnhDaiDien
                });

            LuuGioHang(cart);
            return RedirectToAction("XemGio");
        }


        public IActionResult XemGio()
        {
            var cart = LayGioHang();
            return View(cart);
        }

        [HttpPost]
        public IActionResult CapNhatGio(List<string> MaSp, List<int> SoLuong)
        {
            var cart = LayGioHang();
            for (int i = 0; i < MaSp.Count; i++)
            {
                var item = cart.FirstOrDefault(x => x.MaSp == MaSp[i]);
                if (item != null)
                    item.SoLuong = SoLuong[i] < 1 ? 1 : SoLuong[i];
            }
            LuuGioHang(cart);
            return RedirectToAction("XemGio");
        }

        public IActionResult XoaSanPham(string maSp)
        {
            var cart = LayGioHang();
            var item = cart.FirstOrDefault(x => x.MaSp == maSp);
            if (item != null)
            {
                cart.Remove(item);
                LuuGioHang(cart);
            }
            return RedirectToAction("XemGio");
        }

        [HttpGet]
        public IActionResult DatHang()
        {
            var gioHang = LayGioHang();
            if (!gioHang.Any()) return RedirectToAction("XemGio");

            var dsMaGiamGia = _context.MaGiamGia
                .Where(m => m.NgayBatDau <= DateTime.Now && m.NgayKetThuc >= DateTime.Now && (m.SoLuongConLai == null || m.SoLuongConLai > 0))
                .Select(m => new { m.MaGiamGia, Ten = m.TenMaGiamGia ?? m.MaGiamGia })
                .ToList();

            ViewBag.GioHang = gioHang;
            ViewBag.TongTien = gioHang.Sum(x => x.ThanhTien);
            ViewBag.DanhSachMaGiamGia = dsMaGiamGia;

            return View();
        }

        [HttpPost]
        public IActionResult DatHang(string tenNguoiNhan, string diaChiNhan, string sdtNguoiNhan, string? maGiamGia, string phuongThucThanhToan)
        {
            var cart = LayGioHang();
            if (cart == null || !cart.Any())
                return RedirectToAction("XemGio");

            decimal tongTienGoc = cart.Sum(x => x.ThanhTien);
            decimal soTienGiam = 0;
            decimal tongTienSauGiam = tongTienGoc;

            if (!string.IsNullOrEmpty(maGiamGia))
            {
                var giamGia = _context.MaGiamGia.FirstOrDefault(m => m.MaGiamGia == maGiamGia &&
                    m.NgayBatDau <= DateTime.Now && m.NgayKetThuc >= DateTime.Now &&
                    (m.SoLuongConLai == null || m.SoLuongConLai > 0) &&
                    (m.DieuKienToiThieu == null || tongTienGoc >= m.DieuKienToiThieu));

                if (giamGia != null)
                {
                    soTienGiam = giamGia.LoaiGiamGia.ToLower() == "phantram"
                        ? tongTienGoc * giamGia.GiaTriGiam / 100
                        : giamGia.GiaTriGiam;

                    if (soTienGiam > tongTienGoc)
                        soTienGiam = tongTienGoc;

                    tongTienSauGiam -= soTienGiam;

                    if (giamGia.SoLuongConLai != null)
                        giamGia.SoLuongConLai--;

                    _context.Update(giamGia);
                    _context.SaveChanges();
                }
            }

            string maThongTin = TaoMaThongTinNhan();
            var thongTin = new ThongTinNguoiNhan
            {
                MaThongTinNhan = maThongTin,
                TenNguoiNhan = tenNguoiNhan,
                DiaChiNhan = diaChiNhan,
                SdtNguoiNhan = sdtNguoiNhan,
                MaKh = HttpContext.Session.GetString("MaKh")
            };
            _context.ThongTinNguoiNhans.Add(thongTin);
            _context.SaveChanges();

            string maDonHang = TaoMaDonHang();
            var donHang = new DonHang
            {
                MaDh = maDonHang,
                MaKh = thongTin.MaKh ?? "KH000",
                MaThongTinNhan = maThongTin,
                NgayDat = DateTime.Now,
                TongTien = tongTienSauGiam,
                TinhTrang = phuongThucThanhToan == "COD" ? "Đang xử lý" : "Chờ thanh toán",
                PhuongThucThanhToan = phuongThucThanhToan
            };
            _context.DonHangs.Add(donHang);
            _context.SaveChanges();

            int stt = 1;
            string prefix = "CTHD";
            var maxMaCtdh = _context.ChiTietDonHangs
                .OrderByDescending(c => c.MaCtdh)
                .Select(c => c.MaCtdh)
                .FirstOrDefault();
            if (!string.IsNullOrEmpty(maxMaCtdh))
                int.TryParse(maxMaCtdh.Substring(4), out stt);

            var chiTietList = cart.Select(item => new ChiTietDonHang
            {
                MaCtdh = $"{prefix}{(++stt):D3}",
                MaDh = maDonHang,
                MaSp = item.MaSp,
                SoLuong = item.SoLuong,
                DonGia = item.Gia,
                TongTien = item.Gia * item.SoLuong
            }).ToList();

            _context.ChiTietDonHangs.AddRange(chiTietList);
            _context.SaveChanges();

            HttpContext.Session.Remove("GioHang");

            if (phuongThucThanhToan == "Momo")
                return RedirectToAction("ThanhToanMomo", new { id = maDonHang });

            TempData["ThongBao"] = $"Đặt hàng thành công. Đã giảm {soTienGiam:N0} VNĐ. Cảm ơn bạn!";
            return RedirectToAction("XacNhanDonHang", new { id = maDonHang });
        }


        public IActionResult ThanhToanMomo(string id)
        {
            var donHang = _context.DonHangs.FirstOrDefault(d => d.MaDh == id);
            if (donHang == null) return NotFound();
            return View(donHang);
        }

        [HttpPost]
        public IActionResult XacNhanMomo(string id)
        {
            var donHang = _context.DonHangs.FirstOrDefault(d => d.MaDh == id);
            if (donHang == null) return NotFound();

            donHang.TinhTrang = "Đã thanh toán";
            _context.Update(donHang);
            _context.SaveChanges();

            TempData["ThongBao"] = "Thanh toán Momo thành công!";
            return RedirectToAction("Index", "DonHang");
        }

        public IActionResult XacNhanDonHang(string id)
        {
            var donHang = _context.DonHangs.FirstOrDefault(d => d.MaDh == id);
            if (donHang == null) return NotFound();
            return View(donHang);
        }

    }
}
