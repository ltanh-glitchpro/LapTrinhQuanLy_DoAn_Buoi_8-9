using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLBanHang.Data
{
    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int MaNhanVien { get; set; } // Vừa là khóa chính, vừa là khóa ngoại

        [Required]
        [StringLength(50)]
        public string TenDangNhap { get; set; } // THÊM CỘT NÀY VÀO ĐÂY

        [Required]
        [StringLength(100)]
        public string MatKhau { get; set; }

        public int PhanQuyen { get; set; }

        public bool TrangThai { get; set; }

        [ForeignKey("MaNhanVien")]
        public virtual NhanVien MaNhanVienNavigation { get; set; }
    }
}