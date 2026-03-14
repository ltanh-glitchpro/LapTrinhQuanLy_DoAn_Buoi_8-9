namespace QLBanHang.Forms
{
    partial class frmThemKhachHang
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
            lblTitle = new Sunny.UI.UILabel();
            uiLabel1 = new Sunny.UI.UILabel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel3 = new Sunny.UI.UILabel();
            uiLabel4 = new Sunny.UI.UILabel();
            txtMaKH = new Sunny.UI.UITextBox();
            txtHoTen = new Sunny.UI.UITextBox();
            txtDienThoai = new Sunny.UI.UITextBox();
            txtDiemTichLuy = new Sunny.UI.UITextBox();
            btnLuu = new Sunny.UI.UIButton();
            uiSymbolButtonThuNho = new Sunny.UI.UISymbolButton();
            uiSymbolButtonThoat = new Sunny.UI.UISymbolButton();
            uiLabel5 = new Sunny.UI.UILabel();
            txtDiaChi = new Sunny.UI.UITextBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTitle.ForeColor = Color.FromArgb(48, 48, 48);
            lblTitle.Location = new Point(81, 46);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(393, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "THÔNG TIN KHÁCH HÀNG";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel1.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel1.Location = new Point(72, 116);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(188, 29);
            uiLabel1.TabIndex = 1;
            uiLabel1.Text = "MÃ KHÁCH HÀNG";
            // 
            // uiLabel2
            // 
            uiLabel2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel2.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel2.Location = new Point(286, 116);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(196, 29);
            uiLabel2.TabIndex = 2;
            uiLabel2.Text = "TÊN KHÁCH HÀNG (*)";
            // 
            // uiLabel3
            // 
            uiLabel3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel3.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel3.Location = new Point(286, 219);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(151, 29);
            uiLabel3.TabIndex = 3;
            uiLabel3.Text = "ĐIỂM TÍCH LŨY";
            // 
            // uiLabel4
            // 
            uiLabel4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel4.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel4.Location = new Point(72, 219);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(164, 29);
            uiLabel4.TabIndex = 4;
            uiLabel4.Text = "SỐ ĐIỆN THOẠI (*)";
            // 
            // txtMaKH
            // 
            txtMaKH.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtMaKH.Location = new Point(72, 150);
            txtMaKH.Margin = new Padding(4, 5, 4, 5);
            txtMaKH.MinimumSize = new Size(1, 16);
            txtMaKH.Name = "txtMaKH";
            txtMaKH.Padding = new Padding(5);
            txtMaKH.Radius = 20;
            txtMaKH.ReadOnly = true;
            txtMaKH.ShowText = false;
            txtMaKH.Size = new Size(188, 36);
            txtMaKH.TabIndex = 5;
            txtMaKH.TextAlignment = ContentAlignment.MiddleLeft;
            txtMaKH.Watermark = "Mã tự động tạo";
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtHoTen.Location = new Point(286, 150);
            txtHoTen.Margin = new Padding(4, 5, 4, 5);
            txtHoTen.MinimumSize = new Size(1, 16);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Padding = new Padding(5);
            txtHoTen.Radius = 20;
            txtHoTen.ShowText = false;
            txtHoTen.Size = new Size(188, 36);
            txtHoTen.TabIndex = 6;
            txtHoTen.TextAlignment = ContentAlignment.MiddleLeft;
            txtHoTen.Watermark = "Họ và tên";
            // 
            // txtDienThoai
            // 
            txtDienThoai.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtDienThoai.Location = new Point(72, 253);
            txtDienThoai.Margin = new Padding(4, 5, 4, 5);
            txtDienThoai.MinimumSize = new Size(1, 16);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Padding = new Padding(5);
            txtDienThoai.Radius = 20;
            txtDienThoai.ShowText = false;
            txtDienThoai.Size = new Size(188, 36);
            txtDienThoai.TabIndex = 6;
            txtDienThoai.TextAlignment = ContentAlignment.MiddleLeft;
            txtDienThoai.Watermark = "Điện thoại";
            // 
            // txtDiemTichLuy
            // 
            txtDiemTichLuy.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtDiemTichLuy.Location = new Point(286, 253);
            txtDiemTichLuy.Margin = new Padding(4, 5, 4, 5);
            txtDiemTichLuy.MinimumSize = new Size(1, 16);
            txtDiemTichLuy.Name = "txtDiemTichLuy";
            txtDiemTichLuy.Padding = new Padding(5);
            txtDiemTichLuy.Radius = 20;
            txtDiemTichLuy.ShowText = false;
            txtDiemTichLuy.Size = new Size(188, 36);
            txtDiemTichLuy.TabIndex = 6;
            txtDiemTichLuy.Text = "0";
            txtDiemTichLuy.TextAlignment = ContentAlignment.MiddleLeft;
            txtDiemTichLuy.Type = Sunny.UI.UITextBox.UIEditType.Integer;
            txtDiemTichLuy.Watermark = "0";
            // 
            // btnLuu
            // 
            btnLuu.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnLuu.Location = new Point(121, 485);
            btnLuu.MinimumSize = new Size(1, 1);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(306, 44);
            btnLuu.TabIndex = 7;
            btnLuu.Text = "LƯU THÔNG TIN KHÁCH HÀNG";
            btnLuu.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnLuu.Click += btnLuu_Click;
            // 
            // uiSymbolButtonThuNho
            // 
            uiSymbolButtonThuNho.FillColor = Color.Transparent;
            uiSymbolButtonThuNho.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThuNho.Location = new Point(458, 12);
            uiSymbolButtonThuNho.MinimumSize = new Size(1, 1);
            uiSymbolButtonThuNho.Name = "uiSymbolButtonThuNho";
            uiSymbolButtonThuNho.RectColor = Color.Transparent;
            uiSymbolButtonThuNho.Size = new Size(33, 31);
            uiSymbolButtonThuNho.Symbol = 61544;
            uiSymbolButtonThuNho.TabIndex = 12;
            uiSymbolButtonThuNho.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThuNho.Click += uiSymbolButtonThuNho_Click;
            // 
            // uiSymbolButtonThoat
            // 
            uiSymbolButtonThoat.FillColor = Color.Transparent;
            uiSymbolButtonThoat.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThoat.Location = new Point(497, 12);
            uiSymbolButtonThoat.MinimumSize = new Size(1, 1);
            uiSymbolButtonThoat.Name = "uiSymbolButtonThoat";
            uiSymbolButtonThoat.RectColor = Color.Transparent;
            uiSymbolButtonThoat.Size = new Size(33, 31);
            uiSymbolButtonThoat.Symbol = 61453;
            uiSymbolButtonThoat.TabIndex = 11;
            uiSymbolButtonThoat.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThoat.Click += uiSymbolButtonThoat_Click;
            // 
            // uiLabel5
            // 
            uiLabel5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel5.ForeColor = Color.FromArgb(48, 48, 48);
            uiLabel5.Location = new Point(72, 319);
            uiLabel5.Name = "uiLabel5";
            uiLabel5.Size = new Size(89, 29);
            uiLabel5.TabIndex = 13;
            uiLabel5.Text = "ĐỊA CHỈ";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtDiaChi.Location = new Point(72, 347);
            txtDiaChi.Margin = new Padding(4, 5, 4, 5);
            txtDiaChi.MinimumSize = new Size(1, 16);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Padding = new Padding(5);
            txtDiaChi.Radius = 20;
            txtDiaChi.ShowText = false;
            txtDiaChi.Size = new Size(402, 130);
            txtDiaChi.TabIndex = 7;
            txtDiaChi.TextAlignment = ContentAlignment.TopLeft;
            txtDiaChi.Watermark = "Địa chỉ";
            // 
            // frmThemKhachHang
            // 
            AllowShowTitle = false;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Pink;
            ClientSize = new Size(543, 553);
            Controls.Add(txtDiaChi);
            Controls.Add(uiLabel5);
            Controls.Add(uiSymbolButtonThuNho);
            Controls.Add(uiSymbolButtonThoat);
            Controls.Add(btnLuu);
            Controls.Add(txtDiemTichLuy);
            Controls.Add(txtHoTen);
            Controls.Add(txtDienThoai);
            Controls.Add(txtMaKH);
            Controls.Add(uiLabel4);
            Controls.Add(uiLabel3);
            Controls.Add(uiLabel2);
            Controls.Add(uiLabel1);
            Controls.Add(lblTitle);
            Name = "frmThemKhachHang";
            Padding = new Padding(0);
            RectColor = Color.FromArgb(224, 224, 224);
            ShowTitle = false;
            Text = "";
            ZoomScaleRect = new Rectangle(19, 19, 509, 501);
            Load += frmThemKhachHang_Load;
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UILabel lblTitle;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UITextBox txtMaKH;
        private Sunny.UI.UITextBox txtHoTen;
        private Sunny.UI.UITextBox txtDienThoai;
        private Sunny.UI.UITextBox txtDiemTichLuy;
        private Sunny.UI.UIButton btnLuu;
        private Sunny.UI.UISymbolButton uiSymbolButtonThuNho;
        private Sunny.UI.UISymbolButton uiSymbolButtonThoat;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UITextBox txtDiaChi;
    }
}