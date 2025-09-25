using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;

namespace QuanLyBanPhuKienDienThoai.Models
{
    public partial class SanPham
    {
        public string MaSp { get; set; } = null!;
        public string TenSp { get; set; } = null!;
        public string? MoTa { get; set; }
        public decimal Gia { get; set; }
        public int SoLuongTon { get; set; }
        public string MaLoai { get; set; } = null!;
        public string? MaThuongHieu { get; set; }
        public string? AnhDaiDien { get; set; }
        public DateTime? NgayTao { get; set; }
        public bool? TrangThai { get; set; }
        public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

        public virtual ICollection<DanhGia> DanhGia { get; set; } = new List<DanhGia>();
        public virtual LoaiSanPham? MaLoaiNavigation { get; set; }
        public virtual ThuongHieu? MaThuongHieuNavigation { get; set; }
    }
}
