using Microsoft.AspNetCore.Mvc;
using QuanLyBanPhuKienDienThoai.Models;
using System;
using System.Linq;

namespace QuanLyBanPhuKienDienThoai.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MaGiamGiaController : ControllerBase
    {
        private readonly QuanLyBanPhuKienDienThoaiContext _context;

        public MaGiamGiaController(QuanLyBanPhuKienDienThoaiContext context)
        {
            _context = context;
        }

        [HttpGet("ChiTiet/{ma}")]
        public IActionResult ChiTiet(string ma)
        {
            if (string.IsNullOrEmpty(ma))
                return BadRequest("Thiếu mã.");

            var mgg = _context.MaGiamGia
                .Where(m => m.MaGiamGia == ma &&
                            m.NgayBatDau <= DateTime.Now &&
                            m.NgayKetThuc >= DateTime.Now &&
                            (m.SoLuongConLai == null || m.SoLuongConLai > 0))
                .Select(m => new
                {
                    loaiGiamGia = m.LoaiGiamGia,
                    giaTriGiam = m.GiaTriGiam,
                    dieuKienToiThieu = m.DieuKienToiThieu
                })
                .FirstOrDefault();

            if (mgg == null)
                return NotFound("Không tìm thấy mã hoặc mã đã hết hạn.");

            return Ok(mgg);
        }
    }
}
