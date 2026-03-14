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
            cboDonViTinh = new Sunny.UI.UIComboBox();
            chkDangKinhDoanh = new Sunny.UI.UICheckBox();
            btnLuuSanPham = new Sunny.UI.UIButton();
            uiSymbolButtonThuNho = new Sunny.UI.UISymbolButton();
            uiSymbolButtonThoat = new Sunny.UI.UISymbolButton();
            txtGiaNhap = new Sunny.UI.UITextBox();
            txtGiaBan = new Sunny.UI.UITextBox();
            btnXoaSanPham = new Sunny.UI.UIButton();
            uiLabel5 = new Sunny.UI.UILabel();
            txtMoTa = new Sunny.UI.UITextBox();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            SuspendLayout();
            // 
            // lblSanPham
            // 
            lblSanPham.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblSanPham.ForeColor = Color.FromArgb(48, 48, 48);
            lblSanPham.Location = new Point(438, 19);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(563, 58);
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
            picHinhAnh.Location = new Point(12, 80);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(453, 481);
            picHinhAnh.SizeMode = PictureBoxSizeMode.StretchImage;
            picHinhAnh.TabIndex = 1;
            picHinhAnh.TabStop = false;
            picHinhAnh.Click += picHinhAnh_Click;
            // 
            // txtMaSP
            // 
            txtMaSP.Font = new Font("Segoe UI", 9F);
            txtMaSP.Location = new Point(514, 129);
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
            txtTenSP.Location = new Point(732, 129);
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
            txtSoLuong.Location = new Point(514, 276);
            txtSoLuong.Margin = new Padding(4, 5, 4, 5);
            txtSoLuong.MinimumSize = new Size(1, 16);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Padding = new Padding(5);
            txtSoLuong.RectColor = Color.FromArgb(255, 192, 192);
            txtSoLuong.ShowText = false;
            txtSoLuong.Size = new Size(188, 36);
            txtSoLuong.TabIndex = 3;
            txtSoLuong.Text = "0";
            txtSoLuong.TextAlignment = ContentAlignment.MiddleLeft;
            txtSoLuong.Type = Sunny.UI.UITextBox.UIEditType.Integer;
            txtSoLuong.Watermark = "Nhập số lượng...";
            // 
            // uiLabel1
            // 
            uiLabel1.BackColor = Color.Transparent;
            uiLabel1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel1.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel1.Location = new Point(514, 104);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(139, 23);
            uiLabel1.TabIndex = 4;
            uiLabel1.Text = "MÃ SẢN PHẨM";
            // 
            // uiLabel2
            // 
            uiLabel2.BackColor = Color.Transparent;
            uiLabel2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel2.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel2.Location = new Point(732, 104);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(151, 23);
            uiLabel2.TabIndex = 5;
            uiLabel2.Text = "TÊN SẢN PHẨM";
            // 
            // uiLabel3
            // 
            uiLabel3.BackColor = Color.Transparent;
            uiLabel3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel3.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel3.Location = new Point(514, 179);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(125, 22);
            uiLabel3.TabIndex = 6;
            uiLabel3.Text = "ĐƠN VỊ  TÍNH";
            // 
            // uiLabel4
            // 
            uiLabel4.BackColor = Color.Transparent;
            uiLabel4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel4.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel4.Location = new Point(514, 252);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(114, 24);
            uiLabel4.TabIndex = 7;
            uiLabel4.Text = "SỐ LƯỢNG";
            // 
            // lblChatLieu
            // 
            lblChatLieu.BackColor = Color.Transparent;
            lblChatLieu.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblChatLieu.ForeColor = Color.FromArgb(48, 48, 48);
            lblChatLieu.Location = new Point(732, 179);
            lblChatLieu.Name = "lblChatLieu";
            lblChatLieu.Size = new Size(103, 22);
            lblChatLieu.TabIndex = 8;
            lblChatLieu.Text = "CHẤT LIỆU";
            // 
            // uiLabel6
            // 
            uiLabel6.BackColor = Color.Transparent;
            uiLabel6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel6.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel6.Location = new Point(732, 252);
            uiLabel6.Name = "uiLabel6";
            uiLabel6.Size = new Size(94, 24);
            uiLabel6.TabIndex = 9;
            uiLabel6.Text = "GIÁ NHẬP";
            // 
            // uiLabel7
            // 
            uiLabel7.BackColor = Color.Transparent;
            uiLabel7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel7.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel7.Location = new Point(514, 324);
            uiLabel7.Name = "uiLabel7";
            uiLabel7.Size = new Size(83, 23);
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
            cboChatLieu.Location = new Point(732, 202);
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
            // cboDonViTinh
            // 
            cboDonViTinh.DataSource = null;
            cboDonViTinh.FillColor = Color.White;
            cboDonViTinh.Font = new Font("Segoe UI", 9F);
            cboDonViTinh.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cboDonViTinh.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cboDonViTinh.Location = new Point(514, 202);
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
            chkDangKinhDoanh.Location = new Point(732, 352);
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
            btnLuuSanPham.Location = new Point(553, 502);
            btnLuuSanPham.MinimumSize = new Size(1, 1);
            btnLuuSanPham.Name = "btnLuuSanPham";
            btnLuuSanPham.Radius = 30;
            btnLuuSanPham.RectColor = Color.White;
            btnLuuSanPham.Size = new Size(329, 59);
            btnLuuSanPham.TabIndex = 14;
            btnLuuSanPham.Text = "THÊM SẢN PHẨM";
            btnLuuSanPham.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnLuuSanPham.Click += btnLuuSanPham_Click;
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
            uiSymbolButtonThuNho.SymbolHoverColor = Color.FromArgb(255, 128, 128);
            uiSymbolButtonThuNho.SymbolPressColor = Color.FromArgb(255, 128, 128);
            uiSymbolButtonThuNho.SymbolSelectedColor = Color.FromArgb(255, 128, 128);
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
            // txtGiaNhap
            // 
            txtGiaNhap.Font = new Font("Segoe UI", 9F);
            txtGiaNhap.Location = new Point(732, 276);
            txtGiaNhap.Margin = new Padding(4, 5, 4, 5);
            txtGiaNhap.MinimumSize = new Size(1, 16);
            txtGiaNhap.Name = "txtGiaNhap";
            txtGiaNhap.Padding = new Padding(5);
            txtGiaNhap.RectColor = Color.FromArgb(255, 192, 192);
            txtGiaNhap.ShowText = false;
            txtGiaNhap.Size = new Size(188, 36);
            txtGiaNhap.TabIndex = 4;
            txtGiaNhap.Text = "0";
            txtGiaNhap.TextAlignment = ContentAlignment.MiddleLeft;
            txtGiaNhap.Type = Sunny.UI.UITextBox.UIEditType.Integer;
            txtGiaNhap.Watermark = "Nhập giá nhập (VNĐ)...";
            // 
            // txtGiaBan
            // 
            txtGiaBan.Font = new Font("Segoe UI", 9F);
            txtGiaBan.Location = new Point(514, 348);
            txtGiaBan.Margin = new Padding(4, 5, 4, 5);
            txtGiaBan.MinimumSize = new Size(1, 16);
            txtGiaBan.Name = "txtGiaBan";
            txtGiaBan.Padding = new Padding(5);
            txtGiaBan.RectColor = Color.FromArgb(255, 192, 192);
            txtGiaBan.ShowText = false;
            txtGiaBan.Size = new Size(188, 36);
            txtGiaBan.TabIndex = 5;
            txtGiaBan.Text = "0";
            txtGiaBan.TextAlignment = ContentAlignment.MiddleLeft;
            txtGiaBan.Type = Sunny.UI.UITextBox.UIEditType.Integer;
            txtGiaBan.Watermark = "Nhập giá bán (VNĐ)...";
            // 
            // btnXoaSanPham
            // 
            btnXoaSanPham.FillColor = Color.FromArgb(192, 0, 0);
            btnXoaSanPham.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnXoaSanPham.Location = new Point(553, 567);
            btnXoaSanPham.MinimumSize = new Size(1, 1);
            btnXoaSanPham.Name = "btnXoaSanPham";
            btnXoaSanPham.Radius = 30;
            btnXoaSanPham.RectColor = Color.White;
            btnXoaSanPham.Size = new Size(329, 59);
            btnXoaSanPham.TabIndex = 17;
            btnXoaSanPham.Text = "XÓA SẢN PHẨM";
            btnXoaSanPham.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnXoaSanPham.Click += btnXoaSanPham_Click;
            // 
            // uiLabel5
            // 
            uiLabel5.BackColor = Color.Transparent;
            uiLabel5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel5.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel5.Location = new Point(514, 394);
            uiLabel5.Name = "uiLabel5";
            uiLabel5.Size = new Size(68, 24);
            uiLabel5.TabIndex = 18;
            uiLabel5.Text = "MÔ TẢ";
            // 
            // txtMoTa
            // 
            txtMoTa.Font = new Font("Segoe UI", 9F);
            txtMoTa.Location = new Point(514, 419);
            txtMoTa.Margin = new Padding(4, 5, 4, 5);
            txtMoTa.MinimumSize = new Size(1, 16);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Padding = new Padding(5);
            txtMoTa.RectColor = Color.FromArgb(255, 192, 192);
            txtMoTa.ShowText = false;
            txtMoTa.Size = new Size(406, 75);
            txtMoTa.TabIndex = 6;
            txtMoTa.TextAlignment = ContentAlignment.MiddleLeft;
            txtMoTa.Watermark = "Mô tả sản phẩm";
            // 
            // frmThemSanPham
            // 
            AllowShowTitle = false;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(972, 638);
            Controls.Add(txtMoTa);
            Controls.Add(uiLabel5);
            Controls.Add(btnXoaSanPham);
            Controls.Add(txtGiaBan);
            Controls.Add(txtGiaNhap);
            Controls.Add(uiSymbolButtonThuNho);
            Controls.Add(uiSymbolButtonThoat);
            Controls.Add(btnLuuSanPham);
            Controls.Add(chkDangKinhDoanh);
            Controls.Add(cboDonViTinh);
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
        private Sunny.UI.UIComboBox cboDonViTinh;
        private Sunny.UI.UICheckBox chkDangKinhDoanh;
        private Sunny.UI.UIButton btnLuuSanPham;
        private Sunny.UI.UISymbolButton uiSymbolButtonThuNho;
        private Sunny.UI.UISymbolButton uiSymbolButtonThoat;
        private Sunny.UI.UITextBox txtGiaNhap;
        private Sunny.UI.UITextBox txtGiaBan;
        private Sunny.UI.UIButton btnXoaSanPham;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UITextBox txtMoTa;
    }
}