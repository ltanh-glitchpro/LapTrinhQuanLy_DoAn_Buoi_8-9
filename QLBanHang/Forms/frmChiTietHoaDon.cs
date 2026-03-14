using QLBanHang.Data;
using Sunny.UI;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace QLBanHang.Forms
{
    public partial class frmChiTietHoaDon : UIForm
    {
        private QLBHDbContext db = new QLBHDbContext();
        private int _maHD; // Biến lưu trữ mã hóa đơn được truyền vào

        // 1. Constructor mặc định (Bắt buộc phải có để WinForms Designer không bị lỗi)
        public frmChiTietHoaDon()
        {
            InitializeComponent();
        }
        // Constructor nhận mã hóa đơn
        public frmChiTietHoaDon(int maHD, bool choPhepXoa = true)
        {
            InitializeComponent();
            _maHD = maHD;
            // ĐIỂM ĂN TIỀN Ở ĐÂY: Ẩn/Hiện nút Xóa theo tham số truyền vào
            if (btnXoaHoaDon != null)
            {
                btnXoaHoaDon.Visible = choPhepXoa;
            }

            ApplyGridBehavior();
            this.Load += FrmChiTietHoaDon_Load;
        }

        private void FrmChiTietHoaDon_Load(object sender, EventArgs e)
        {
            LoadThongTinHoaDon();
        }

        private void LoadThongTinHoaDon()
        {
            try
            {
                // 1. Lấy thông tin Master (Hóa đơn chung)
                var hd = db.HoaDonBans
                           .Include(x => x.MaKhachHangNavigation)
                           .Include(x => x.MaNhanVienNavigation)
                           .Include(x => x.MaHtttNavigation)
                           .Include(x => x.MaKhuyenMaiNavigation)
                           .FirstOrDefault(x => x.MaHoaDon == _maHD);

                if (hd != null)
                {
                    // Đổ dữ liệu lên các Label
                    lblMaHD.Text = "Mã hóa đơn: HD" + hd.MaHoaDon.ToString("D5");
                    lblKhachHang.Text = "Khách hàng: " + (hd.MaKhachHangNavigation?.HoTen ?? "Khách vãng lai");
                    lblNhanVien.Text = "Nhân viên: " + (hd.MaNhanVienNavigation?.HoTen ?? "");
                    lblNgayBan.Text = "Ngày bán: " + hd.NgayBan?.ToString("dd/MM/yyyy HH:mm");
                    lblHTTT.Text = "Thanh toán: " + (hd.MaHtttNavigation?.TenHttt ?? "");

                    string km = hd.MaKhuyenMaiNavigation?.TenChuongTrinh;
                    lblKhuyenMai.Text = "Khuyến mãi: " + (string.IsNullOrEmpty(km) ? "Không áp dụng" : km);
                }

                // 2. Lấy danh sách Chi Tiết Hóa Đơn (Các món hàng đã mua)
                var chiTiets = db.ChiTietHoaDonBans
                                 .Include(x => x.MaSanPhamNavigation)
                                 .Where(x => x.MaHoaDon == _maHD)
                                 .ToList();

                // Đổ vào DataGridView
                dgvChiTiet.Rows.Clear();
                foreach (var item in chiTiets)
                {
                    dgvChiTiet.Rows.Add(
                        item.MaSanPham,
                        item.MaSanPhamNavigation?.TenSanPham ?? "Sản phẩm không rõ",
                        item.DonGiaBan.ToString("N0"),
                        item.SoLuong,
                        (item.ThanhTien ?? 0).ToString("N0")
                    );
                }

                // 1. Tính tổng tiền hàng gốc (chưa giảm)
                decimal tongTienHang = chiTiets.Sum(x => x.SoLuong * x.DonGiaBan);

                // 2. Lấy % giảm giá từ CSDL (Nếu có)
                decimal phanTram = hd.MaKhuyenMaiNavigation?.PhanTramGiam ?? 0;
                decimal tienGiam = tongTienHang * (phanTram / 100m);

                // 3. THÀNH TIỀN (LUÔN TỰ TÍNH LẠI để tránh sai sót từ dữ liệu mẫu SQL cũ)
                decimal thanhTien = tongTienHang - tienGiam;

                // 4. HIỂN THỊ LÊN GIAO DIỆN 
                // Hiển thị lên Label
                lblVND1.Text = "- " + tienGiam.ToString("N0") + " đ";
                lblVND2.Text = thanhTien.ToString("N0") + " đ";
                lblVND3.Text = thanhTien.ToString("N0") + " đ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết: " + ex.Message);
            }
        }

        private void ApplyGridBehavior()
        {
            dgvChiTiet.StyleCustomMode = true;
            dgvChiTiet.RectColor = this.BackColor;
            dgvChiTiet.BorderStyle = BorderStyle.None;
            dgvChiTiet.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChiTiet.GridColor = Color.FromArgb(255, 200, 210);
            dgvChiTiet.BackgroundColor = Color.White;
            dgvChiTiet.EnableHeadersVisualStyles = false;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void uiSymbolButtonThoat_Click(object sender, EventArgs e)
        {
            // Đóng form khi nhấn nút Thoát
            this.Close();
        }

        private void uiSymbolButtonThuNho_Click(object sender, EventArgs e)
        {
            // Thu nhỏ form khi nhấn nút Thu Nhỏ
            this.WindowState = FormWindowState.Minimized;
        }

        private async void btnXoaHoaDon_Click(object sender, EventArgs e)
        {
            // 1. Hỏi lại người dùng cho chắc chắn
            var res = MessageBox.Show($"Bạn có chắc chắn muốn XÓA/HỦY hóa đơn số {_maHD} này không?\nThao tác này không thể hoàn tác, và số lượng sản phẩm sẽ được cộng lại vào kho!",
                                      "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (res == DialogResult.Yes)
            {
                try
                {
                    // 2. Lấy hóa đơn cùng toàn bộ các chi tiết của nó lên
                    var hd = await db.HoaDonBans.Include(x => x.ChiTietHoaDonBans)
                                                .FirstOrDefaultAsync(x => x.MaHoaDon == _maHD);

                    if (hd != null)
                    {
                        // 3. Hoàn lại số lượng tồn kho cho Sản phẩm (Nghiệp vụ cực kỳ quan trọng)
                        foreach (var ct in hd.ChiTietHoaDonBans)
                        {
                            var sp = await db.SanPhams.FindAsync(ct.MaSanPham);
                            if (sp != null)
                            {
                                sp.SoLuongTon += ct.SoLuong; // Cộng trả lại kho
                            }
                        }

                        // 4. Xóa chi tiết hóa đơn trước (Để không bị lỗi dính Khóa ngoại SQL)
                        db.ChiTietHoaDonBans.RemoveRange(hd.ChiTietHoaDonBans);

                        // 5. Xóa hóa đơn chính
                        db.HoaDonBans.Remove(hd);

                        // 6. Lưu toàn bộ xuống CSDL
                        await db.SaveChangesAsync();

                        MessageBox.Show("Đã xóa/hủy hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 7. BÁO TÍN HIỆU RA NGOÀI VÀ ĐÓNG FORM
                        // (Tín hiệu OK này sẽ làm cho cái lưới ở UC_DonHang tự động Load lại)
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa hóa đơn: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}