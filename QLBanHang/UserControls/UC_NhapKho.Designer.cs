using System.Drawing;
using System.Windows.Forms;

namespace QLBanHang.UserControls
{
    partial class UC_NhapKho
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            lblTitle = new Sunny.UI.UILabel();
            lblTongPhieu = new Sunny.UI.UILabel();
            lblTongTienNhap = new Sunny.UI.UILabel();
            cbTimKiem = new Sunny.UI.UIComboBox();
            txtTimKiem = new Sunny.UI.UITextBox();
            btnTaoPhieu = new Sunny.UI.UIButton();
            panelContainer = new Sunny.UI.UIPanel();
            dgvPhieuNhap = new Sunny.UI.UIDataGridView();
            colSTT = new DataGridViewTextBoxColumn();
            colMaPhieu = new DataGridViewTextBoxColumn();
            colNhaCungCap = new DataGridViewTextBoxColumn();
            colNhanVien = new DataGridViewTextBoxColumn();
            colNgayNhap = new DataGridViewTextBoxColumn();
            colTongTien = new DataGridViewTextBoxColumn();
            colXemChiTiet = new DataGridViewLinkColumn();
            panelContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.FromArgb(45, 45, 60);
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(4, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(496, 50);
            lblTitle.TabIndex = 6;
            lblTitle.Text = "📦 QUẢN LÝ NHẬP KHO";
            // 
            // lblTongPhieu
            // 
            lblTongPhieu.BackColor = Color.FromArgb(45, 45, 60);
            lblTongPhieu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongPhieu.ForeColor = Color.FromArgb(255, 170, 190);
            lblTongPhieu.Location = new Point(25, 80);
            lblTongPhieu.Name = "lblTongPhieu";
            lblTongPhieu.Size = new Size(180, 30);
            lblTongPhieu.TabIndex = 5;
            lblTongPhieu.Text = "Tổng số phiếu: 0";
            // 
            // lblTongTienNhap
            // 
            lblTongTienNhap.BackColor = Color.FromArgb(45, 45, 60);
            lblTongTienNhap.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongTienNhap.ForeColor = Color.LimeGreen;
            lblTongTienNhap.Location = new Point(200, 80);
            lblTongTienNhap.Name = "lblTongTienNhap";
            lblTongTienNhap.Size = new Size(300, 30);
            lblTongTienNhap.TabIndex = 4;
            lblTongTienNhap.Text = "Tổng chi: 0 đ";
            // 
            // cbTimKiem
            // 
            cbTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cbTimKiem.BackColor = Color.FromArgb(45, 45, 60);
            cbTimKiem.DataSource = null;
            cbTimKiem.FillColor = Color.White;
            cbTimKiem.Font = new Font("Segoe UI", 12F);
            cbTimKiem.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cbTimKiem.Items.AddRange(new object[] { "Mã Phiếu", "Nhà Cung Cấp" });
            cbTimKiem.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cbTimKiem.Location = new Point(510, 25);
            cbTimKiem.Margin = new Padding(4, 5, 4, 5);
            cbTimKiem.MinimumSize = new Size(63, 0);
            cbTimKiem.Name = "cbTimKiem";
            cbTimKiem.Padding = new Padding(0, 0, 30, 2);
            cbTimKiem.Radius = 15;
            cbTimKiem.Size = new Size(160, 40);
            cbTimKiem.SymbolSize = 24;
            cbTimKiem.TabIndex = 3;
            cbTimKiem.Text = "Nhà Cung Cấp";
            cbTimKiem.TextAlignment = ContentAlignment.MiddleLeft;
            cbTimKiem.Watermark = "";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.BackColor = Color.FromArgb(45, 45, 60);
            txtTimKiem.Font = new Font("Segoe UI", 12F);
            txtTimKiem.Location = new Point(680, 25);
            txtTimKiem.Margin = new Padding(4, 5, 4, 5);
            txtTimKiem.MinimumSize = new Size(1, 16);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Padding = new Padding(5);
            txtTimKiem.Radius = 20;
            txtTimKiem.ShowText = false;
            txtTimKiem.Size = new Size(320, 40);
            txtTimKiem.TabIndex = 2;
            txtTimKiem.TextAlignment = ContentAlignment.MiddleLeft;
            txtTimKiem.Watermark = "Nhập nội dung tìm kiếm...";
            // 
            // btnTaoPhieu
            // 
            btnTaoPhieu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTaoPhieu.BackColor = Color.FromArgb(45, 45, 60);
            btnTaoPhieu.Cursor = Cursors.Hand;
            btnTaoPhieu.FillColor = Color.FromArgb(255, 170, 190);
            btnTaoPhieu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnTaoPhieu.ForeColor = Color.Black;
            btnTaoPhieu.Location = new Point(1007, 25);
            btnTaoPhieu.MinimumSize = new Size(1, 1);
            btnTaoPhieu.Name = "btnTaoPhieu";
            btnTaoPhieu.Radius = 20;
            btnTaoPhieu.Size = new Size(203, 40);
            btnTaoPhieu.TabIndex = 1;
            btnTaoPhieu.Text = "+ NHẬP HÀNG MỚI";
            btnTaoPhieu.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // panelContainer
            // 
            panelContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelContainer.Controls.Add(dgvPhieuNhap);
            panelContainer.FillColor = Color.FromArgb(45, 45, 60);
            panelContainer.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            panelContainer.Location = new Point(20, 130);
            panelContainer.Margin = new Padding(4, 5, 4, 5);
            panelContainer.MinimumSize = new Size(1, 1);
            panelContainer.Name = "panelContainer";
            panelContainer.Radius = 25;
            panelContainer.RectColor = Color.FromArgb(45, 45, 60);
            panelContainer.Size = new Size(1190, 600);
            panelContainer.TabIndex = 0;
            panelContainer.Text = null;
            panelContainer.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // dgvPhieuNhap
            // 
            dgvPhieuNhap.AllowUserToAddRows = false;
            dgvPhieuNhap.AllowUserToDeleteRows = false;
            dgvPhieuNhap.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 243, 255);
            dgvPhieuNhap.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPhieuNhap.BackgroundColor = Color.FromArgb(45, 45, 60);
            dgvPhieuNhap.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvPhieuNhap.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPhieuNhap.ColumnHeadersHeight = 32;
            dgvPhieuNhap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPhieuNhap.Columns.AddRange(new DataGridViewColumn[] { colSTT, colMaPhieu, colNhaCungCap, colNhanVien, colNgayNhap, colTongTien, colXemChiTiet });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvPhieuNhap.DefaultCellStyle = dataGridViewCellStyle3;
            dgvPhieuNhap.Dock = DockStyle.Fill;
            dgvPhieuNhap.EnableHeadersVisualStyles = false;
            dgvPhieuNhap.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvPhieuNhap.GridColor = Color.FromArgb(80, 160, 255);
            dgvPhieuNhap.Location = new Point(0, 0);
            dgvPhieuNhap.Name = "dgvPhieuNhap";
            dgvPhieuNhap.ReadOnly = true;
            dgvPhieuNhap.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvPhieuNhap.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvPhieuNhap.RowHeadersVisible = false;
            dgvPhieuNhap.RowHeadersWidth = 51;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvPhieuNhap.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvPhieuNhap.SelectedIndex = -1;
            dgvPhieuNhap.Size = new Size(1190, 600);
            dgvPhieuNhap.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvPhieuNhap.TabIndex = 0;
            // 
            // colSTT
            // 
            colSTT.HeaderText = "STT";
            colSTT.MinimumWidth = 6;
            colSTT.Name = "colSTT";
            colSTT.ReadOnly = true;
            colSTT.Width = 60;
            // 
            // colMaPhieu
            // 
            colMaPhieu.HeaderText = "Mã Phiếu";
            colMaPhieu.MinimumWidth = 6;
            colMaPhieu.Name = "colMaPhieu";
            colMaPhieu.ReadOnly = true;
            colMaPhieu.Width = 120;
            // 
            // colNhaCungCap
            // 
            colNhaCungCap.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colNhaCungCap.HeaderText = "Nhà Cung Cấp";
            colNhaCungCap.MinimumWidth = 6;
            colNhaCungCap.Name = "colNhaCungCap";
            colNhaCungCap.ReadOnly = true;
            // 
            // colNhanVien
            // 
            colNhanVien.HeaderText = "Người Nhập";
            colNhanVien.MinimumWidth = 6;
            colNhanVien.Name = "colNhanVien";
            colNhanVien.ReadOnly = true;
            colNhanVien.Width = 200;
            // 
            // colNgayNhap
            // 
            colNgayNhap.HeaderText = "Ngày Nhập";
            colNgayNhap.MinimumWidth = 6;
            colNgayNhap.Name = "colNgayNhap";
            colNgayNhap.ReadOnly = true;
            colNgayNhap.Width = 180;
            // 
            // colTongTien
            // 
            colTongTien.HeaderText = "Tổng Tiền";
            colTongTien.MinimumWidth = 6;
            colTongTien.Name = "colTongTien";
            colTongTien.ReadOnly = true;
            colTongTien.Width = 150;
            // 
            // colXemChiTiet
            // 
            colXemChiTiet.ActiveLinkColor = Color.White;
            colXemChiTiet.HeaderText = "";
            colXemChiTiet.LinkColor = Color.FromArgb(100, 200, 255);
            colXemChiTiet.MinimumWidth = 6;
            colXemChiTiet.Name = "colXemChiTiet";
            colXemChiTiet.ReadOnly = true;
            colXemChiTiet.Text = "Xem chi tiết";
            colXemChiTiet.UseColumnTextForLinkValue = true;
            colXemChiTiet.Width = 120;
            // 
            // UC_NhapKho
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Transparent;
            Controls.Add(panelContainer);
            Controls.Add(btnTaoPhieu);
            Controls.Add(txtTimKiem);
            Controls.Add(cbTimKiem);
            Controls.Add(lblTongTienNhap);
            Controls.Add(lblTongPhieu);
            Controls.Add(lblTitle);
            FillColor = Color.FromArgb(45, 45, 60);
            Name = "UC_NhapKho";
            RectColor = Color.FromArgb(45, 45, 60);
            Size = new Size(1241, 758);
            panelContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhieuNhap).EndInit();
            ResumeLayout(false);
        }

        private Sunny.UI.UILabel lblTitle;
        private Sunny.UI.UILabel lblTongPhieu;
        private Sunny.UI.UILabel lblTongTienNhap;
        private Sunny.UI.UIComboBox cbTimKiem;
        private Sunny.UI.UITextBox txtTimKiem;
        private Sunny.UI.UIButton btnTaoPhieu;
        private Sunny.UI.UIPanel panelContainer;
        private Sunny.UI.UIDataGridView dgvPhieuNhap;
        private DataGridViewTextBoxColumn colSTT;
        private DataGridViewTextBoxColumn colMaPhieu;
        private DataGridViewTextBoxColumn colNhaCungCap;
        private DataGridViewTextBoxColumn colNhanVien;
        private DataGridViewTextBoxColumn colNgayNhap;
        private DataGridViewTextBoxColumn colTongTien;
        private DataGridViewLinkColumn colXemChiTiet;
    }
}