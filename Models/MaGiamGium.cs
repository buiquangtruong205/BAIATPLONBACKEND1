using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyBanPhuKienDienThoai.Models
{
    public partial class MaGiamGium
    {
        [Display(Name = "Mã Giảm Giá")]
        public string MaGiamGia { get; set; } = null!;
        [Display(Name = "Tên Mã Giảm Giá")]
        public string? TenMaGiamGia { get; set; }
        [Display(Name = "Loại Giảm Giá")]
        public string LoaiGiamGia { get; set; } = null!;
        [Display(Name = "Giá Trị Giảm")]
        public decimal GiaTriGiam { get; set; }
        [Display(Name = "Ngày Bắt Đầu")]
        public DateTime NgayBatDau { get; set; }
        [Display(Name = "Ngày Kết Thúc")]
        public DateTime NgayKetThuc { get; set; }
        [Display(Name = "Số Lượng Còn Lại")]
        public int? SoLuongConLai { get; set; }
        [Display(Name = "Điều Kiện Tối Thiểu")]
        public decimal? DieuKienToiThieu { get; set; }
    }
}
