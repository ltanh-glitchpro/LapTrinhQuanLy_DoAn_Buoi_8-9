using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Sunny.UI;
using QLBanHang.Data;
using Microsoft.EntityFrameworkCore;

namespace QLBanHang.UserControls
{
    public partial class UC_DonHang : UIUserControl
    {
        private QLBHDbContext _context;

        public UC_DonHang()
        {
            InitializeComponent();

            _context = new QLBHDbContext();

            this.BackColor = Color.FromArgb(25, 25, 40);

            ApplyGridStyle();

            this.Load += UC_DonHang_Load;
        }

        private void UC_DonHang_Load(object sender, EventArgs e)
        {
            LoadComboKhachHang();
            LoadHoaDon();
        }

        // ================= STYLE GRID =================
        private void ApplyGridStyle()
        {
            dgvHoaDon.EnableHeadersVisualStyles = false;

            dgvHoaDon.BackgroundColor = Color.FromArgb(30, 30, 45);
            dgvHoaDon.BorderStyle = BorderStyle.None;

            dgvHoaDon.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
            dgvHoaDon.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgvHoaDon.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            dgvHoaDon.ColumnHeadersHeight = 45;

            dgvHoaDon.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgvHoaDon.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(255, 180, 200);

            dgvHoaDon.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvHoaDon.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvHoaDon.RowHeadersVisible = false;

            dgvHoaDon.RowTemplate.Height = 50;

            dgvHoaDon.CellBorderStyle = DataGridViewCellBorderStyle.None;

            dgvHoaDon.AllowUserToAddRows = false;

            dgvHoaDon.ScrollBars = ScrollBars.Vertical;
        }

        // ================= LOAD COMBO KHÁCH HÀNG =================
        private void LoadComboKhachHang()
        {
            var kh = _context.KhachHangs
                .Select(x => new
                {
                    x.MaKhachHang,
                    x.HoTen
                })
                .ToList();

            cbTimKiem.DataSource = kh;
            cbTimKiem.DisplayMember = "HoTen";
            cbTimKiem.ValueMember = "MaKhachHang";
        }

        // ================= LOAD HÓA ĐƠN =================
        private void LoadHoaDon()
        {
            try
            {
                var data = _context.HoaDonBans
                    .Include(x => x.MaKhachHangNavigation)
                    .Include(x => x.MaNhanVienNavigation)
                    .Include(x => x.MaKhuyenMaiNavigation)
                    .Include(x => x.MaHtttNavigation)
                    .OrderByDescending(x => x.NgayBan)
                    .ToList();

                dgvHoaDon.Rows.Clear();

                int stt = 1;

                foreach (var hd in data)
                {
                    dgvHoaDon.Rows.Add(
                        stt++,
                        hd.MaHoaDon,
                        hd.NgayBan?.ToString("dd/MM/yyyy") ?? "",
                        hd.MaKhachHangNavigation?.HoTen ?? "Khách lẻ",
                        hd.MaNhanVienNavigation?.HoTen ?? "",
                        hd.MaHtttNavigation?.TenHttt ?? "",
                        hd.MaKhuyenMaiNavigation?.TenChuongTrinh ?? "",
                        string.Format("{0:N0} VND", hd.TongTien ?? 0)
                    );
                }

                ApplyRowStyle();

                lblTongDon.Text = "Tổng đơn: " + data.Count;

                lblTongDoanhThu.Text = "Tổng doanh thu: " +
                    string.Format("{0:N0} VND",
                    data.Sum(x => x.TongTien ?? 0));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        // ================= STYLE ROW =================
        private void ApplyRowStyle()
        {
            for (int i = 0; i < dgvHoaDon.Rows.Count; i++)
            {
                DataGridViewRow row = dgvHoaDon.Rows[i];

                row.DefaultCellStyle.SelectionBackColor =
                    Color.FromArgb(255, 170, 190);

                if (i % 2 == 0)
                {
                    // trắng
                    row.DefaultCellStyle.BackColor = Color.White;
                }
                else
                {
                    // hồng
                    row.DefaultCellStyle.BackColor =
                        Color.FromArgb(255, 220, 225);
                }

                row.DefaultCellStyle.ForeColor = Color.Black;

                // khoảng cách giữa các dòng
                row.Height = 55;

                row.DividerHeight = 6;
            }
        }

        // ================= SEARCH =================
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.ToLower().Trim();

            var data = _context.HoaDonBans
                .Include(x => x.MaKhachHangNavigation)
                .Include(x => x.MaNhanVienNavigation)
                .Include(x => x.MaKhuyenMaiNavigation)
                .Include(x => x.MaHtttNavigation)
                .Where(x =>
                    x.MaKhachHangNavigation != null &&
                    x.MaKhachHangNavigation.HoTen.ToLower().Contains(keyword))
                .OrderByDescending(x => x.NgayBan)
                .ToList();

            dgvHoaDon.Rows.Clear();

            int stt = 1;

            foreach (var hd in data)
            {
                dgvHoaDon.Rows.Add(
                    stt++,
                    hd.MaHoaDon,
                    hd.NgayBan?.ToString("dd/MM/yyyy") ?? "",
                    hd.MaKhachHangNavigation?.HoTen ?? "",
                    hd.MaNhanVienNavigation?.HoTen ?? "",
                    hd.MaHtttNavigation?.TenHttt ?? "",
                    hd.MaKhuyenMaiNavigation?.TenChuongTrinh ?? "",
                    string.Format("{0:N0} VND", hd.TongTien ?? 0)
                );
            }

            ApplyRowStyle();
        }

        // ================= BUTTON TẠO =================
        private void btnTao_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng tạo hóa đơn sẽ làm ở bước tiếp theo!");
        }
    }
}