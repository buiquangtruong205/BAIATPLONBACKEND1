using System;
using System.Collections.Generic;

namespace QuanLyBanPhuKienDienThoai.Models
{
    public partial class DonHang
    {
        public string MaDh { get; set; } = null!;

        public string MaKh { get; set; } = null!;

        public string MaThongTinNhan { get; set; } = null!;

        public DateTime NgayDat { get; set; }

        public decimal TongTien { get; set; }

        public string TinhTrang { get; set; } = null!;

        public string PhuongThucThanhToan { get; set; } = null!;

        public DateTime? NgayGiaoHangDuKien { get; set; }

        public string? GhiChu { get; set; }

        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

        public virtual KhachHang MaKhNavigation { get; set; } = null!;

        public virtual ThongTinNguoiNhan MaThongTinNhanNavigation { get; set; } = null!;
    }
}
