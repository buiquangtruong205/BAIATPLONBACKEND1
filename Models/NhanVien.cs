using System;
using System.ComponentModel.DataAnnotations;

namespace QuanLyBanPhuKienDienThoai.Models
{
    public partial class NhanVien
    {
        [Key]
        public string MaNv { get; set; } = ""; 

        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        [Display(Name = "Tên đăng nhập")]
        public string TenDangNhap { get; set; } = "";
        [Display(Name = "Mật khẩu")]
        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        public string MatKhau { get; set; } = "";
        [Display(Name = "Xác nhận mật khẩu")]
        [Required(ErrorMessage = "Họ tên không được để trống")]
        public string HoTen { get; set; } = "";
        [Display(Name = "Ngày sinh")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string? Email { get; set; }
        [Display(Name = "Số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string? SoDienThoai { get; set; }
        [Display(Name = "Địa chỉ")]
        [Required(ErrorMessage = "Chức vụ không được để trống")]
        public string ChucVu { get; set; } = "";
        [Display(Name = "Ngày vào làm")]
        public DateTime? NgayVaoLam { get; set; }
        [Display(Name = "Trạng thái")]
        public bool? TrangThai { get; set; } = true;
    }
}
