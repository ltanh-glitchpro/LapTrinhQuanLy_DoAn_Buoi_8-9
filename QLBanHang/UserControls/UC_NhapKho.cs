using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Sunny.UI;
using QLBanHang.Data;
using Microsoft.EntityFrameworkCore;

namespace QLBanHang.UserControls
{
    public partial class UC_NhapKho : UIUserControl
    {
        private QLBHDbContext _context;

        public UC_NhapKho()
        {
            InitializeComponent();
            _context = new QLBHDbContext();

            // Đồng bộ màu nền
            this.BackColor = Color.FromArgb(25, 25, 40);
            ApplyGridStyle();

            this.Load += UC_NhapKho_Load;
            btnTaoPhieu.Click += btnTaoPhieu_Click;
            txtTimKiem.TextChanged += TxtTimKiem_TextChanged;
            cbTimKiem.SelectedIndexChanged += (s, e) => LoadDuLieuPhieuNhap();
            dgvPhieuNhap.CellContentClick += dgvPhieuNhap_CellContentClick;
        }

        // ================= HÀM LÀM ĐẸP LƯỚI (MỚI) =================
        private void ApplyGridStyle()
        {
            if (dgvPhieuNhap == null) return;

            dgvPhieuNhap.Style = UIStyle.Custom;
            dgvPhieuNhap.EnableHeadersVisualStyles = false;
            dgvPhieuNhap.BorderStyle = BorderStyle.None;

            // 1. HIỂN THỊ LƯỚI CỘT & DÒNG (Đổi thành Single thay vì SingleHorizontal)
            dgvPhieuNhap.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvPhieuNhap.GridColor = Color.FromArgb(80, 80, 100); // Màu viền xám nhạt tinh tế

            // 2. CHỈNH CHIỀU CAO DÒNG & KHOẢNG CÁCH CHỮ (PADDING)
            dgvPhieuNhap.RowTemplate.Height = 45; // Chiều cao mỗi dòng to ra
            dgvPhieuNhap.DefaultCellStyle.Padding = new Padding(5, 5, 5, 5); // Khoảng cách chữ cách lề 5px

            // 3. CHỈNH CHIỀU CAO & MÀU DÒNG TIÊU ĐỀ
            dgvPhieuNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPhieuNhap.ColumnHeadersHeight = 50; // Chiều cao tiêu đề bự ra
            dgvPhieuNhap.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 35);
            dgvPhieuNhap.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPhieuNhap.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            dgvPhieuNhap.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            // 4. PHỐI MÀU NỀN DARK THEME
            dgvPhieuNhap.BackgroundColor = Color.FromArgb(45, 45, 60);
            dgvPhieuNhap.StripeOddColor = Color.FromArgb(45, 45, 60); // Màu dòng lẻ
            dgvPhieuNhap.StripeEvenColor = Color.FromArgb(55, 55, 70); // Màu dòng chẵn

            dgvPhieuNhap.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 60);
            dgvPhieuNhap.DefaultCellStyle.ForeColor = Color.White;
            dgvPhieuNhap.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 170, 190); // Màu lúc click chọn
            dgvPhieuNhap.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvPhieuNhap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void UC_NhapKho_Load(object sender, EventArgs e)
        {
            LoadDuLieuPhieuNhap();
        }

        private void LoadDuLieuPhieuNhap()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim().ToLower();
                string tieuChi = cbTimKiem.Text;

                var query = _context.PhieuNhapKhos
                                    .Include(p => p.MaNccNavigation)
                                    .Include(p => p.MaNhanVienNavigation)
                                    .AsQueryable();

                if (!string.IsNullOrEmpty(keyword))
                {
                    if (tieuChi == "Mã Phiếu")
                        query = query.Where(p => p.MaPhieuNhap.ToString().Contains(keyword) || ("PN" + p.MaPhieuNhap).ToLower().Contains(keyword));
                    else if (tieuChi == "Nhà Cung Cấp")
                        query = query.Where(p => p.MaNccNavigation.TenNcc.ToLower().Contains(keyword));
                }

                var danhSachPhieu = query.OrderByDescending(p => p.NgayNhap).ToList();
                dgvPhieuNhap.Rows.Clear();
                int stt = 1; decimal tongTien = 0;

                foreach (var pn in danhSachPhieu)
                {
                    dgvPhieuNhap.Rows.Add(
                        stt++,
                        "PN" + pn.MaPhieuNhap.ToString("D4"),
                        pn.MaNccNavigation?.TenNcc ?? "N/A",
                        pn.MaNhanVienNavigation?.HoTen ?? "N/A",
                        pn.NgayNhap?.ToString("dd/MM/yyyy HH:mm"),
                        (pn.TongTienNhap ?? 0).ToString("N0") + " đ"
                    );
                    tongTien += pn.TongTienNhap ?? 0;
                }

                lblTongPhieu.Text = $"Tổng số phiếu: {danhSachPhieu.Count}";
                lblTongTienNhap.Text = $"Tổng chi: {tongTien.ToString("N0")} đ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtTimKiem_TextChanged(object sender, EventArgs e) { LoadDuLieuPhieuNhap(); }

        private void btnTaoPhieu_Click(object sender, EventArgs e)
        {
            Forms.frmTaoPhieuNhap frm = new Forms.frmTaoPhieuNhap();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDuLieuPhieuNhap();
            }
        }

        private void dgvPhieuNhap_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPhieuNhap.Columns[e.ColumnIndex].Name == "colXemChiTiet")
            {
                string maPhieuText = dgvPhieuNhap.Rows[e.RowIndex].Cells["colMaPhieu"].Value.ToString();
                int maPhieuID = int.Parse(maPhieuText.Replace("PN", ""));
                MessageBox.Show($"Bạn vừa chọn xem chi tiết Phiếu Nhập: {maPhieuText}\nTính năng đang phát triển!", "Thông báo");
            }
        }
    }
}