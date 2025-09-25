using System;
using System.Collections.Generic;

namespace QuanLyBanPhuKienDienThoai.Models
{
    public partial class ThongTinNguoiNhan
    {
        public string MaThongTinNhan { get; set; } = null!;

        public string? MaKh { get; set; }

        public string TenNguoiNhan { get; set; } = null!;

        public string DiaChiNhan { get; set; } = null!;

        public string SdtNguoiNhan { get; set; } = null!;

        public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();

        public virtual KhachHang? MaKhNavigation { get; set; }
    }
}
