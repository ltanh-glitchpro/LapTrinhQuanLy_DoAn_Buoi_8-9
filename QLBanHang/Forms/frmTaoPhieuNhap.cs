using QLBanHang.Data;
using Sunny.UI;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace QLBanHang.Forms
{
    public partial class frmTaoPhieuNhap : UIForm
    {
        private QLBHDbContext db = new QLBHDbContext();
        private decimal _tongTienPhieuNhap = 0;

        public frmTaoPhieuNhap()
        {
            InitializeComponent();
            ApplyGridBehavior();

            txtMaPhieu.Text = "PN_AUTO";
            dpNgayNhap.Value = DateTime.Now;
            txtNhanVien.Text = Forms.frmMain.TenNhanVienDangNhap;

            this.Load += FrmTaoPhieuNhap_Load;
            btnThemSP.Click += btnThemSP_Click;
            btnLuuPhieu.Click += btnLuuPhieu_Click;
            uiSymbolButtonThoat.Click += (s, e) => this.Close();

            // SỰ KIỆN TÍNH TIỀN (CHUẨN XÁC, KHÔNG LỖI)
            dgvChiTiet.CellValueChanged += dgvChiTiet_CellValueChanged;
            dgvChiTiet.DataError += (s, e) => { e.Cancel = true; };
        }

        private void FrmTaoPhieuNhap_Load(object sender, EventArgs e)
        {
            LoadComboBoxData();
        }

        private void LoadComboBoxData()
        {
            var nccList = db.NhaCungCaps.Select(n => new { n.MaNcc, n.TenNcc }).ToList();
            cbNhaCungCap.DataSource = nccList;
            cbNhaCungCap.DisplayMember = "TenNcc";
            cbNhaCungCap.ValueMember = "MaNcc";

            var spList = db.SanPhams.Select(s => new { s.MaSanPham, s.TenSanPham }).ToList();
            cbSanPham.DataSource = spList;
            cbSanPham.DisplayMember = "TenSanPham";
            cbSanPham.ValueMember = "MaSanPham";
            cbSanPham.SelectedIndex = -1;
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            if (cbSanPham.SelectedValue == null) return;
            int maSP = (int)cbSanPham.SelectedValue;
            string tenSP = cbSanPham.Text;

            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                if (Convert.ToInt32(row.Cells["colMaSP"].Value) == maSP)
                {
                    int slCu = Convert.ToInt32(row.Cells["colSoLuong"].Value);
                    row.Cells["colSoLuong"].Value = slCu + 1;
                    return;
                }
            }
            dgvChiTiet.Rows.Add(maSP, tenSP, 1, 0, 0);
            TinhTongTien();
        }

        private void dgvChiTiet_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && (dgvChiTiet.Columns[e.ColumnIndex].Name == "colSoLuong" || dgvChiTiet.Columns[e.ColumnIndex].Name == "colDonGiaNhap"))
            {
                var row = dgvChiTiet.Rows[e.RowIndex];
                string strSoLuong = row.Cells["colSoLuong"].Value?.ToString() ?? "0";
                string strDonGia = row.Cells["colDonGiaNhap"].Value?.ToString() ?? "0";

                decimal.TryParse(strSoLuong, out decimal soLuong);
                decimal.TryParse(strDonGia, out decimal donGiaNhap);

                row.Cells["colThanhTien"].Value = soLuong * donGiaNhap;
                TinhTongTien();
            }
        }

        private void TinhTongTien()
        {
            _tongTienPhieuNhap = 0;
            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                if (row.Cells["colThanhTien"].Value != null)
                {
                    _tongTienPhieuNhap += Convert.ToDecimal(row.Cells["colThanhTien"].Value);
                }
            }
            lblTongTien.Text = _tongTienPhieuNhap.ToString("N0") + " đ";
        }

        private async void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            if (cbNhaCungCap.SelectedValue == null) { this.ShowWarningTip("Vui lòng chọn Nhà cung cấp!"); return; }
            if (dgvChiTiet.Rows.Count == 0) { this.ShowWarningTip("Lưới sản phẩm đang trống!"); return; }

            if (MessageBox.Show($"Xác nhận nhập lô hàng: {lblTongTien.Text}?", "Nhập Kho", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    PhieuNhapKho pn = new PhieuNhapKho
                    {
                        MaNcc = (int)cbNhaCungCap.SelectedValue,
                        MaNhanVien = Forms.frmMain.MaNhanVienDangNhap,
                        NgayNhap = dpNgayNhap.Value,
                        TongTienNhap = _tongTienPhieuNhap
                    };
                    db.PhieuNhapKhos.Add(pn);
                    await db.SaveChangesAsync();

                    foreach (DataGridViewRow row in dgvChiTiet.Rows)
                    {
                        if (row.IsNewRow) continue;
                        int maSP = Convert.ToInt32(row.Cells["colMaSP"].Value);
                        int soLuong = Convert.ToInt32(row.Cells["colSoLuong"].Value);
                        decimal donGiaNhap = Convert.ToDecimal(row.Cells["colDonGiaNhap"].Value);

                        db.ChiTietPhieuNhaps.Add(new ChiTietPhieuNhap { MaPhieuNhap = pn.MaPhieuNhap, MaSanPham = maSP, SoLuongNhap = soLuong, DonGiaNhap = donGiaNhap });

                        var sp = await db.SanPhams.FindAsync(maSP);
                        if (sp != null) sp.SoLuongTon += soLuong;
                    }
                    await db.SaveChangesAsync();

                    this.ShowSuccessTip("Lưu Phiếu và Cộng Kho Thành Công!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi lưu phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ApplyGridBehavior()
        {
            if (dgvChiTiet == null) return;
            dgvChiTiet.Style = UIStyle.Custom;
            dgvChiTiet.EnableHeadersVisualStyles = false;
            dgvChiTiet.BorderStyle = BorderStyle.None;
            dgvChiTiet.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChiTiet.BackgroundColor = Color.FromArgb(45, 45, 60);
            dgvChiTiet.GridColor = Color.FromArgb(80, 80, 100);
            dgvChiTiet.StripeOddColor = Color.FromArgb(45, 45, 60);
            dgvChiTiet.StripeEvenColor = Color.FromArgb(55, 55, 70);
            dgvChiTiet.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 35);
            dgvChiTiet.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvChiTiet.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvChiTiet.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvChiTiet.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 60);
            dgvChiTiet.DefaultCellStyle.ForeColor = Color.White;
            dgvChiTiet.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 170, 190);
            dgvChiTiet.DefaultCellStyle.SelectionForeColor = Color.Black;
        }
    }
}