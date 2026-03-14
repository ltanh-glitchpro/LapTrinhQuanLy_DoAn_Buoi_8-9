using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace QLBanHang.Data
{
    public partial class KhachHang
    {
        public KhachHang()
        {
            HoaDonBans = new HashSet<HoaDonBan>();
        }
        [Key]
        public int MaKhachHang { get; set; }
        public string HoTen { get; set; }
        public string DienThoai { get; set; }
        public int? DiemTichLuy { get; set; }

        public string DiaChi { get; set; }

        public virtual ICollection<HoaDonBan> HoaDonBans { get; set; }
    }
}
