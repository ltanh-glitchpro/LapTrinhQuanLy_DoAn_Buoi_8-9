namespace QLBanHang.Forms
{
    partial class frmThemSanPham
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblSanPham = new Sunny.UI.UILabel();
            picHinhAnh = new PictureBox();
            txtMaSP = new Sunny.UI.UITextBox();
            txtTenSP = new Sunny.UI.UITextBox();
            txtSoLuong = new Sunny.UI.UITextBox();
            uiLabel1 = new Sunny.UI.UILabel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel3 = new Sunny.UI.UILabel();
            uiLabel4 = new Sunny.UI.UILabel();
            lblChatLieu = new Sunny.UI.UILabel();
            uiLabel6 = new Sunny.UI.UILabel();
            uiLabel7 = new Sunny.UI.UILabel();
            cboChatLieu = new Sunny.UI.UIComboBox();
            cboGiaNhap = new Sunny.UI.UIComboBox();
            cboDonViTinh = new Sunny.UI.UIComboBox();
            chkDangKinhDoanh = new Sunny.UI.UICheckBox();
            btnLuuSanPham = new Sunny.UI.UIButton();
            cboGiaBan = new Sunny.UI.UIComboBox();
            uiSymbolButtonThuNho = new Sunny.UI.UISymbolButton();
            uiSymbolButtonThoat = new Sunny.UI.UISymbolButton();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            SuspendLayout();
            // 
            // lblSanPham
            // 
            lblSanPham.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblSanPham.ForeColor = Color.FromArgb(48, 48, 48);
            lblSanPham.Location = new Point(554, 54);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(260, 58);
            lblSanPham.TabIndex = 0;
            lblSanPham.Text = "SẢN PHẨM MỚI";
            lblSanPham.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picHinhAnh
            // 
            picHinhAnh.BackColor = Color.Transparent;
            picHinhAnh.BorderStyle = BorderStyle.FixedSingle;
            picHinhAnh.Cursor = Cursors.Hand;
            picHinhAnh.Image = Properties.Resources.ThemSanPham;
            picHinhAnh.Location = new Point(89, 137);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(297, 341);
            picHinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            picHinhAnh.TabIndex = 1;
            picHinhAnh.TabStop = false;
            picHinhAnh.Click += picHinhAnh_Click;
            // 
            // txtMaSP
            // 
            txtMaSP.Font = new Font("Segoe UI", 9F);
            txtMaSP.Location = new Point(484, 169);
            txtMaSP.Margin = new Padding(4, 5, 4, 5);
            txtMaSP.MinimumSize = new Size(1, 16);
            txtMaSP.Name = "txtMaSP";
            txtMaSP.Padding = new Padding(5);
            txtMaSP.ReadOnly = true;
            txtMaSP.RectColor = Color.FromArgb(255, 192, 192);
            txtMaSP.ShowText = false;
            txtMaSP.Size = new Size(188, 36);
            txtMaSP.TabIndex = 2;
            txtMaSP.TextAlignment = ContentAlignment.MiddleLeft;
            txtMaSP.Watermark = "Mã tự động tạo";
            // 
            // txtTenSP
            // 
            txtTenSP.Font = new Font("Segoe UI", 9F);
            txtTenSP.Location = new Point(702, 169);
            txtTenSP.Margin = new Padding(4, 5, 4, 5);
            txtTenSP.MinimumSize = new Size(1, 16);
            txtTenSP.Name = "txtTenSP";
            txtTenSP.Padding = new Padding(5);
            txtTenSP.RectColor = Color.FromArgb(255, 192, 192);
            txtTenSP.ShowText = false;
            txtTenSP.Size = new Size(188, 36);
            txtTenSP.TabIndex = 3;
            txtTenSP.TextAlignment = ContentAlignment.MiddleLeft;
            txtTenSP.Watermark = "Nhập tên sản phẩm...";
            // 
            // txtSoLuong
            // 
            txtSoLuong.Font = new Font("Segoe UI", 9F);
            txtSoLuong.Location = new Point(484, 353);
            txtSoLuong.Margin = new Padding(4, 5, 4, 5);
            txtSoLuong.MinimumSize = new Size(1, 16);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Padding = new Padding(5);
            txtSoLuong.RectColor = Color.FromArgb(255, 192, 192);
            txtSoLuong.ShowText = false;
            txtSoLuong.Size = new Size(188, 36);
            txtSoLuong.TabIndex = 3;
            txtSoLuong.TextAlignment = ContentAlignment.MiddleLeft;
            txtSoLuong.Watermark = "Nhập số lượng...";
            // 
            // uiLabel1
            // 
            uiLabel1.BackColor = Color.Transparent;
            uiLabel1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel1.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel1.Location = new Point(484, 137);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(146, 27);
            uiLabel1.TabIndex = 4;
            uiLabel1.Text = "MÃ SẢN PHẨM";
            // 
            // uiLabel2
            // 
            uiLabel2.BackColor = Color.Transparent;
            uiLabel2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel2.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel2.Location = new Point(702, 137);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(151, 27);
            uiLabel2.TabIndex = 5;
            uiLabel2.Text = "TÊN SẢN PHẨM";
            // 
            // uiLabel3
            // 
            uiLabel3.BackColor = Color.Transparent;
            uiLabel3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel3.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel3.Location = new Point(484, 228);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(125, 28);
            uiLabel3.TabIndex = 6;
            uiLabel3.Text = "ĐƠN VỊ  TÍNH";
            // 
            // uiLabel4
            // 
            uiLabel4.BackColor = Color.Transparent;
            uiLabel4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel4.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel4.Location = new Point(484, 319);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(125, 29);
            uiLabel4.TabIndex = 7;
            uiLabel4.Text = "SỐ LƯỢNG";
            // 
            // lblChatLieu
            // 
            lblChatLieu.BackColor = Color.Transparent;
            lblChatLieu.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblChatLieu.ForeColor = Color.FromArgb(48, 48, 48);
            lblChatLieu.Location = new Point(702, 228);
            lblChatLieu.Name = "lblChatLieu";
            lblChatLieu.Size = new Size(125, 28);
            lblChatLieu.TabIndex = 8;
            lblChatLieu.Text = "CHẤT LIỆU";
            // 
            // uiLabel6
            // 
            uiLabel6.BackColor = Color.Transparent;
            uiLabel6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel6.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel6.Location = new Point(702, 319);
            uiLabel6.Name = "uiLabel6";
            uiLabel6.Size = new Size(125, 29);
            uiLabel6.TabIndex = 9;
            uiLabel6.Text = "GIÁ NHẬP";
            // 
            // uiLabel7
            // 
            uiLabel7.BackColor = Color.Transparent;
            uiLabel7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel7.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel7.Location = new Point(484, 410);
            uiLabel7.Name = "uiLabel7";
            uiLabel7.Size = new Size(125, 30);
            uiLabel7.TabIndex = 10;
            uiLabel7.Text = "GIÁ BÁN";
            // 
            // cboChatLieu
            // 
            cboChatLieu.DataSource = null;
            cboChatLieu.FillColor = Color.White;
            cboChatLieu.Font = new Font("Segoe UI", 9F);
            cboChatLieu.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cboChatLieu.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cboChatLieu.Location = new Point(702, 261);
            cboChatLieu.Margin = new Padding(4, 5, 4, 5);
            cboChatLieu.MinimumSize = new Size(63, 0);
            cboChatLieu.Name = "cboChatLieu";
            cboChatLieu.Padding = new Padding(0, 0, 30, 2);
            cboChatLieu.RectColor = Color.FromArgb(255, 192, 192);
            cboChatLieu.Size = new Size(188, 36);
            cboChatLieu.SymbolSize = 24;
            cboChatLieu.TabIndex = 11;
            cboChatLieu.TextAlignment = ContentAlignment.MiddleLeft;
            cboChatLieu.Watermark = "Chọn chất liệu...";
            // 
            // cboGiaNhap
            // 
            cboGiaNhap.DataSource = null;
            cboGiaNhap.FillColor = Color.White;
            cboGiaNhap.Font = new Font("Segoe UI", 9F);
            cboGiaNhap.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cboGiaNhap.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cboGiaNhap.Location = new Point(702, 353);
            cboGiaNhap.Margin = new Padding(4, 5, 4, 5);
            cboGiaNhap.MinimumSize = new Size(63, 0);
            cboGiaNhap.Name = "cboGiaNhap";
            cboGiaNhap.Padding = new Padding(0, 0, 30, 2);
            cboGiaNhap.RectColor = Color.FromArgb(255, 192, 192);
            cboGiaNhap.Size = new Size(188, 36);
            cboGiaNhap.SymbolSize = 24;
            cboGiaNhap.TabIndex = 12;
            cboGiaNhap.TextAlignment = ContentAlignment.MiddleLeft;
            cboGiaNhap.Watermark = "Nhập giá nhập (VNĐ)...";
            // 
            // cboDonViTinh
            // 
            cboDonViTinh.DataSource = null;
            cboDonViTinh.FillColor = Color.White;
            cboDonViTinh.Font = new Font("Segoe UI", 9F);
            cboDonViTinh.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cboDonViTinh.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cboDonViTinh.Location = new Point(484, 261);
            cboDonViTinh.Margin = new Padding(4, 5, 4, 5);
            cboDonViTinh.MinimumSize = new Size(63, 0);
            cboDonViTinh.Name = "cboDonViTinh";
            cboDonViTinh.Padding = new Padding(0, 0, 30, 2);
            cboDonViTinh.RectColor = Color.FromArgb(255, 192, 192);
            cboDonViTinh.Size = new Size(188, 36);
            cboDonViTinh.SymbolSize = 24;
            cboDonViTinh.TabIndex = 12;
            cboDonViTinh.TextAlignment = ContentAlignment.MiddleLeft;
            cboDonViTinh.Watermark = "Ví dụ: Cái, Chiếc, Bộ...";
            // 
            // chkDangKinhDoanh
            // 
            chkDangKinhDoanh.CheckBoxColor = Color.Blue;
            chkDangKinhDoanh.Checked = true;
            chkDangKinhDoanh.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            chkDangKinhDoanh.ForeColor = Color.FromArgb(48, 48, 48);
            chkDangKinhDoanh.Location = new Point(702, 442);
            chkDangKinhDoanh.MinimumSize = new Size(1, 1);
            chkDangKinhDoanh.Name = "chkDangKinhDoanh";
            chkDangKinhDoanh.Size = new Size(151, 36);
            chkDangKinhDoanh.TabIndex = 13;
            chkDangKinhDoanh.Text = "Đang kinh doanh";
            // 
            // btnLuuSanPham
            // 
            btnLuuSanPham.FillColor = Color.FromArgb(255, 128, 128);
            btnLuuSanPham.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnLuuSanPham.Location = new Point(524, 516);
            btnLuuSanPham.MinimumSize = new Size(1, 1);
            btnLuuSanPham.Name = "btnLuuSanPham";
            btnLuuSanPham.RectColor = Color.White;
            btnLuuSanPham.Size = new Size(329, 59);
            btnLuuSanPham.TabIndex = 14;
            btnLuuSanPham.Text = "THÊM SẢN PHẨM";
            btnLuuSanPham.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnLuuSanPham.Click += btnLuuSanPham_Click;
            // 
            // cboGiaBan
            // 
            cboGiaBan.DataSource = null;
            cboGiaBan.FillColor = Color.White;
            cboGiaBan.Font = new Font("Segoe UI", 9F);
            cboGiaBan.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cboGiaBan.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cboGiaBan.Location = new Point(484, 442);
            cboGiaBan.Margin = new Padding(4, 5, 4, 5);
            cboGiaBan.MinimumSize = new Size(63, 0);
            cboGiaBan.Name = "cboGiaBan";
            cboGiaBan.Padding = new Padding(0, 0, 30, 2);
            cboGiaBan.RectColor = Color.FromArgb(255, 192, 192);
            cboGiaBan.Size = new Size(188, 36);
            cboGiaBan.SymbolSize = 24;
            cboGiaBan.TabIndex = 13;
            cboGiaBan.TextAlignment = ContentAlignment.MiddleLeft;
            cboGiaBan.Watermark = "Nhập giá bán (VNĐ)...";
            // 
            // uiSymbolButtonThuNho
            // 
            uiSymbolButtonThuNho.FillColor = Color.Transparent;
            uiSymbolButtonThuNho.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThuNho.Location = new Point(888, 12);
            uiSymbolButtonThuNho.MinimumSize = new Size(1, 1);
            uiSymbolButtonThuNho.Name = "uiSymbolButtonThuNho";
            uiSymbolButtonThuNho.RectColor = Color.Transparent;
            uiSymbolButtonThuNho.Size = new Size(33, 31);
            uiSymbolButtonThuNho.Symbol = 61544;
            uiSymbolButtonThuNho.SymbolColor = Color.Black;
            uiSymbolButtonThuNho.TabIndex = 16;
            uiSymbolButtonThuNho.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThuNho.Click += uiSymbolButtonThuNho_Click;
            // 
            // uiSymbolButtonThoat
            // 
            uiSymbolButtonThoat.FillColor = Color.Transparent;
            uiSymbolButtonThoat.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThoat.Location = new Point(927, 12);
            uiSymbolButtonThoat.MinimumSize = new Size(1, 1);
            uiSymbolButtonThoat.Name = "uiSymbolButtonThoat";
            uiSymbolButtonThoat.RectColor = Color.Transparent;
            uiSymbolButtonThoat.Size = new Size(33, 31);
            uiSymbolButtonThoat.Symbol = 61453;
            uiSymbolButtonThoat.SymbolColor = Color.Black;
            uiSymbolButtonThoat.SymbolHoverColor = Color.FromArgb(255, 128, 128);
            uiSymbolButtonThoat.SymbolPressColor = Color.FromArgb(255, 192, 192);
            uiSymbolButtonThoat.SymbolSelectedColor = Color.FromArgb(255, 192, 192);
            uiSymbolButtonThoat.TabIndex = 15;
            uiSymbolButtonThoat.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThoat.Click += uiSymbolButtonThoat_Click;
            // 
            // frmThemSanPham
            // 
            AllowShowTitle = false;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(972, 638);
            Controls.Add(uiSymbolButtonThuNho);
            Controls.Add(uiSymbolButtonThoat);
            Controls.Add(cboGiaBan);
            Controls.Add(btnLuuSanPham);
            Controls.Add(chkDangKinhDoanh);
            Controls.Add(cboDonViTinh);
            Controls.Add(cboGiaNhap);
            Controls.Add(cboChatLieu);
            Controls.Add(uiLabel7);
            Controls.Add(uiLabel6);
            Controls.Add(lblChatLieu);
            Controls.Add(uiLabel4);
            Controls.Add(uiLabel3);
            Controls.Add(uiLabel2);
            Controls.Add(uiLabel1);
            Controls.Add(txtTenSP);
            Controls.Add(txtSoLuong);
            Controls.Add(txtMaSP);
            Controls.Add(picHinhAnh);
            Controls.Add(lblSanPham);
            Font = new Font("Segoe UI", 9F);
            Name = "frmThemSanPham";
            Padding = new Padding(0);
            RectColor = Color.FromArgb(255, 192, 192);
            ShowTitle = false;
            Text = "";
            ZoomScaleRect = new Rectangle(19, 19, 972, 638);
            Load += frmThemSanPham_Load;
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UILabel lblSanPham;
        private PictureBox picHinhAnh;
        private Sunny.UI.UITextBox txtMaSP;
        private Sunny.UI.UITextBox txtTenSP;
        private Sunny.UI.UITextBox txtSoLuong;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel lblChatLieu;
        private Sunny.UI.UILabel uiLabel6;
        private Sunny.UI.UILabel uiLabel7;
        private Sunny.UI.UIComboBox cboChatLieu;
        private Sunny.UI.UIComboBox cboGiaNhap;
        private Sunny.UI.UIComboBox cboDonViTinh;
        private Sunny.UI.UICheckBox chkDangKinhDoanh;
        private Sunny.UI.UIButton btnLuuSanPham;
        private Sunny.UI.UIComboBox cboGiaBan;
        private Sunny.UI.UISymbolButton uiSymbolButtonThuNho;
        private Sunny.UI.UISymbolButton uiSymbolButtonThoat;
    }
}