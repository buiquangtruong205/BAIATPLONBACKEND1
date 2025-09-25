using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyBanPhuKienDienThoai.Models
{
    public partial class DanhGia
    {
        [Key]
        [StringLength(15)]
        public string MaLh { get; set; } = null!;

        [Required]
        [StringLength(15)]
        public string MaKh { get; set; } = null!;

        [Required]
        [StringLength(15)]
        public string MaSp { get; set; } = null!;

        [Range(1, 5, ErrorMessage = "Số sao phải từ 1 đến 5")]
        public int SoSao { get; set; }

        [StringLength(500)]
        public string? NoiDung { get; set; }

        public DateTime? NgayGui { get; set; }

        [ForeignKey("MaKh")]
        public virtual KhachHang? MaKhNavigation { get; set; }

        [ForeignKey("MaSp")]
        public virtual SanPham? MaSpNavigation { get; set; }

    }
}
