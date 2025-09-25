using System;
using System.Collections.Generic;

namespace QuanLyBanPhuKienDienThoai.Models
{
    public partial class ThuongHieu
    {
        public string MaThuongHieu { get; set; } = null!;

        public string TenThuongHieu { get; set; } = null!;

        public string? QuocGia { get; set; }

        public virtual ICollection<SanPham> SanPhams { get; set; } = new List<SanPham>();
    }
}
