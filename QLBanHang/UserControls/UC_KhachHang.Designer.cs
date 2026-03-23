namespace QLBanHang.UserControls
{
    partial class UC_KhachHang
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            lblTitle = new Sunny.UI.UILabel();
            lblTongKhach = new Sunny.UI.UILabel();
            cbTimKiem = new Sunny.UI.UIComboBox();
            txtTimKiem = new Sunny.UI.UITextBox();
            btnThem = new Sunny.UI.UISymbolButton();
            btnSua = new Sunny.UI.UISymbolButton();
            btnXoa = new Sunny.UI.UISymbolButton();
            btnNhapExcel = new Sunny.UI.UISymbolButton();
            btnXuatExcel = new Sunny.UI.UISymbolButton();
            panelContainer = new Sunny.UI.UIPanel();
            dgvKhachHang = new Sunny.UI.UIDataGridView();
            colSTT = new DataGridViewTextBoxColumn();
            colMaKH = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colSDT = new DataGridViewTextBoxColumn();
            colDiaChi = new DataGridViewTextBoxColumn();
            colDiemTichLuy = new DataGridViewTextBoxColumn();
            colSoDonMua = new DataGridViewTextBoxColumn();
            colHangThanhVien = new DataGridViewTextBoxColumn();
            colXemChiTiet = new DataGridViewLinkColumn();
            panelContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(376, 50);
            lblTitle.TabIndex = 9;
            lblTitle.Text = "👤 KHÁCH HÀNG";
            // 
            // lblTongKhach
            // 
            lblTongKhach.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongKhach.ForeColor = Color.FromArgb(255, 170, 190);
            lblTongKhach.Location = new Point(25, 75);
            lblTongKhach.Name = "lblTongKhach";
            lblTongKhach.Size = new Size(350, 30);
            lblTongKhach.TabIndex = 0;
            lblTongKhach.Text = "Tổng số khách hàng: 0";
            // 
            // cbTimKiem
            // 
            cbTimKiem.DataSource = null;
            cbTimKiem.FillColor = Color.White;
            cbTimKiem.Font = new Font("Segoe UI", 12F);
            cbTimKiem.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cbTimKiem.Items.AddRange(new object[] { "Tất cả", "Tên Khách Hàng", "Mã Khách Hàng", "Điện Thoại" });
            cbTimKiem.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cbTimKiem.Location = new Point(20, 125);
            cbTimKiem.Margin = new Padding(4, 5, 4, 5);
            cbTimKiem.MinimumSize = new Size(63, 0);
            cbTimKiem.Name = "cbTimKiem";
            cbTimKiem.Padding = new Padding(0, 0, 30, 2);
            cbTimKiem.Radius = 15;
            cbTimKiem.Size = new Size(180, 40);
            cbTimKiem.SymbolSize = 24;
            cbTimKiem.TabIndex = 8;
            cbTimKiem.Text = "Tất cả";
            cbTimKiem.TextAlignment = ContentAlignment.MiddleLeft;
            cbTimKiem.Watermark = "";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 12F);
            txtTimKiem.Location = new Point(210, 125);
            txtTimKiem.Margin = new Padding(4, 5, 4, 5);
            txtTimKiem.MinimumSize = new Size(1, 16);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Padding = new Padding(5);
            txtTimKiem.Radius = 20;
            txtTimKiem.ShowText = false;
            txtTimKiem.Size = new Size(328, 40);
            txtTimKiem.Symbol = 61442;
            txtTimKiem.TabIndex = 7;
            txtTimKiem.TextAlignment = ContentAlignment.MiddleLeft;
            txtTimKiem.Watermark = "Tìm kiếm (F3)...";
            // 
            // btnThem
            // 
            btnThem.FillColor = Color.FromArgb(255, 170, 190);
            btnThem.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnThem.ForeColor = Color.Black;
            btnThem.Location = new Point(1070, 125);
            btnThem.MinimumSize = new Size(1, 1);
            btnThem.Name = "btnThem";
            btnThem.Radius = 15;
            btnThem.Size = new Size(140, 40);
            btnThem.Symbol = 61543;
            btnThem.SymbolColor = Color.Black;
            btnThem.TabIndex = 2;
            btnThem.Text = "THÊM (F2)";
            btnThem.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // btnSua
            // 
            btnSua.FillColor = Color.FromArgb(255, 224, 150);
            btnSua.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSua.ForeColor = Color.Black;
            btnSua.Location = new Point(950, 125);
            btnSua.MinimumSize = new Size(1, 1);
            btnSua.Name = "btnSua";
            btnSua.Radius = 15;
            btnSua.Size = new Size(110, 40);
            btnSua.Symbol = 61508;
            btnSua.SymbolColor = Color.Black;
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // btnXoa
            // 
            btnXoa.FillColor = Color.FromArgb(255, 99, 132);
            btnXoa.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnXoa.Location = new Point(834, 125);
            btnXoa.MinimumSize = new Size(1, 1);
            btnXoa.Name = "btnXoa";
            btnXoa.Radius = 15;
            btnXoa.Size = new Size(110, 40);
            btnXoa.Symbol = 61460;
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // btnNhapExcel
            // 
            btnNhapExcel.FillColor = Color.FromArgb(54, 162, 235);
            btnNhapExcel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNhapExcel.Location = new Point(602, 125);
            btnNhapExcel.MinimumSize = new Size(1, 1);
            btnNhapExcel.Name = "btnNhapExcel";
            btnNhapExcel.Radius = 15;
            btnNhapExcel.Size = new Size(110, 40);
            btnNhapExcel.Symbol = 61563;
            btnNhapExcel.TabIndex = 6;
            btnNhapExcel.Text = "Nhập";
            btnNhapExcel.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.FillColor = Color.FromArgb(255, 159, 64);
            btnXuatExcel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnXuatExcel.Location = new Point(718, 125);
            btnXuatExcel.MinimumSize = new Size(1, 1);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Radius = 15;
            btnXuatExcel.Size = new Size(110, 40);
            btnXuatExcel.Symbol = 61899;
            btnXuatExcel.TabIndex = 5;
            btnXuatExcel.Text = "Xuất";
            btnXuatExcel.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // panelContainer
            // 
            panelContainer.Controls.Add(dgvKhachHang);
            panelContainer.FillColor = Color.FromArgb(45, 45, 60);
            panelContainer.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            panelContainer.Location = new Point(20, 180);
            panelContainer.Margin = new Padding(4, 5, 4, 5);
            panelContainer.MinimumSize = new Size(1, 1);
            panelContainer.Name = "panelContainer";
            panelContainer.Radius = 0;
            panelContainer.RectColor = Color.FromArgb(45, 45, 60);
            panelContainer.Size = new Size(1190, 550);
            panelContainer.TabIndex = 1;
            panelContainer.Text = null;
            panelContainer.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // dgvKhachHang
            // 
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.AllowUserToDeleteRows = false;
            dgvKhachHang.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 243, 255);
            dgvKhachHang.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvKhachHang.BackgroundColor = Color.FromArgb(45, 45, 60);
            dgvKhachHang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvKhachHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvKhachHang.ColumnHeadersHeight = 32;
            dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKhachHang.Columns.AddRange(new DataGridViewColumn[] { colSTT, colMaKH, colHoTen, colSDT, colDiaChi, colDiemTichLuy, colSoDonMua, colHangThanhVien, colXemChiTiet });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvKhachHang.DefaultCellStyle = dataGridViewCellStyle3;
            dgvKhachHang.Dock = DockStyle.Fill;
            dgvKhachHang.EnableHeadersVisualStyles = false;
            dgvKhachHang.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvKhachHang.GridColor = Color.FromArgb(80, 160, 255);
            dgvKhachHang.Location = new Point(0, 0);
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvKhachHang.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvKhachHang.RowHeadersVisible = false;
            dgvKhachHang.RowHeadersWidth = 51;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvKhachHang.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvKhachHang.SelectedIndex = -1;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.Size = new Size(1190, 550);
            dgvKhachHang.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvKhachHang.TabIndex = 0;
            // 
            // colSTT
            // 
            colSTT.HeaderText = "STT";
            colSTT.MinimumWidth = 6;
            colSTT.Name = "colSTT";
            colSTT.ReadOnly = true;
            colSTT.Width = 50;
            // 
            // colMaKH
            // 
            colMaKH.HeaderText = "Mã KH";
            colMaKH.MinimumWidth = 6;
            colMaKH.Name = "colMaKH";
            colMaKH.ReadOnly = true;
            colMaKH.Width = 135;
            // 
            // colHoTen
            // 
            colHoTen.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colHoTen.HeaderText = "Tên Khách Hàng";
            colHoTen.MinimumWidth = 180;
            colHoTen.Name = "colHoTen";
            colHoTen.ReadOnly = true;
            // 
            // colSDT
            // 
            colSDT.HeaderText = "Điện Thoại";
            colSDT.MinimumWidth = 6;
            colSDT.Name = "colSDT";
            colSDT.ReadOnly = true;
            colSDT.Width = 120;
            // 
            // colDiaChi
            // 
            colDiaChi.HeaderText = "Địa Chỉ";
            colDiaChi.MinimumWidth = 6;
            colDiaChi.Name = "colDiaChi";
            colDiaChi.ReadOnly = true;
            colDiaChi.Width = 180;
            // 
            // colDiemTichLuy
            // 
            colDiemTichLuy.HeaderText = "Điểm";
            colDiemTichLuy.MinimumWidth = 6;
            colDiemTichLuy.Name = "colDiemTichLuy";
            colDiemTichLuy.ReadOnly = true;
            colDiemTichLuy.Width = 80;
            // 
            // colSoDonMua
            // 
            colSoDonMua.HeaderText = "Số Đơn";
            colSoDonMua.MinimumWidth = 6;
            colSoDonMua.Name = "colSoDonMua";
            colSoDonMua.ReadOnly = true;
            colSoDonMua.Width = 90;
            // 
            // colHangThanhVien
            // 
            colHangThanhVien.HeaderText = "Hạng Thành Viên";
            colHangThanhVien.MinimumWidth = 6;
            colHangThanhVien.Name = "colHangThanhVien";
            colHangThanhVien.ReadOnly = true;
            colHangThanhVien.Width = 130;
            // 
            // colXemChiTiet
            // 
            colXemChiTiet.ActiveLinkColor = Color.FromArgb(80, 160, 255);
            colXemChiTiet.HeaderText = "Xem Chi Tiết";
            colXemChiTiet.LinkColor = Color.FromArgb(0, 120, 215);
            colXemChiTiet.MinimumWidth = 6;
            colXemChiTiet.Name = "colXemChiTiet";
            colXemChiTiet.ReadOnly = true;
            colXemChiTiet.Text = "Xem chi tiết";
            colXemChiTiet.UseColumnTextForLinkValue = true;
            colXemChiTiet.Width = 120;
            // 
            // UC_KhachHang
            // 
            BackColor = Color.FromArgb(45, 45, 60);
            Controls.Add(lblTongKhach);
            Controls.Add(panelContainer);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnXuatExcel);
            Controls.Add(btnNhapExcel);
            Controls.Add(txtTimKiem);
            Controls.Add(cbTimKiem);
            Controls.Add(lblTitle);
            FillColor = Color.FromArgb(45, 45, 60);
            Name = "UC_KhachHang";
            RectColor = Color.FromArgb(45, 45, 60);
            Size = new Size(1241, 758);
            panelContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UILabel lblTitle;
        private Sunny.UI.UILabel lblTongKhach;
        private Sunny.UI.UIComboBox cbTimKiem;
        private Sunny.UI.UITextBox txtTimKiem;
        private Sunny.UI.UISymbolButton btnThem;
        private Sunny.UI.UISymbolButton btnSua;
        private Sunny.UI.UISymbolButton btnXoa;
        private Sunny.UI.UISymbolButton btnNhapExcel;
        private Sunny.UI.UISymbolButton btnXuatExcel;
        private Sunny.UI.UIPanel panelContainer;
        private Sunny.UI.UIDataGridView dgvKhachHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSTT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaKH;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSDT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiaChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiemTichLuy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoDonMua;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHangThanhVien;
        private System.Windows.Forms.DataGridViewLinkColumn colXemChiTiet;
    }
}