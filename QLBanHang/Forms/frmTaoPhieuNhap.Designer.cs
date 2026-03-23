using System.Drawing;
using System.Windows.Forms;

namespace QLBanHang.Forms
{
    partial class frmTaoPhieuNhap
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
            pnlTrai = new Sunny.UI.UIPanel();
            btnThemSP = new Sunny.UI.UIButton();
            cbSanPham = new Sunny.UI.UIComboBox();
            uiLabel4 = new Sunny.UI.UILabel();
            dgvChiTiet = new Sunny.UI.UIDataGridView();
            colMaSP = new DataGridViewTextBoxColumn();
            colTenSP = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colDonGiaNhap = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            pnlPhai = new Sunny.UI.UIPanel();
            dpNgayNhap = new DateTimePicker();
            txtNgayNhap = new Sunny.UI.UITextBox();
            btnLuuPhieu = new Sunny.UI.UIButton();
            lblTongTien = new Sunny.UI.UILabel();
            uiLabel5 = new Sunny.UI.UILabel();
            cbNhaCungCap = new Sunny.UI.UIComboBox();
            uiLabel3 = new Sunny.UI.UILabel();
            txtNhanVien = new Sunny.UI.UITextBox();
            uiLabel2 = new Sunny.UI.UILabel();
            lblNgayBan = new Sunny.UI.UILabel();
            txtMaPhieu = new Sunny.UI.UITextBox();
            uiLabel1 = new Sunny.UI.UILabel();
            uiSymbolButtonThoat = new Sunny.UI.UISymbolButton();
            pnlTrai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            pnlPhai.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(15, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(350, 40);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "TẠO PHIẾU NHẬP KHO";
            // 
            // pnlTrai
            // 
            pnlTrai.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlTrai.Controls.Add(btnThemSP);
            pnlTrai.Controls.Add(cbSanPham);
            pnlTrai.Controls.Add(uiLabel4);
            pnlTrai.Controls.Add(dgvChiTiet);
            pnlTrai.FillColor = Color.FromArgb(45, 45, 60);
            pnlTrai.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            pnlTrai.Location = new Point(15, 75);
            pnlTrai.Margin = new Padding(4, 5, 4, 5);
            pnlTrai.MinimumSize = new Size(1, 1);
            pnlTrai.Name = "pnlTrai";
            pnlTrai.Radius = 20;
            pnlTrai.RectColor = Color.FromArgb(45, 45, 60);
            pnlTrai.Size = new Size(740, 650);
            pnlTrai.TabIndex = 1;
            pnlTrai.Text = null;
            pnlTrai.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // btnThemSP
            // 
            btnThemSP.FillColor = Color.FromArgb(100, 200, 255);
            btnThemSP.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnThemSP.Location = new Point(560, 15);
            btnThemSP.MinimumSize = new Size(1, 1);
            btnThemSP.Name = "btnThemSP";
            btnThemSP.Radius = 10;
            btnThemSP.Size = new Size(160, 40);
            btnThemSP.TabIndex = 0;
            btnThemSP.Text = "Thêm vào lưới";
            btnThemSP.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // cbSanPham
            // 
            cbSanPham.BackColor = Color.Transparent;
            cbSanPham.DataSource = null;
            cbSanPham.FillColor = Color.White;
            cbSanPham.Font = new Font("Segoe UI", 12F);
            cbSanPham.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cbSanPham.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cbSanPham.Location = new Point(175, 15);
            cbSanPham.Margin = new Padding(4, 5, 4, 5);
            cbSanPham.MinimumSize = new Size(63, 0);
            cbSanPham.Name = "cbSanPham";
            cbSanPham.Padding = new Padding(0, 0, 30, 2);
            cbSanPham.Radius = 20;
            cbSanPham.Size = new Size(365, 40);
            cbSanPham.SymbolSize = 24;
            cbSanPham.TabIndex = 1;
            cbSanPham.TextAlignment = ContentAlignment.MiddleLeft;
            cbSanPham.Watermark = "";
            // 
            // uiLabel4
            // 
            uiLabel4.BackColor = Color.Transparent;
            uiLabel4.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            uiLabel4.ForeColor = Color.White;
            uiLabel4.Location = new Point(10, 20);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(158, 35);
            uiLabel4.TabIndex = 2;
            uiLabel4.Text = "Chọn sản phẩm:";
            uiLabel4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvChiTiet
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 243, 255);
            dgvChiTiet.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvChiTiet.BackgroundColor = Color.FromArgb(30, 30, 35);
            dgvChiTiet.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvChiTiet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvChiTiet.ColumnHeadersHeight = 32;
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colMaSP, colTenSP, colSoLuong, colDonGiaNhap, colThanhTien });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvChiTiet.DefaultCellStyle = dataGridViewCellStyle3;
            dgvChiTiet.EnableHeadersVisualStyles = false;
            dgvChiTiet.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvChiTiet.GridColor = Color.FromArgb(80, 160, 255);
            dgvChiTiet.Location = new Point(10, 75);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvChiTiet.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 51;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvChiTiet.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvChiTiet.SelectedIndex = -1;
            dgvChiTiet.Size = new Size(720, 560);
            dgvChiTiet.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvChiTiet.TabIndex = 3;
            // 
            // colMaSP
            // 
            colMaSP.HeaderText = "Mã SP";
            colMaSP.MinimumWidth = 6;
            colMaSP.Name = "colMaSP";
            colMaSP.Visible = false;
            colMaSP.Width = 125;
            // 
            // colTenSP
            // 
            colTenSP.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTenSP.HeaderText = "Tên Sản Phẩm";
            colTenSP.MinimumWidth = 6;
            colTenSP.Name = "colTenSP";
            colTenSP.ReadOnly = true;
            // 
            // colSoLuong
            // 
            colSoLuong.HeaderText = "Số Lượng";
            colSoLuong.MinimumWidth = 6;
            colSoLuong.Name = "colSoLuong";
            colSoLuong.Width = 125;
            // 
            // colDonGiaNhap
            // 
            colDonGiaNhap.HeaderText = "Đơn Giá Nhập";
            colDonGiaNhap.MinimumWidth = 6;
            colDonGiaNhap.Name = "colDonGiaNhap";
            colDonGiaNhap.Width = 150;
            // 
            // colThanhTien
            // 
            colThanhTien.HeaderText = "Thành Tiền";
            colThanhTien.MinimumWidth = 6;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            colThanhTien.Width = 150;
            // 
            // pnlPhai
            // 
            pnlPhai.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            pnlPhai.Controls.Add(dpNgayNhap);
            pnlPhai.Controls.Add(txtNgayNhap);
            pnlPhai.Controls.Add(btnLuuPhieu);
            pnlPhai.Controls.Add(lblTongTien);
            pnlPhai.Controls.Add(uiLabel5);
            pnlPhai.Controls.Add(cbNhaCungCap);
            pnlPhai.Controls.Add(uiLabel3);
            pnlPhai.Controls.Add(txtNhanVien);
            pnlPhai.Controls.Add(uiLabel2);
            pnlPhai.Controls.Add(lblNgayBan);
            pnlPhai.Controls.Add(txtMaPhieu);
            pnlPhai.Controls.Add(uiLabel1);
            pnlPhai.FillColor = Color.FromArgb(45, 45, 60);
            pnlPhai.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            pnlPhai.Location = new Point(770, 75);
            pnlPhai.Margin = new Padding(4, 5, 4, 5);
            pnlPhai.MinimumSize = new Size(1, 1);
            pnlPhai.Name = "pnlPhai";
            pnlPhai.Radius = 20;
            pnlPhai.RectColor = Color.FromArgb(45, 45, 60);
            pnlPhai.Size = new Size(410, 650);
            pnlPhai.TabIndex = 0;
            pnlPhai.Text = null;
            pnlPhai.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // dpNgayNhap
            // 
            dpNgayNhap.CalendarFont = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dpNgayNhap.Format = DateTimePickerFormat.Custom;
            dpNgayNhap.Location = new Point(148, 103);
            dpNgayNhap.Name = "dpNgayNhap";
            dpNgayNhap.Size = new Size(234, 30);
            dpNgayNhap.TabIndex = 11;
            // 
            // txtNgayNhap
            // 
            txtNgayNhap.BackColor = Color.Transparent;
            txtNgayNhap.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtNgayNhap.Location = new Point(140, 100);
            txtNgayNhap.Margin = new Padding(4, 5, 4, 5);
            txtNgayNhap.MinimumSize = new Size(1, 16);
            txtNgayNhap.Name = "txtNgayNhap";
            txtNgayNhap.Padding = new Padding(5);
            txtNgayNhap.Radius = 20;
            txtNgayNhap.ReadOnly = true;
            txtNgayNhap.ShowText = false;
            txtNgayNhap.Size = new Size(250, 35);
            txtNgayNhap.TabIndex = 10;
            txtNgayNhap.TextAlignment = ContentAlignment.MiddleLeft;
            txtNgayNhap.Watermark = "";
            // 
            // btnLuuPhieu
            // 
            btnLuuPhieu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnLuuPhieu.FillColor = Color.FromArgb(255, 170, 190);
            btnLuuPhieu.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnLuuPhieu.ForeColor = Color.Black;
            btnLuuPhieu.Location = new Point(20, 560);
            btnLuuPhieu.MinimumSize = new Size(1, 1);
            btnLuuPhieu.Name = "btnLuuPhieu";
            btnLuuPhieu.Radius = 15;
            btnLuuPhieu.Size = new Size(370, 60);
            btnLuuPhieu.TabIndex = 0;
            btnLuuPhieu.Text = "LƯU PHIẾU NHẬP KHO";
            btnLuuPhieu.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // lblTongTien
            // 
            lblTongTien.BackColor = Color.Transparent;
            lblTongTien.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.LimeGreen;
            lblTongTien.Location = new Point(20, 400);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(370, 50);
            lblTongTien.TabIndex = 1;
            lblTongTien.Text = "0 đ";
            lblTongTien.TextAlign = ContentAlignment.MiddleRight;
            // 
            // uiLabel5
            // 
            uiLabel5.BackColor = Color.Transparent;
            uiLabel5.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            uiLabel5.ForeColor = Color.White;
            uiLabel5.Location = new Point(20, 360);
            uiLabel5.Name = "uiLabel5";
            uiLabel5.Size = new Size(174, 40);
            uiLabel5.TabIndex = 2;
            uiLabel5.Text = "TỔNG TIỀN:";
            // 
            // cbNhaCungCap
            // 
            cbNhaCungCap.BackColor = Color.Transparent;
            cbNhaCungCap.DataSource = null;
            cbNhaCungCap.FillColor = Color.White;
            cbNhaCungCap.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            cbNhaCungCap.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cbNhaCungCap.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cbNhaCungCap.Location = new Point(30, 268);
            cbNhaCungCap.Margin = new Padding(4, 5, 4, 5);
            cbNhaCungCap.MinimumSize = new Size(63, 0);
            cbNhaCungCap.Name = "cbNhaCungCap";
            cbNhaCungCap.Padding = new Padding(0, 0, 30, 2);
            cbNhaCungCap.Radius = 20;
            cbNhaCungCap.Size = new Size(360, 41);
            cbNhaCungCap.SymbolSize = 24;
            cbNhaCungCap.TabIndex = 3;
            cbNhaCungCap.TextAlignment = ContentAlignment.MiddleLeft;
            cbNhaCungCap.Watermark = "";
            // 
            // uiLabel3
            // 
            uiLabel3.BackColor = Color.Transparent;
            uiLabel3.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            uiLabel3.ForeColor = Color.White;
            uiLabel3.Location = new Point(20, 230);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(150, 39);
            uiLabel3.TabIndex = 4;
            uiLabel3.Text = "Nhà Cung Cấp:";
            uiLabel3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtNhanVien
            // 
            txtNhanVien.BackColor = Color.Transparent;
            txtNhanVien.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtNhanVien.Location = new Point(140, 165);
            txtNhanVien.Margin = new Padding(4, 5, 4, 5);
            txtNhanVien.MinimumSize = new Size(1, 16);
            txtNhanVien.Name = "txtNhanVien";
            txtNhanVien.Padding = new Padding(5);
            txtNhanVien.Radius = 20;
            txtNhanVien.ReadOnly = true;
            txtNhanVien.ShowText = false;
            txtNhanVien.Size = new Size(250, 35);
            txtNhanVien.TabIndex = 5;
            txtNhanVien.TextAlignment = ContentAlignment.MiddleLeft;
            txtNhanVien.Watermark = "";
            // 
            // uiLabel2
            // 
            uiLabel2.BackColor = Color.Transparent;
            uiLabel2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            uiLabel2.ForeColor = Color.White;
            uiLabel2.Location = new Point(20, 170);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(124, 30);
            uiLabel2.TabIndex = 6;
            uiLabel2.Text = "Người Nhập:";
            uiLabel2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNgayBan
            // 
            lblNgayBan.BackColor = Color.Transparent;
            lblNgayBan.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblNgayBan.ForeColor = Color.White;
            lblNgayBan.Location = new Point(20, 100);
            lblNgayBan.Name = "lblNgayBan";
            lblNgayBan.Size = new Size(124, 30);
            lblNgayBan.TabIndex = 8;
            lblNgayBan.Text = "Ngày Nhập:";
            lblNgayBan.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtMaPhieu
            // 
            txtMaPhieu.BackColor = Color.Transparent;
            txtMaPhieu.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtMaPhieu.Location = new Point(140, 25);
            txtMaPhieu.Margin = new Padding(4, 5, 4, 5);
            txtMaPhieu.MinimumSize = new Size(1, 16);
            txtMaPhieu.Name = "txtMaPhieu";
            txtMaPhieu.Padding = new Padding(5);
            txtMaPhieu.Radius = 20;
            txtMaPhieu.ReadOnly = true;
            txtMaPhieu.ShowText = false;
            txtMaPhieu.Size = new Size(250, 35);
            txtMaPhieu.TabIndex = 9;
            txtMaPhieu.TextAlignment = ContentAlignment.MiddleLeft;
            txtMaPhieu.Watermark = "";
            // 
            // uiLabel1
            // 
            uiLabel1.BackColor = Color.Transparent;
            uiLabel1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            uiLabel1.ForeColor = Color.White;
            uiLabel1.Location = new Point(20, 30);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(113, 30);
            uiLabel1.TabIndex = 10;
            uiLabel1.Text = "Mã Phiếu:";
            uiLabel1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiSymbolButtonThoat
            // 
            uiSymbolButtonThoat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            uiSymbolButtonThoat.FillColor = Color.FromArgb(230, 80, 80);
            uiSymbolButtonThoat.Font = new Font("Segoe UI", 12F);
            uiSymbolButtonThoat.Location = new Point(1140, 35);
            uiSymbolButtonThoat.MinimumSize = new Size(1, 1);
            uiSymbolButtonThoat.Name = "uiSymbolButtonThoat";
            uiSymbolButtonThoat.Radius = 10;
            uiSymbolButtonThoat.Size = new Size(40, 30);
            uiSymbolButtonThoat.Symbol = 61453;
            uiSymbolButtonThoat.TabIndex = 2;
            uiSymbolButtonThoat.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // frmTaoPhieuNhap
            // 
            AllowShowTitle = false;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(30, 30, 35);
            ClientSize = new Size(1200, 750);
            Controls.Add(pnlPhai);
            Controls.Add(pnlTrai);
            Controls.Add(uiSymbolButtonThoat);
            Controls.Add(lblTitle);
            Name = "frmTaoPhieuNhap";
            Padding = new Padding(0);
            RectColor = Color.FromArgb(30, 30, 35);
            ShowTitle = false;
            Text = "Tạo Phiếu Nhập";
            ZoomScaleRect = new Rectangle(19, 19, 1200, 750);
            pnlTrai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            pnlPhai.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Sunny.UI.UILabel lblTitle;
        private Sunny.UI.UIPanel pnlTrai;
        private Sunny.UI.UIPanel pnlPhai;
        private Sunny.UI.UISymbolButton uiSymbolButtonThoat;
        private Sunny.UI.UIButton btnThemSP;
        private Sunny.UI.UIComboBox cbSanPham;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UIDataGridView dgvChiTiet;
        private DataGridViewTextBoxColumn colMaSP;
        private DataGridViewTextBoxColumn colTenSP;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colDonGiaNhap;
        private DataGridViewTextBoxColumn colThanhTien;
        private Sunny.UI.UIButton btnLuuPhieu;
        private Sunny.UI.UILabel lblTongTien;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UIComboBox cbNhaCungCap;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UITextBox txtNhanVien;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel lblNgayBan;
        private Sunny.UI.UITextBox txtMaPhieu;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UITextBox txtNgayNhap;
        private DateTimePicker dpNgayNhap;
    }
}