using System.Drawing;
using System.Windows.Forms;

namespace QLBanHang.UserControls
{
    partial class UC_DonHang
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            lblTitle = new Sunny.UI.UILabel();
            lblTongDon = new Sunny.UI.UILabel();
            lblTongDoanhThu = new Sunny.UI.UILabel();
            cbTimKiem = new Sunny.UI.UIComboBox();
            txtTimKiem = new Sunny.UI.UITextBox();
            btnTao = new Sunny.UI.UISymbolButton();
            btnXoa = new Sunny.UI.UISymbolButton();
            btnNhapExcel = new Sunny.UI.UISymbolButton();
            btnXuatExcel = new Sunny.UI.UISymbolButton();
            panelContainer = new Sunny.UI.UIPanel();
            dgvHoaDon = new Sunny.UI.UIDataGridView();
            colSTT = new DataGridViewTextBoxColumn();
            colMaHD = new DataGridViewTextBoxColumn();
            colKhachHang = new DataGridViewTextBoxColumn();
            colDienThoai = new DataGridViewTextBoxColumn();
            colNhanVien = new DataGridViewTextBoxColumn();
            colNgayBan = new DataGridViewTextBoxColumn();
            colHinhThuc = new DataGridViewTextBoxColumn();
            colTongTien = new DataGridViewTextBoxColumn();
            colXemChiTiet = new DataGridViewLinkColumn();
            panelContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(323, 50);
            lblTitle.TabIndex = 10;
            lblTitle.Text = "\U0001f6d2 ĐƠN HÀNG";
            // 
            // lblTongDon
            // 
            lblTongDon.BackColor = Color.Transparent;
            lblTongDon.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongDon.ForeColor = Color.FromArgb(255, 170, 190);
            lblTongDon.Location = new Point(25, 80);
            lblTongDon.Name = "lblTongDon";
            lblTongDon.Size = new Size(180, 30);
            lblTongDon.TabIndex = 9;
            lblTongDon.Text = "Tổng số đơn: 0";
            // 
            // lblTongDoanhThu
            // 
            lblTongDoanhThu.BackColor = Color.Transparent;
            lblTongDoanhThu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongDoanhThu.ForeColor = Color.LimeGreen;
            lblTongDoanhThu.Location = new Point(200, 80);
            lblTongDoanhThu.Name = "lblTongDoanhThu";
            lblTongDoanhThu.Size = new Size(300, 30);
            lblTongDoanhThu.TabIndex = 8;
            lblTongDoanhThu.Text = "Doanh thu: 0 đ";
            // 
            // cbTimKiem
            // 
            cbTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cbTimKiem.BackColor = Color.Transparent;
            cbTimKiem.DataSource = null;
            cbTimKiem.FillColor = Color.White;
            cbTimKiem.Font = new Font("Segoe UI", 12F);
            cbTimKiem.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cbTimKiem.Items.AddRange(new object[] { "Tất cả", "Mã Hóa Đơn", "Tên Khách Hàng", "Điện Thoại", "Thu Ngân", "Ngày Bán", "Thanh Toán", "Tổng Tiền" });
            cbTimKiem.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cbTimKiem.Location = new Point(20, 125);
            cbTimKiem.Margin = new Padding(4, 5, 4, 5);
            cbTimKiem.MinimumSize = new Size(63, 0);
            cbTimKiem.Name = "cbTimKiem";
            cbTimKiem.Padding = new Padding(0, 0, 30, 2);
            cbTimKiem.Radius = 15;
            cbTimKiem.Size = new Size(160, 40);
            cbTimKiem.SymbolSize = 24;
            cbTimKiem.TabIndex = 7;
            cbTimKiem.Text = "Tên Khách Hàng";
            cbTimKiem.TextAlignment = ContentAlignment.MiddleLeft;
            cbTimKiem.Watermark = "";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.BackColor = Color.Transparent;
            txtTimKiem.Font = new Font("Segoe UI", 12F);
            txtTimKiem.Location = new Point(190, 125);
            txtTimKiem.Margin = new Padding(4, 5, 4, 5);
            txtTimKiem.MinimumSize = new Size(1, 16);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Padding = new Padding(5);
            txtTimKiem.Radius = 20;
            txtTimKiem.ShowText = false;
            txtTimKiem.Size = new Size(335, 40);
            txtTimKiem.Symbol = 61442;
            txtTimKiem.TabIndex = 6;
            txtTimKiem.TextAlignment = ContentAlignment.MiddleLeft;
            txtTimKiem.Watermark = "Tìm kiếm (F3)...";
            // 
            // btnTao
            // 
            btnTao.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTao.BackColor = Color.Transparent;
            btnTao.FillColor = Color.FromArgb(255, 170, 190);
            btnTao.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnTao.ForeColor = Color.Black;
            btnTao.Location = new Point(1050, 125);
            btnTao.MinimumSize = new Size(1, 1);
            btnTao.Name = "btnTao";
            btnTao.Radius = 15;
            btnTao.Size = new Size(160, 40);
            btnTao.Symbol = 61543;
            btnTao.SymbolColor = Color.Black;
            btnTao.TabIndex = 1;
            btnTao.Text = "TẠO MỚI (F2)";
            btnTao.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXoa.BackColor = Color.Transparent;
            btnXoa.FillColor = Color.FromArgb(255, 99, 132);
            btnXoa.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnXoa.Location = new Point(912, 125);
            btnXoa.MinimumSize = new Size(1, 1);
            btnXoa.Name = "btnXoa";
            btnXoa.Radius = 15;
            btnXoa.Size = new Size(110, 40);
            btnXoa.Symbol = 61460;
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xóa";
            btnXoa.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // btnNhapExcel
            // 
            btnNhapExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNhapExcel.BackColor = Color.Transparent;
            btnNhapExcel.FillColor = Color.FromArgb(54, 162, 235);
            btnNhapExcel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNhapExcel.Location = new Point(660, 125);
            btnNhapExcel.MinimumSize = new Size(1, 1);
            btnNhapExcel.Name = "btnNhapExcel";
            btnNhapExcel.Radius = 15;
            btnNhapExcel.Size = new Size(120, 40);
            btnNhapExcel.Symbol = 61563;
            btnNhapExcel.TabIndex = 5;
            btnNhapExcel.Text = "Nhập";
            btnNhapExcel.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXuatExcel.BackColor = Color.Transparent;
            btnXuatExcel.FillColor = Color.FromArgb(255, 159, 64);
            btnXuatExcel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnXuatExcel.Location = new Point(786, 125);
            btnXuatExcel.MinimumSize = new Size(1, 1);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Radius = 15;
            btnXuatExcel.Size = new Size(120, 40);
            btnXuatExcel.Symbol = 61899;
            btnXuatExcel.TabIndex = 4;
            btnXuatExcel.Text = "Xuất";
            btnXuatExcel.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // panelContainer
            // 
            panelContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelContainer.Controls.Add(dgvHoaDon);
            panelContainer.FillColor = Color.FromArgb(45, 45, 60);
            panelContainer.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            panelContainer.Location = new Point(20, 180);
            panelContainer.Margin = new Padding(4, 5, 4, 5);
            panelContainer.MinimumSize = new Size(1, 1);
            panelContainer.Name = "panelContainer";
            panelContainer.Radius = 25;
            panelContainer.RectColor = Color.FromArgb(45, 45, 60);
            panelContainer.Size = new Size(1190, 550);
            panelContainer.TabIndex = 0;
            panelContainer.Text = null;
            panelContainer.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // dgvHoaDon
            // 
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.AllowUserToDeleteRows = false;
            dgvHoaDon.AllowUserToResizeRows = false;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(235, 243, 255);
            dgvHoaDon.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            dgvHoaDon.BackgroundColor = Color.FromArgb(45, 45, 60);
            dgvHoaDon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvHoaDon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvHoaDon.ColumnHeadersHeight = 32;
            dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHoaDon.Columns.AddRange(new DataGridViewColumn[] { colSTT, colMaHD, colKhachHang, colDienThoai, colNhanVien, colNgayBan, colHinhThuc, colTongTien, colXemChiTiet });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvHoaDon.DefaultCellStyle = dataGridViewCellStyle8;
            dgvHoaDon.Dock = DockStyle.Fill;
            dgvHoaDon.EnableHeadersVisualStyles = false;
            dgvHoaDon.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvHoaDon.GridColor = Color.FromArgb(80, 160, 255);
            dgvHoaDon.Location = new Point(0, 0);
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle9.SelectionForeColor = Color.White;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            dgvHoaDon.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvHoaDon.RowHeadersVisible = false;
            dgvHoaDon.RowHeadersWidth = 51;
            dataGridViewCellStyle10.BackColor = Color.White;
            dataGridViewCellStyle10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvHoaDon.RowsDefaultCellStyle = dataGridViewCellStyle10;
            dgvHoaDon.SelectedIndex = -1;
            dgvHoaDon.Size = new Size(1190, 550);
            dgvHoaDon.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvHoaDon.TabIndex = 0;
            // 
            // colSTT
            // 
            colSTT.HeaderText = "STT";
            colSTT.MinimumWidth = 6;
            colSTT.Name = "colSTT";
            colSTT.ReadOnly = true;
            colSTT.Width = 60;
            // 
            // colMaHD
            // 
            colMaHD.HeaderText = "Mã HĐ";
            colMaHD.MinimumWidth = 6;
            colMaHD.Name = "colMaHD";
            colMaHD.ReadOnly = true;
            colMaHD.Width = 110;
            // 
            // colKhachHang
            // 
            colKhachHang.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colKhachHang.HeaderText = "Khách Hàng";
            colKhachHang.MinimumWidth = 6;
            colKhachHang.Name = "colKhachHang";
            colKhachHang.ReadOnly = true;
            // 
            // colDienThoai
            // 
            colDienThoai.HeaderText = "Điện Thoại";
            colDienThoai.MinimumWidth = 6;
            colDienThoai.Name = "colDienThoai";
            colDienThoai.ReadOnly = true;
            colDienThoai.Width = 130;
            // 
            // colNhanVien
            // 
            colNhanVien.HeaderText = "Thu Ngân";
            colNhanVien.MinimumWidth = 6;
            colNhanVien.Name = "colNhanVien";
            colNhanVien.ReadOnly = true;
            colNhanVien.Width = 160;
            // 
            // colNgayBan
            // 
            colNgayBan.HeaderText = "Ngày Bán";
            colNgayBan.MinimumWidth = 6;
            colNgayBan.Name = "colNgayBan";
            colNgayBan.ReadOnly = true;
            colNgayBan.Width = 160;
            // 
            // colHinhThuc
            // 
            colHinhThuc.HeaderText = "Thanh Toán";
            colHinhThuc.MinimumWidth = 6;
            colHinhThuc.Name = "colHinhThuc";
            colHinhThuc.ReadOnly = true;
            colHinhThuc.Width = 130;
            // 
            // colTongTien
            // 
            colTongTien.HeaderText = "Tổng Tiền";
            colTongTien.MinimumWidth = 6;
            colTongTien.Name = "colTongTien";
            colTongTien.ReadOnly = true;
            colTongTien.Width = 140;
            // 
            // colXemChiTiet
            // 
            colXemChiTiet.ActiveLinkColor = Color.White;
            colXemChiTiet.HeaderText = "Xem Chi Tiết";
            colXemChiTiet.LinkColor = Color.FromArgb(100, 200, 255);
            colXemChiTiet.MinimumWidth = 6;
            colXemChiTiet.Name = "colXemChiTiet";
            colXemChiTiet.ReadOnly = true;
            colXemChiTiet.Text = "Xem chi tiết";
            colXemChiTiet.UseColumnTextForLinkValue = true;
            colXemChiTiet.Width = 110;
            // 
            // UC_DonHang
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.FromArgb(45, 45, 60);
            Controls.Add(panelContainer);
            Controls.Add(btnTao);
            Controls.Add(btnXoa);
            Controls.Add(btnXuatExcel);
            Controls.Add(btnNhapExcel);
            Controls.Add(txtTimKiem);
            Controls.Add(cbTimKiem);
            Controls.Add(lblTongDoanhThu);
            Controls.Add(lblTongDon);
            Controls.Add(lblTitle);
            FillColor = Color.FromArgb(45, 45, 60);
            Name = "UC_DonHang";
            RectColor = Color.FromArgb(45, 45, 60);
            Size = new Size(1241, 758);
            panelContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            ResumeLayout(false);
        }

        private Sunny.UI.UILabel lblTitle;
        private Sunny.UI.UILabel lblTongDon;
        private Sunny.UI.UILabel lblTongDoanhThu;
        private Sunny.UI.UIComboBox cbTimKiem;
        private Sunny.UI.UITextBox txtTimKiem;
        private Sunny.UI.UISymbolButton btnTao;
        private Sunny.UI.UISymbolButton btnXoa;
        private Sunny.UI.UISymbolButton btnNhapExcel;
        private Sunny.UI.UISymbolButton btnXuatExcel;
        private Sunny.UI.UIPanel panelContainer;
        private Sunny.UI.UIDataGridView dgvHoaDon;

        private DataGridViewTextBoxColumn colSTT;
        private DataGridViewTextBoxColumn colMaHD;
        private DataGridViewTextBoxColumn colKhachHang;
        private DataGridViewTextBoxColumn colDienThoai;
        private DataGridViewTextBoxColumn colNhanVien;
        private DataGridViewTextBoxColumn colNgayBan;
        private DataGridViewTextBoxColumn colHinhThuc;
        private DataGridViewTextBoxColumn colTongTien;
        private DataGridViewLinkColumn colXemChiTiet;
    }
}