using System.Drawing;
using System.Windows.Forms;
using System;

namespace QLBanHang.Forms
{
    partial class frmTaoHoaDon
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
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
            dgvChiTiet = new Sunny.UI.UIDataGridView();
            colMaSP = new DataGridViewTextBoxColumn();
            colTenSP = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            pnlMain = new Sunny.UI.UIPanel();
            btnThanhToan = new Sunny.UI.UIButton();
            btnXoaHoaDon = new Sunny.UI.UIButton();
            txtSoHoaDon = new Sunny.UI.UITextBox();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel1 = new Sunny.UI.UILabel();
            btnThemHD = new Sunny.UI.UIButton();
            txtSoLuong = new Sunny.UI.UITextBox();
            lblSoLuong = new Sunny.UI.UILabel();
            txtDonGia = new Sunny.UI.UITextBox();
            lblDonGia = new Sunny.UI.UILabel();
            cbSanPham = new Sunny.UI.UIComboBox();
            lblSanPham = new Sunny.UI.UILabel();
            cbKhuyenMai = new Sunny.UI.UIComboBox();
            lblKhuyenMai = new Sunny.UI.UILabel();
            cbHTTT = new Sunny.UI.UIComboBox();
            lblHTTT = new Sunny.UI.UILabel();
            pnlNgayBanWrapper = new Sunny.UI.UIPanel();
            dpNgayBan = new DateTimePicker();
            lblNgayBan = new Sunny.UI.UILabel();
            cbNhanVien = new Sunny.UI.UIComboBox();
            lblNhanVien = new Sunny.UI.UILabel();
            cbKhachHang = new Sunny.UI.UIComboBox();
            lblKhachHang = new Sunny.UI.UILabel();
            uiSymbolButtonThuNho = new Sunny.UI.UISymbolButton();
            uiSymbolButtonThoat = new Sunny.UI.UISymbolButton();
            lblGiaGiam = new Sunny.UI.UILabel();
            lblTruKhuyenMai = new Sunny.UI.UILabel();
            lblThanhTien = new Sunny.UI.UILabel();
            lblVND1 = new Sunny.UI.UILabel();
            lblVND2 = new Sunny.UI.UILabel();
            lblVND3 = new Sunny.UI.UILabel();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            pnlMain.SuspendLayout();
            pnlNgayBanWrapper.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(-1, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(999, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HÓA ĐƠN BÁN HÀNG";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvChiTiet
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 243, 255);
            dgvChiTiet.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvChiTiet.BackgroundColor = Color.White;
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
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colMaSP, colTenSP, colDonGia, colSoLuong, colThanhTien });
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
            dgvChiTiet.Location = new Point(40, 478);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.RectColor = Color.White;
            dgvChiTiet.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvChiTiet.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvChiTiet.RowHeadersWidth = 51;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvChiTiet.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvChiTiet.SelectedIndex = -1;
            dgvChiTiet.Size = new Size(920, 214);
            dgvChiTiet.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvChiTiet.TabIndex = 18;
            // 
            // colMaSP
            // 
            colMaSP.HeaderText = "MÃ SP";
            colMaSP.MinimumWidth = 6;
            colMaSP.Name = "colMaSP";
            colMaSP.Width = 125;
            // 
            // colTenSP
            // 
            colTenSP.HeaderText = "TÊN SẢN PHẨM";
            colTenSP.MinimumWidth = 6;
            colTenSP.Name = "colTenSP";
            colTenSP.Width = 125;
            // 
            // colDonGia
            // 
            colDonGia.HeaderText = "ĐƠN GIÁ";
            colDonGia.MinimumWidth = 6;
            colDonGia.Name = "colDonGia";
            colDonGia.Width = 125;
            // 
            // colSoLuong
            // 
            colSoLuong.HeaderText = "SL";
            colSoLuong.MinimumWidth = 6;
            colSoLuong.Name = "colSoLuong";
            colSoLuong.Width = 125;
            // 
            // colThanhTien
            // 
            colThanhTien.HeaderText = "THÀNH TIỀN";
            colThanhTien.MinimumWidth = 6;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.Width = 125;
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(btnThanhToan);
            pnlMain.Controls.Add(btnXoaHoaDon);
            pnlMain.Controls.Add(txtSoHoaDon);
            pnlMain.Controls.Add(uiLabel2);
            pnlMain.Controls.Add(uiLabel1);
            pnlMain.Controls.Add(btnThemHD);
            pnlMain.Controls.Add(txtSoLuong);
            pnlMain.Controls.Add(lblSoLuong);
            pnlMain.Controls.Add(txtDonGia);
            pnlMain.Controls.Add(lblDonGia);
            pnlMain.Controls.Add(cbSanPham);
            pnlMain.Controls.Add(lblSanPham);
            pnlMain.Controls.Add(cbKhuyenMai);
            pnlMain.Controls.Add(lblKhuyenMai);
            pnlMain.Controls.Add(cbHTTT);
            pnlMain.Controls.Add(lblHTTT);
            pnlMain.Controls.Add(pnlNgayBanWrapper);
            pnlMain.Controls.Add(lblNgayBan);
            pnlMain.Controls.Add(cbNhanVien);
            pnlMain.Controls.Add(lblNhanVien);
            pnlMain.Controls.Add(cbKhachHang);
            pnlMain.Controls.Add(lblKhachHang);
            pnlMain.FillColor = Color.White;
            pnlMain.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            pnlMain.Location = new Point(40, 59);
            pnlMain.Margin = new Padding(4, 5, 4, 5);
            pnlMain.MinimumSize = new Size(1, 1);
            pnlMain.Name = "pnlMain";
            pnlMain.Radius = 20;
            pnlMain.RectColor = Color.White;
            pnlMain.Size = new Size(920, 407);
            pnlMain.TabIndex = 27;
            pnlMain.Text = null;
            pnlMain.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // btnThanhToan
            // 
            btnThanhToan.BackColor = Color.Transparent;
            btnThanhToan.FillColor = Color.FromArgb(255, 150, 170);
            btnThanhToan.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnThanhToan.Location = new Point(709, 354);
            btnThanhToan.MinimumSize = new Size(1, 1);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Radius = 20;
            btnThanhToan.RectColor = Color.FromArgb(255, 150, 170);
            btnThanhToan.Size = new Size(200, 45);
            btnThanhToan.TabIndex = 47;
            btnThanhToan.Text = "THANH TOÁN";
            btnThanhToan.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // btnXoaHoaDon
            // 
            btnXoaHoaDon.BackColor = Color.Transparent;
            btnXoaHoaDon.FillColor = Color.FromArgb(255, 150, 170);
            btnXoaHoaDon.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnXoaHoaDon.Location = new Point(473, 354);
            btnXoaHoaDon.MinimumSize = new Size(1, 1);
            btnXoaHoaDon.Name = "btnXoaHoaDon";
            btnXoaHoaDon.Radius = 20;
            btnXoaHoaDon.RectColor = Color.FromArgb(255, 150, 170);
            btnXoaHoaDon.Size = new Size(200, 45);
            btnXoaHoaDon.TabIndex = 46;
            btnXoaHoaDon.Text = "XÓA";
            btnXoaHoaDon.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnXoaHoaDon.Click += btnXoaHoaDon_Click;
            // 
            // txtSoHoaDon
            // 
            txtSoHoaDon.BackColor = Color.Transparent;
            txtSoHoaDon.Font = new Font("Segoe UI", 11F);
            txtSoHoaDon.ForeColor = Color.Black;
            txtSoHoaDon.Location = new Point(473, 154);
            txtSoHoaDon.Margin = new Padding(4, 5, 4, 5);
            txtSoHoaDon.MinimumSize = new Size(1, 16);
            txtSoHoaDon.Name = "txtSoHoaDon";
            txtSoHoaDon.Padding = new Padding(5);
            txtSoHoaDon.Radius = 15;
            txtSoHoaDon.RectColor = Color.FromArgb(255, 150, 170);
            txtSoHoaDon.ShowText = false;
            txtSoHoaDon.Size = new Size(200, 35);
            txtSoHoaDon.TabIndex = 43;
            txtSoHoaDon.Text = "0";
            txtSoHoaDon.TextAlignment = ContentAlignment.MiddleLeft;
            txtSoHoaDon.Type = Sunny.UI.UITextBox.UIEditType.Integer;
            txtSoHoaDon.Watermark = "";
            // 
            // uiLabel2
            // 
            uiLabel2.BackColor = Color.Transparent;
            uiLabel2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            uiLabel2.ForeColor = Color.Black;
            uiLabel2.Location = new Point(473, 129);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(115, 25);
            uiLabel2.TabIndex = 45;
            uiLabel2.Text = "Số hóa đơn:";
            // 
            // uiLabel1
            // 
            uiLabel1.BackColor = Color.Transparent;
            uiLabel1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            uiLabel1.ForeColor = Color.Black;
            uiLabel1.Location = new Point(-39, 10);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(997, 40);
            uiLabel1.TabIndex = 44;
            uiLabel1.Text = "THÔNG TIN HÓA ĐƠN";
            uiLabel1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnThemHD
            // 
            btnThemHD.BackColor = Color.Transparent;
            btnThemHD.FillColor = Color.FromArgb(255, 150, 170);
            btnThemHD.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnThemHD.Location = new Point(473, 284);
            btnThemHD.MinimumSize = new Size(1, 1);
            btnThemHD.Name = "btnThemHD";
            btnThemHD.Radius = 20;
            btnThemHD.RectColor = Color.FromArgb(255, 150, 170);
            btnThemHD.Size = new Size(440, 45);
            btnThemHD.TabIndex = 43;
            btnThemHD.Text = "THÊM VÀO HÓA ĐƠN";
            btnThemHD.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnThemHD.Click += btnThemSP_Click;
            // 
            // txtSoLuong
            // 
            txtSoLuong.BackColor = Color.Transparent;
            txtSoLuong.Font = new Font("Segoe UI", 11F);
            txtSoLuong.ForeColor = Color.Black;
            txtSoLuong.Location = new Point(709, 154);
            txtSoLuong.Margin = new Padding(4, 5, 4, 5);
            txtSoLuong.MinimumSize = new Size(1, 16);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Padding = new Padding(5);
            txtSoLuong.Radius = 15;
            txtSoLuong.RectColor = Color.FromArgb(255, 150, 170);
            txtSoLuong.ShowText = false;
            txtSoLuong.Size = new Size(200, 35);
            txtSoLuong.TabIndex = 42;
            txtSoLuong.Text = "0";
            txtSoLuong.TextAlignment = ContentAlignment.MiddleLeft;
            txtSoLuong.Type = Sunny.UI.UITextBox.UIEditType.Integer;
            txtSoLuong.Watermark = "";
            // 
            // lblSoLuong
            // 
            lblSoLuong.BackColor = Color.Transparent;
            lblSoLuong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSoLuong.ForeColor = Color.Black;
            lblSoLuong.Location = new Point(709, 129);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(200, 25);
            lblSoLuong.TabIndex = 41;
            lblSoLuong.Text = "Số lượng:";
            // 
            // txtDonGia
            // 
            txtDonGia.BackColor = Color.Transparent;
            txtDonGia.Font = new Font("Segoe UI", 11F);
            txtDonGia.ForeColor = Color.Black;
            txtDonGia.Location = new Point(473, 231);
            txtDonGia.Margin = new Padding(4, 5, 4, 5);
            txtDonGia.MinimumSize = new Size(1, 16);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Padding = new Padding(5);
            txtDonGia.Radius = 15;
            txtDonGia.ReadOnly = true;
            txtDonGia.RectColor = Color.FromArgb(255, 150, 170);
            txtDonGia.ShowText = false;
            txtDonGia.Size = new Size(200, 35);
            txtDonGia.TabIndex = 40;
            txtDonGia.TextAlignment = ContentAlignment.MiddleLeft;
            txtDonGia.Watermark = "";
            // 
            // lblDonGia
            // 
            lblDonGia.BackColor = Color.Transparent;
            lblDonGia.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDonGia.ForeColor = Color.Black;
            lblDonGia.Location = new Point(473, 199);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(200, 25);
            lblDonGia.TabIndex = 39;
            lblDonGia.Text = "Đơn giá bán (VND):";
            // 
            // cbSanPham
            // 
            cbSanPham.BackColor = Color.Transparent;
            cbSanPham.DataSource = null;
            cbSanPham.FillColor = Color.White;
            cbSanPham.Font = new Font("Segoe UI", 11F);
            cbSanPham.ForeColor = Color.Black;
            cbSanPham.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cbSanPham.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cbSanPham.Location = new Point(473, 84);
            cbSanPham.Margin = new Padding(4, 5, 4, 5);
            cbSanPham.MinimumSize = new Size(63, 0);
            cbSanPham.Name = "cbSanPham";
            cbSanPham.Padding = new Padding(0, 0, 30, 2);
            cbSanPham.Radius = 15;
            cbSanPham.RectColor = Color.FromArgb(255, 150, 170);
            cbSanPham.Size = new Size(440, 35);
            cbSanPham.SymbolSize = 24;
            cbSanPham.TabIndex = 38;
            cbSanPham.TextAlignment = ContentAlignment.MiddleLeft;
            cbSanPham.Watermark = "";
            // 
            // lblSanPham
            // 
            lblSanPham.BackColor = Color.Transparent;
            lblSanPham.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSanPham.ForeColor = Color.Black;
            lblSanPham.Location = new Point(473, 59);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(440, 25);
            lblSanPham.TabIndex = 37;
            lblSanPham.Text = "Sản phẩm:";
            // 
            // cbKhuyenMai
            // 
            cbKhuyenMai.BackColor = Color.Transparent;
            cbKhuyenMai.DataSource = null;
            cbKhuyenMai.FillColor = Color.White;
            cbKhuyenMai.Font = new Font("Segoe UI", 11F);
            cbKhuyenMai.ForeColor = Color.Black;
            cbKhuyenMai.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cbKhuyenMai.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cbKhuyenMai.Location = new Point(7, 364);
            cbKhuyenMai.Margin = new Padding(4, 5, 4, 5);
            cbKhuyenMai.MinimumSize = new Size(63, 0);
            cbKhuyenMai.Name = "cbKhuyenMai";
            cbKhuyenMai.Padding = new Padding(0, 0, 30, 2);
            cbKhuyenMai.Radius = 15;
            cbKhuyenMai.RectColor = Color.FromArgb(255, 150, 170);
            cbKhuyenMai.Size = new Size(400, 35);
            cbKhuyenMai.SymbolSize = 24;
            cbKhuyenMai.TabIndex = 36;
            cbKhuyenMai.TextAlignment = ContentAlignment.MiddleLeft;
            cbKhuyenMai.Watermark = "";
            cbKhuyenMai.SelectedIndexChanged += cbKhuyenMai_SelectedIndexChanged;
            // 
            // lblKhuyenMai
            // 
            lblKhuyenMai.BackColor = Color.Transparent;
            lblKhuyenMai.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKhuyenMai.ForeColor = Color.Black;
            lblKhuyenMai.Location = new Point(7, 339);
            lblKhuyenMai.Name = "lblKhuyenMai";
            lblKhuyenMai.Size = new Size(400, 25);
            lblKhuyenMai.TabIndex = 35;
            lblKhuyenMai.Text = "Chương trình khuyến mãi:";
            // 
            // cbHTTT
            // 
            cbHTTT.BackColor = Color.Transparent;
            cbHTTT.DataSource = null;
            cbHTTT.FillColor = Color.White;
            cbHTTT.Font = new Font("Segoe UI", 11F);
            cbHTTT.ForeColor = Color.Black;
            cbHTTT.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cbHTTT.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cbHTTT.Location = new Point(7, 294);
            cbHTTT.Margin = new Padding(4, 5, 4, 5);
            cbHTTT.MinimumSize = new Size(63, 0);
            cbHTTT.Name = "cbHTTT";
            cbHTTT.Padding = new Padding(0, 0, 30, 2);
            cbHTTT.Radius = 15;
            cbHTTT.RectColor = Color.FromArgb(255, 150, 170);
            cbHTTT.Size = new Size(400, 35);
            cbHTTT.SymbolSize = 24;
            cbHTTT.TabIndex = 34;
            cbHTTT.TextAlignment = ContentAlignment.MiddleLeft;
            cbHTTT.Watermark = "";
            // 
            // lblHTTT
            // 
            lblHTTT.BackColor = Color.Transparent;
            lblHTTT.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHTTT.ForeColor = Color.Black;
            lblHTTT.Location = new Point(7, 269);
            lblHTTT.Name = "lblHTTT";
            lblHTTT.Size = new Size(400, 25);
            lblHTTT.TabIndex = 33;
            lblHTTT.Text = "Hình thức thanh toán:";
            // 
            // pnlNgayBanWrapper
            // 
            pnlNgayBanWrapper.BackColor = Color.Transparent;
            pnlNgayBanWrapper.Controls.Add(dpNgayBan);
            pnlNgayBanWrapper.FillColor = Color.White;
            pnlNgayBanWrapper.Font = new Font("Segoe UI", 12F);
            pnlNgayBanWrapper.Location = new Point(7, 224);
            pnlNgayBanWrapper.Margin = new Padding(4, 5, 4, 5);
            pnlNgayBanWrapper.MinimumSize = new Size(1, 1);
            pnlNgayBanWrapper.Name = "pnlNgayBanWrapper";
            pnlNgayBanWrapper.Radius = 15;
            pnlNgayBanWrapper.RectColor = Color.FromArgb(255, 150, 170);
            pnlNgayBanWrapper.Size = new Size(400, 42);
            pnlNgayBanWrapper.TabIndex = 32;
            pnlNgayBanWrapper.Text = null;
            pnlNgayBanWrapper.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // dpNgayBan
            // 
            dpNgayBan.CustomFormat = "dd/MM/yyyy";
            dpNgayBan.Font = new Font("Segoe UI", 12F);
            dpNgayBan.Format = DateTimePickerFormat.Custom;
            dpNgayBan.Location = new Point(3, 5);
            dpNgayBan.Name = "dpNgayBan";
            dpNgayBan.Size = new Size(394, 34);
            dpNgayBan.TabIndex = 0;
            dpNgayBan.Value = new DateTime(2026, 1, 1, 0, 0, 0, 0);
            // 
            // lblNgayBan
            // 
            lblNgayBan.BackColor = Color.Transparent;
            lblNgayBan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNgayBan.ForeColor = Color.Black;
            lblNgayBan.Location = new Point(7, 199);
            lblNgayBan.Name = "lblNgayBan";
            lblNgayBan.Size = new Size(400, 25);
            lblNgayBan.TabIndex = 31;
            lblNgayBan.Text = "Ngày bán:";
            // 
            // cbNhanVien
            // 
            cbNhanVien.BackColor = Color.Transparent;
            cbNhanVien.DataSource = null;
            cbNhanVien.FillColor = Color.White;
            cbNhanVien.Font = new Font("Segoe UI", 11F);
            cbNhanVien.ForeColor = Color.Black;
            cbNhanVien.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cbNhanVien.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cbNhanVien.Location = new Point(7, 154);
            cbNhanVien.Margin = new Padding(4, 5, 4, 5);
            cbNhanVien.MinimumSize = new Size(63, 0);
            cbNhanVien.Name = "cbNhanVien";
            cbNhanVien.Padding = new Padding(0, 0, 30, 2);
            cbNhanVien.Radius = 15;
            cbNhanVien.RectColor = Color.FromArgb(255, 150, 170);
            cbNhanVien.Size = new Size(400, 35);
            cbNhanVien.SymbolSize = 24;
            cbNhanVien.TabIndex = 30;
            cbNhanVien.TextAlignment = ContentAlignment.MiddleLeft;
            cbNhanVien.Watermark = "";
            // 
            // lblNhanVien
            // 
            lblNhanVien.BackColor = Color.Transparent;
            lblNhanVien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblNhanVien.ForeColor = Color.Black;
            lblNhanVien.Location = new Point(7, 129);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(400, 25);
            lblNhanVien.TabIndex = 29;
            lblNhanVien.Text = "Nhân viên lập:";
            // 
            // cbKhachHang
            // 
            cbKhachHang.BackColor = Color.Transparent;
            cbKhachHang.DataSource = null;
            cbKhachHang.FillColor = Color.White;
            cbKhachHang.Font = new Font("Segoe UI", 11F);
            cbKhachHang.ForeColor = Color.Black;
            cbKhachHang.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cbKhachHang.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cbKhachHang.Location = new Point(7, 84);
            cbKhachHang.Margin = new Padding(4, 5, 4, 5);
            cbKhachHang.MinimumSize = new Size(63, 0);
            cbKhachHang.Name = "cbKhachHang";
            cbKhachHang.Padding = new Padding(0, 0, 30, 2);
            cbKhachHang.Radius = 15;
            cbKhachHang.RectColor = Color.FromArgb(255, 150, 170);
            cbKhachHang.Size = new Size(400, 35);
            cbKhachHang.SymbolSize = 24;
            cbKhachHang.TabIndex = 28;
            cbKhachHang.TextAlignment = ContentAlignment.MiddleLeft;
            cbKhachHang.Watermark = "";
            cbKhachHang.SelectedIndexChanged += cbKhachHang_SelectedIndexChanged;
            cbKhachHang.Leave += cbKhachHang_Leave;
            // 
            // lblKhachHang
            // 
            lblKhachHang.BackColor = Color.Transparent;
            lblKhachHang.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblKhachHang.ForeColor = Color.Black;
            lblKhachHang.Location = new Point(7, 59);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(400, 25);
            lblKhachHang.TabIndex = 27;
            lblKhachHang.Text = "Khách hàng:";
            // 
            // uiSymbolButtonThuNho
            // 
            uiSymbolButtonThuNho.FillColor = Color.Transparent;
            uiSymbolButtonThuNho.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThuNho.Location = new Point(916, 9);
            uiSymbolButtonThuNho.MinimumSize = new Size(1, 1);
            uiSymbolButtonThuNho.Name = "uiSymbolButtonThuNho";
            uiSymbolButtonThuNho.RectColor = Color.Transparent;
            uiSymbolButtonThuNho.Size = new Size(33, 31);
            uiSymbolButtonThuNho.Symbol = 61544;
            uiSymbolButtonThuNho.TabIndex = 29;
            uiSymbolButtonThuNho.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThuNho.Click += uiSymbolButtonThuNho_Click;
            // 
            // uiSymbolButtonThoat
            // 
            uiSymbolButtonThoat.FillColor = Color.Transparent;
            uiSymbolButtonThoat.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThoat.Location = new Point(955, 9);
            uiSymbolButtonThoat.MinimumSize = new Size(1, 1);
            uiSymbolButtonThoat.Name = "uiSymbolButtonThoat";
            uiSymbolButtonThoat.RectColor = Color.Transparent;
            uiSymbolButtonThoat.Size = new Size(33, 31);
            uiSymbolButtonThoat.Symbol = 61453;
            uiSymbolButtonThoat.TabIndex = 28;
            uiSymbolButtonThoat.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThoat.Click += uiSymbolButtonThoat_Click;
            // 
            // lblGiaGiam
            // 
            lblGiaGiam.BackColor = Color.Transparent;
            lblGiaGiam.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblGiaGiam.ForeColor = Color.White;
            lblGiaGiam.Location = new Point(534, 702);
            lblGiaGiam.Name = "lblGiaGiam";
            lblGiaGiam.Size = new Size(125, 29);
            lblGiaGiam.TabIndex = 30;
            lblGiaGiam.Text = "GIÁ GIẢM:";
            // 
            // lblTruKhuyenMai
            // 
            lblTruKhuyenMai.BackColor = Color.Transparent;
            lblTruKhuyenMai.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTruKhuyenMai.ForeColor = Color.White;
            lblTruKhuyenMai.Location = new Point(534, 731);
            lblTruKhuyenMai.Name = "lblTruKhuyenMai";
            lblTruKhuyenMai.Size = new Size(269, 29);
            lblTruKhuyenMai.TabIndex = 31;
            lblTruKhuyenMai.Text = "GIÁ ĐÃ TRỪ KHUYẾN MÃI:";
            // 
            // lblThanhTien
            // 
            lblThanhTien.BackColor = Color.Transparent;
            lblThanhTien.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblThanhTien.ForeColor = Color.White;
            lblThanhTien.Location = new Point(534, 760);
            lblThanhTien.Name = "lblThanhTien";
            lblThanhTien.Size = new Size(150, 29);
            lblThanhTien.TabIndex = 32;
            lblThanhTien.Text = "THÀNH TIỀN:";
            // 
            // lblVND1
            // 
            lblVND1.BackColor = Color.Transparent;
            lblVND1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblVND1.ForeColor = Color.White;
            lblVND1.Location = new Point(824, 702);
            lblVND1.Name = "lblVND1";
            lblVND1.Size = new Size(125, 29);
            lblVND1.TabIndex = 33;
            lblVND1.Text = "- 00 VND";
            lblVND1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVND2
            // 
            lblVND2.BackColor = Color.Transparent;
            lblVND2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblVND2.ForeColor = Color.White;
            lblVND2.Location = new Point(824, 731);
            lblVND2.Name = "lblVND2";
            lblVND2.Size = new Size(125, 29);
            lblVND2.TabIndex = 34;
            lblVND2.Text = "00 VND";
            lblVND2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVND3
            // 
            lblVND3.BackColor = Color.Transparent;
            lblVND3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblVND3.ForeColor = Color.White;
            lblVND3.Location = new Point(824, 760);
            lblVND3.Name = "lblVND3";
            lblVND3.Size = new Size(125, 29);
            lblVND3.TabIndex = 35;
            lblVND3.Text = "00 VND";
            lblVND3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // frmTaoHoaDon
            // 
            AllowShowTitle = false;
            BackColor = Color.Pink;
            ClientSize = new Size(1000, 800);
            Controls.Add(lblVND3);
            Controls.Add(lblVND2);
            Controls.Add(lblVND1);
            Controls.Add(lblThanhTien);
            Controls.Add(lblTruKhuyenMai);
            Controls.Add(lblGiaGiam);
            Controls.Add(uiSymbolButtonThuNho);
            Controls.Add(uiSymbolButtonThoat);
            Controls.Add(pnlMain);
            Controls.Add(dgvChiTiet);
            Controls.Add(lblTitle);
            Name = "frmTaoHoaDon";
            Padding = new Padding(0);
            RectColor = Color.FromArgb(45, 45, 60);
            ShowTitle = false;
            Text = "HÓA ĐƠN";
            TitleColor = Color.FromArgb(255, 150, 170);
            ZoomScaleRect = new Rectangle(19, 19, 1000, 800);
            Load += frmTaoHoaDon_Load;
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            pnlMain.ResumeLayout(false);
            pnlNgayBanWrapper.ResumeLayout(false);
            ResumeLayout(false);

        }

        private Sunny.UI.UILabel lblTitle;
        private Sunny.UI.UIDataGridView dgvChiTiet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenSP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private Sunny.UI.UIPanel pnlMain;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIButton btnThemHD;
        private Sunny.UI.UITextBox txtSoLuong;
        private Sunny.UI.UILabel lblSoLuong;
        private Sunny.UI.UITextBox txtDonGia;
        private Sunny.UI.UILabel lblDonGia;
        private Sunny.UI.UIComboBox cbSanPham;
        private Sunny.UI.UILabel lblSanPham;
        private Sunny.UI.UIComboBox cbKhuyenMai;
        private Sunny.UI.UILabel lblKhuyenMai;
        private Sunny.UI.UIComboBox cbHTTT;
        private Sunny.UI.UILabel lblHTTT;
        private Sunny.UI.UIPanel pnlNgayBanWrapper;
        private System.Windows.Forms.DateTimePicker dpNgayBan;
        private Sunny.UI.UILabel lblNgayBan;
        private Sunny.UI.UIComboBox cbNhanVien;
        private Sunny.UI.UILabel lblNhanVien;
        private Sunny.UI.UIComboBox cbKhachHang;
        private Sunny.UI.UILabel lblKhachHang;
        private Sunny.UI.UISymbolButton uiSymbolButtonThuNho;
        private Sunny.UI.UISymbolButton uiSymbolButtonThoat;
        private Sunny.UI.UITextBox txtSoHoaDon;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UIButton btnThanhToan;
        private Sunny.UI.UIButton btnXoaHoaDon;
        private Sunny.UI.UILabel lblGiaGiam;
        private Sunny.UI.UILabel lblTruKhuyenMai;
        private Sunny.UI.UILabel lblThanhTien;
        private Sunny.UI.UILabel lblVND1;
        private Sunny.UI.UILabel lblVND2;
        private Sunny.UI.UILabel lblVND3;
    }
}