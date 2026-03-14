using System.Drawing;
using System.Windows.Forms;

namespace QLBanHang.Forms
{
    partial class frmChiTietHoaDon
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
            pnlMain = new Sunny.UI.UIPanel();
            lblKhuyenMai = new Sunny.UI.UILabel();
            lblHTTT = new Sunny.UI.UILabel();
            lblNgayBan = new Sunny.UI.UILabel();
            lblNhanVien = new Sunny.UI.UILabel();
            lblKhachHang = new Sunny.UI.UILabel();
            lblMaHD = new Sunny.UI.UILabel();
            uiLabel1 = new Sunny.UI.UILabel();
            dgvChiTiet = new Sunny.UI.UIDataGridView();
            colMaSP = new DataGridViewTextBoxColumn();
            colTenSP = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            uiSymbolButtonThuNho = new Sunny.UI.UISymbolButton();
            uiSymbolButtonThoat = new Sunny.UI.UISymbolButton();
            lblVND3 = new Sunny.UI.UILabel();
            lblVND2 = new Sunny.UI.UILabel();
            lblVND1 = new Sunny.UI.UILabel();
            lblThanhTien = new Sunny.UI.UILabel();
            lblTruKhuyenMai = new Sunny.UI.UILabel();
            lblGiaGiam = new Sunny.UI.UILabel();
            btnXoaHoaDon = new Sunny.UI.UIButton();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(12, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(876, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "CHI TIẾT HÓA ĐƠN";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMain
            // 
            pnlMain.Controls.Add(lblKhuyenMai);
            pnlMain.Controls.Add(lblHTTT);
            pnlMain.Controls.Add(lblNgayBan);
            pnlMain.Controls.Add(lblNhanVien);
            pnlMain.Controls.Add(lblKhachHang);
            pnlMain.Controls.Add(lblMaHD);
            pnlMain.Controls.Add(uiLabel1);
            pnlMain.FillColor = Color.White;
            pnlMain.Font = new Font("Microsoft Sans Serif", 12F);
            pnlMain.Location = new Point(40, 70);
            pnlMain.Margin = new Padding(4, 5, 4, 5);
            pnlMain.MinimumSize = new Size(1, 1);
            pnlMain.Name = "pnlMain";
            pnlMain.Radius = 20;
            pnlMain.RectColor = Color.White;
            pnlMain.Size = new Size(820, 200);
            pnlMain.TabIndex = 1;
            pnlMain.Text = null;
            pnlMain.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblKhuyenMai
            // 
            lblKhuyenMai.BackColor = SystemColors.Control;
            lblKhuyenMai.Font = new Font("Segoe UI", 11F);
            lblKhuyenMai.ForeColor = Color.FromArgb(48, 48, 48);
            lblKhuyenMai.Location = new Point(450, 140);
            lblKhuyenMai.Name = "lblKhuyenMai";
            lblKhuyenMai.Padding = new Padding(10, 0, 0, 0);
            lblKhuyenMai.Size = new Size(350, 30);
            lblKhuyenMai.TabIndex = 6;
            lblKhuyenMai.Text = "Khuyến mãi:";
            lblKhuyenMai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblHTTT
            // 
            lblHTTT.BackColor = SystemColors.Control;
            lblHTTT.Font = new Font("Segoe UI", 11F);
            lblHTTT.ForeColor = Color.FromArgb(48, 48, 48);
            lblHTTT.Location = new Point(450, 100);
            lblHTTT.Name = "lblHTTT";
            lblHTTT.Padding = new Padding(10, 0, 0, 0);
            lblHTTT.Size = new Size(350, 30);
            lblHTTT.TabIndex = 5;
            lblHTTT.Text = "Thanh toán:";
            lblHTTT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNgayBan
            // 
            lblNgayBan.BackColor = SystemColors.Control;
            lblNgayBan.Font = new Font("Segoe UI", 11F);
            lblNgayBan.ForeColor = Color.FromArgb(48, 48, 48);
            lblNgayBan.Location = new Point(450, 60);
            lblNgayBan.Name = "lblNgayBan";
            lblNgayBan.Padding = new Padding(10, 0, 0, 0);
            lblNgayBan.Size = new Size(350, 30);
            lblNgayBan.TabIndex = 4;
            lblNgayBan.Text = "Ngày bán:";
            lblNgayBan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNhanVien
            // 
            lblNhanVien.BackColor = SystemColors.Control;
            lblNhanVien.Font = new Font("Segoe UI", 11F);
            lblNhanVien.ForeColor = Color.FromArgb(48, 48, 48);
            lblNhanVien.Location = new Point(30, 140);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Padding = new Padding(10, 0, 0, 0);
            lblNhanVien.Size = new Size(350, 30);
            lblNhanVien.TabIndex = 3;
            lblNhanVien.Text = "Nhân viên:";
            lblNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblKhachHang
            // 
            lblKhachHang.BackColor = SystemColors.Control;
            lblKhachHang.Font = new Font("Segoe UI", 11F);
            lblKhachHang.ForeColor = Color.FromArgb(48, 48, 48);
            lblKhachHang.Location = new Point(30, 100);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Padding = new Padding(10, 0, 0, 0);
            lblKhachHang.Size = new Size(350, 30);
            lblKhachHang.TabIndex = 2;
            lblKhachHang.Text = "Khách hàng:";
            lblKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblMaHD
            // 
            lblMaHD.BackColor = SystemColors.Control;
            lblMaHD.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblMaHD.ForeColor = Color.FromArgb(48, 48, 48);
            lblMaHD.Location = new Point(30, 60);
            lblMaHD.Name = "lblMaHD";
            lblMaHD.Padding = new Padding(10, 0, 0, 0);
            lblMaHD.Size = new Size(350, 30);
            lblMaHD.TabIndex = 1;
            lblMaHD.Text = "Mã hóa đơn: ";
            lblMaHD.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // uiLabel1
            // 
            uiLabel1.BackColor = Color.Transparent;
            uiLabel1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            uiLabel1.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel1.Location = new Point(0, 15);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(820, 30);
            uiLabel1.TabIndex = 0;
            uiLabel1.Text = "THÔNG TIN CHUNG";
            uiLabel1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvChiTiet
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 243, 255);
            dgvChiTiet.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvChiTiet.BackgroundColor = Color.White;
            dgvChiTiet.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dgvChiTiet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvChiTiet.ColumnHeadersHeight = 35;
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colMaSP, colTenSP, colDonGia, colSoLuong, colThanhTien });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 11F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvChiTiet.DefaultCellStyle = dataGridViewCellStyle3;
            dgvChiTiet.EnableHeadersVisualStyles = false;
            dgvChiTiet.Font = new Font("Microsoft Sans Serif", 12F);
            dgvChiTiet.GridColor = Color.FromArgb(80, 160, 255);
            dgvChiTiet.Location = new Point(40, 290);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 12F);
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
            dgvChiTiet.RowTemplate.Height = 45;
            dgvChiTiet.SelectedIndex = -1;
            dgvChiTiet.Size = new Size(820, 250);
            dgvChiTiet.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvChiTiet.TabIndex = 2;
            // 
            // colMaSP
            // 
            colMaSP.HeaderText = "MÃ SP";
            colMaSP.MinimumWidth = 6;
            colMaSP.Name = "colMaSP";
            colMaSP.ReadOnly = true;
            colMaSP.Width = 125;
            // 
            // colTenSP
            // 
            colTenSP.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTenSP.HeaderText = "TÊN SẢN PHẨM";
            colTenSP.MinimumWidth = 6;
            colTenSP.Name = "colTenSP";
            colTenSP.ReadOnly = true;
            // 
            // colDonGia
            // 
            colDonGia.HeaderText = "ĐƠN GIÁ";
            colDonGia.MinimumWidth = 6;
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            colDonGia.Width = 150;
            // 
            // colSoLuong
            // 
            colSoLuong.HeaderText = "SL";
            colSoLuong.MinimumWidth = 6;
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;
            colSoLuong.Width = 80;
            // 
            // colThanhTien
            // 
            colThanhTien.HeaderText = "THÀNH TIỀN";
            colThanhTien.MinimumWidth = 6;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            colThanhTien.Width = 150;
            // 
            // uiSymbolButtonThuNho
            // 
            uiSymbolButtonThuNho.FillColor = Color.Transparent;
            uiSymbolButtonThuNho.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThuNho.Location = new Point(816, 12);
            uiSymbolButtonThuNho.MinimumSize = new Size(1, 1);
            uiSymbolButtonThuNho.Name = "uiSymbolButtonThuNho";
            uiSymbolButtonThuNho.RectColor = Color.Transparent;
            uiSymbolButtonThuNho.Size = new Size(33, 31);
            uiSymbolButtonThuNho.Symbol = 61544;
            uiSymbolButtonThuNho.TabIndex = 14;
            uiSymbolButtonThuNho.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThuNho.Click += uiSymbolButtonThuNho_Click;
            // 
            // uiSymbolButtonThoat
            // 
            uiSymbolButtonThoat.FillColor = Color.Transparent;
            uiSymbolButtonThoat.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThoat.Location = new Point(855, 12);
            uiSymbolButtonThoat.MinimumSize = new Size(1, 1);
            uiSymbolButtonThoat.Name = "uiSymbolButtonThoat";
            uiSymbolButtonThoat.RectColor = Color.Transparent;
            uiSymbolButtonThoat.Size = new Size(33, 31);
            uiSymbolButtonThoat.Symbol = 61453;
            uiSymbolButtonThoat.TabIndex = 13;
            uiSymbolButtonThoat.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThoat.Click += uiSymbolButtonThoat_Click;
            // 
            // lblVND3
            // 
            lblVND3.BackColor = Color.Transparent;
            lblVND3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblVND3.ForeColor = Color.White;
            lblVND3.Location = new Point(736, 621);
            lblVND3.Name = "lblVND3";
            lblVND3.Size = new Size(125, 29);
            lblVND3.TabIndex = 41;
            lblVND3.Text = "00 VND";
            lblVND3.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVND2
            // 
            lblVND2.BackColor = Color.Transparent;
            lblVND2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblVND2.ForeColor = Color.White;
            lblVND2.Location = new Point(736, 592);
            lblVND2.Name = "lblVND2";
            lblVND2.Size = new Size(125, 29);
            lblVND2.TabIndex = 40;
            lblVND2.Text = "00 VND";
            lblVND2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVND1
            // 
            lblVND1.BackColor = Color.Transparent;
            lblVND1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblVND1.ForeColor = Color.White;
            lblVND1.Location = new Point(736, 563);
            lblVND1.Name = "lblVND1";
            lblVND1.Size = new Size(125, 29);
            lblVND1.TabIndex = 39;
            lblVND1.Text = "- 00 VND";
            lblVND1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblThanhTien
            // 
            lblThanhTien.BackColor = Color.Transparent;
            lblThanhTien.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblThanhTien.ForeColor = Color.White;
            lblThanhTien.Location = new Point(446, 621);
            lblThanhTien.Name = "lblThanhTien";
            lblThanhTien.Size = new Size(150, 29);
            lblThanhTien.TabIndex = 38;
            lblThanhTien.Text = "TỔNG TIỀN:";
            // 
            // lblTruKhuyenMai
            // 
            lblTruKhuyenMai.BackColor = Color.Transparent;
            lblTruKhuyenMai.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTruKhuyenMai.ForeColor = Color.White;
            lblTruKhuyenMai.Location = new Point(446, 592);
            lblTruKhuyenMai.Name = "lblTruKhuyenMai";
            lblTruKhuyenMai.Size = new Size(269, 29);
            lblTruKhuyenMai.TabIndex = 37;
            lblTruKhuyenMai.Text = "GIÁ ĐÃ TRỪ KHUYẾN MÃI:";
            // 
            // lblGiaGiam
            // 
            lblGiaGiam.BackColor = Color.Transparent;
            lblGiaGiam.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblGiaGiam.ForeColor = Color.White;
            lblGiaGiam.Location = new Point(446, 563);
            lblGiaGiam.Name = "lblGiaGiam";
            lblGiaGiam.Size = new Size(125, 29);
            lblGiaGiam.TabIndex = 36;
            lblGiaGiam.Text = "GIÁ GIẢM:";
            // 
            // btnXoaHoaDon
            // 
            btnXoaHoaDon.BackColor = Color.Transparent;
            btnXoaHoaDon.FillColor = Color.White;
            btnXoaHoaDon.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnXoaHoaDon.ForeColor = Color.Red;
            btnXoaHoaDon.Location = new Point(70, 592);
            btnXoaHoaDon.MinimumSize = new Size(1, 1);
            btnXoaHoaDon.Name = "btnXoaHoaDon";
            btnXoaHoaDon.Radius = 20;
            btnXoaHoaDon.RectColor = Color.FromArgb(255, 150, 170);
            btnXoaHoaDon.Size = new Size(200, 45);
            btnXoaHoaDon.TabIndex = 47;
            btnXoaHoaDon.Text = "XÓA HÓA ĐƠN";
            btnXoaHoaDon.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnXoaHoaDon.Click += btnXoaHoaDon_Click;
            // 
            // frmChiTietHoaDon
            // 
            AllowShowTitle = false;
            BackColor = Color.Pink;
            ClientSize = new Size(900, 678);
            Controls.Add(btnXoaHoaDon);
            Controls.Add(lblVND3);
            Controls.Add(lblVND2);
            Controls.Add(lblVND1);
            Controls.Add(lblThanhTien);
            Controls.Add(lblTruKhuyenMai);
            Controls.Add(lblGiaGiam);
            Controls.Add(uiSymbolButtonThuNho);
            Controls.Add(uiSymbolButtonThoat);
            Controls.Add(dgvChiTiet);
            Controls.Add(pnlMain);
            Controls.Add(lblTitle);
            Name = "frmChiTietHoaDon";
            Padding = new Padding(0);
            RectColor = Color.FromArgb(45, 45, 60);
            ShowTitle = false;
            Text = "Chi Tiết Hóa Đơn";
            TitleColor = Color.FromArgb(255, 150, 170);
            ZoomScaleRect = new Rectangle(19, 19, 900, 690);
            pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ResumeLayout(false);
        }

        private Sunny.UI.UILabel lblTitle;
        private Sunny.UI.UIPanel pnlMain;
        private Sunny.UI.UILabel lblKhuyenMai;
        private Sunny.UI.UILabel lblHTTT;
        private Sunny.UI.UILabel lblNgayBan;
        private Sunny.UI.UILabel lblNhanVien;
        private Sunny.UI.UILabel lblKhachHang;
        private Sunny.UI.UILabel lblMaHD;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIDataGridView dgvChiTiet;
        private DataGridViewTextBoxColumn colMaSP;
        private DataGridViewTextBoxColumn colTenSP;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colThanhTien;
        private Sunny.UI.UISymbolButton uiSymbolButtonThuNho;
        private Sunny.UI.UISymbolButton uiSymbolButtonThoat;
        private Sunny.UI.UILabel lblVND3;
        private Sunny.UI.UILabel lblVND2;
        private Sunny.UI.UILabel lblVND1;
        private Sunny.UI.UILabel lblThanhTien;
        private Sunny.UI.UILabel lblTruKhuyenMai;
        private Sunny.UI.UILabel lblGiaGiam;
        private Sunny.UI.UIButton btnXoaHoaDon;
    }
}