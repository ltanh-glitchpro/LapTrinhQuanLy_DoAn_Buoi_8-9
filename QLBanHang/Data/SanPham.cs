using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLBanHang.Data
{
    public partial class SanPham
    {
        public SanPham()
        {
            ChiTietHoaDonBans = new HashSet<ChiTietHoaDonBan>();
        }
        [Key]
        public int MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public int? MaChatLieu { get; set; }
        public int SoLuongTon { get; set; }
        public decimal? GiaNhap { get; set; }
        public decimal? GiaBan { get; set; }
        public string DonViTinh { get; set; }
        public byte[] HinhAnh { get; set; }

        [Column("MaTa")]
        public string MoTa { get; set; }
        public bool? DangKinhDoanh { get; set; }

        public virtual ChatLieu MaChatLieuNavigation { get; set; }
        public virtual ICollection<ChiTietHoaDonBan> ChiTietHoaDonBans { get; set; }
    }
}
