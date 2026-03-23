using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLBanHang.Data
{
    public partial class ChiTietPhieuNhap
    {
        public int MaPhieuNhap { get; set; }
        public int MaSanPham { get; set; }
        public int SoLuongNhap { get; set; }
        public decimal DonGiaNhap { get; set; }

        // Khóa ngoại liên kết
        [ForeignKey("MaPhieuNhap")]
        public virtual PhieuNhapKho MaPhieuNhapNavigation { get; set; }

        [ForeignKey("MaSanPham")]
        public virtual SanPham MaSanPhamNavigation { get; set; }
    }
}