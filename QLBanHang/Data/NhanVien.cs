using System;
using System.Collections.Generic;


namespace QLBanHang.Data
{
    public partial class NhanVien
    {
        public NhanVien()
        {
            HoaDonBans = new HashSet<HoaDonBan>();
            PhieuNhapKhos = new HashSet<PhieuNhapKho>();
            TaiKhoans = new HashSet<TaiKhoan>();
        }

        public int MaNhanVien { get; set; }
        public string HoTen { get; set; }
        public bool? GioiTinh { get; set; }
        public string DienThoai { get; set; }
        public int? MaChucVu { get; set; }

        public virtual ChucVu MaChucVuNavigation { get; set; }

        public virtual ICollection<HoaDonBan> HoaDonBans { get; set; }
        public virtual ICollection<PhieuNhapKho> PhieuNhapKhos { get; set; }
        public virtual ICollection<TaiKhoan> TaiKhoans { get; set; }
    }
}
