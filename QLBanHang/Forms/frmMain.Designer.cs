namespace QLBanHang.Forms
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelMenu = new Sunny.UI.UIPanel();
            uiLedDisplay1 = new Sunny.UI.UILedDisplay();
            btnKhachHang = new Sunny.UI.UISymbolButton();
            btnNhapHang = new Sunny.UI.UISymbolButton();
            btnDashborad = new Sunny.UI.UISymbolButton();
            btnNhanVien = new Sunny.UI.UISymbolButton();
            btnHoaDon = new Sunny.UI.UISymbolButton();
            btnThongKe = new Sunny.UI.UISymbolButton();
            btnSanPham = new Sunny.UI.UISymbolButton();
            btnDangXuat = new Sunny.UI.UISymbolButton();
            btnTaiKhoan = new Sunny.UI.UISymbolButton();
            panelPhai = new Panel();
            lblQuyenHan = new Sunny.UI.UILabel();
            lblTenNguoiDung = new Sunny.UI.UILabel();
            uiAvatar = new Sunny.UI.UIAvatar();
            uiSymbolButtonThuNho = new Sunny.UI.UISymbolButton();
            uiSymbolButtonThoat = new Sunny.UI.UISymbolButton();
            monthCalendar1 = new MonthCalendar();
            panelMain = new Panel();
            uC_Dashboard1 = new QLBanHang.UserControls.UC_Dashboard();
            panelMenu.SuspendLayout();
            panelPhai.SuspendLayout();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(30, 30, 35);
            panelMenu.Controls.Add(uiLedDisplay1);
            panelMenu.Controls.Add(btnKhachHang);
            panelMenu.Controls.Add(btnNhapHang);
            panelMenu.Controls.Add(btnDashborad);
            panelMenu.Controls.Add(btnNhanVien);
            panelMenu.Controls.Add(btnHoaDon);
            panelMenu.Controls.Add(btnThongKe);
            panelMenu.Controls.Add(btnSanPham);
            panelMenu.Controls.Add(btnDangXuat);
            panelMenu.Controls.Add(btnTaiKhoan);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.FillColor = Color.FromArgb(30, 30, 35);
            panelMenu.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            panelMenu.Location = new Point(0, 0);
            panelMenu.Margin = new Padding(4, 5, 4, 5);
            panelMenu.MinimumSize = new Size(1, 1);
            panelMenu.Name = "panelMenu";
            panelMenu.RectColor = Color.FromArgb(30, 30, 35);
            panelMenu.Size = new Size(268, 925);
            panelMenu.TabIndex = 1;
            panelMenu.Text = null;
            panelMenu.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLedDisplay1
            // 
            uiLedDisplay1.BackColor = Color.FromArgb(30, 30, 35);
            uiLedDisplay1.CharCount = 13;
            uiLedDisplay1.Font = new Font("Segoe UI", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            uiLedDisplay1.ForeColor = Color.FromArgb(248, 164, 175);
            uiLedDisplay1.Location = new Point(12, 45);
            uiLedDisplay1.Name = "uiLedDisplay1";
            uiLedDisplay1.Padding = new Padding(8, 0, 0, 0);
            uiLedDisplay1.RightToLeft = RightToLeft.No;
            uiLedDisplay1.Size = new Size(244, 34);
            uiLedDisplay1.TabIndex = 9;
            uiLedDisplay1.Text = "PHAN MEM BAN HANG";
            // 
            // btnKhachHang
            // 
            btnKhachHang.BackColor = Color.FromArgb(30, 30, 35);
            btnKhachHang.FillColor = Color.FromArgb(30, 30, 35);
            btnKhachHang.FillHoverColor = Color.FromArgb(248, 164, 175);
            btnKhachHang.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnKhachHang.Location = new Point(0, 375);
            btnKhachHang.MinimumSize = new Size(1, 1);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Padding = new Padding(12, 0, 0, 0);
            btnKhachHang.Radius = 30;
            btnKhachHang.RectColor = Color.FromArgb(30, 30, 35);
            btnKhachHang.Size = new Size(268, 80);
            btnKhachHang.Symbol = 62004;
            btnKhachHang.SymbolSize = 20;
            btnKhachHang.TabIndex = 3;
            btnKhachHang.Text = "KHÁCH HÀNG";
            btnKhachHang.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnNhapHang
            // 
            btnNhapHang.BackColor = Color.FromArgb(30, 30, 35);
            btnNhapHang.FillColor = Color.FromArgb(30, 30, 35);
            btnNhapHang.FillHoverColor = Color.FromArgb(248, 164, 175);
            btnNhapHang.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnNhapHang.Location = new Point(0, 457);
            btnNhapHang.MinimumSize = new Size(1, 1);
            btnNhapHang.Name = "btnNhapHang";
            btnNhapHang.Padding = new Padding(12, 0, 0, 0);
            btnNhapHang.Radius = 30;
            btnNhapHang.RectColor = Color.FromArgb(30, 30, 35);
            btnNhapHang.Size = new Size(268, 80);
            btnNhapHang.Symbol = 61649;
            btnNhapHang.SymbolSize = 20;
            btnNhapHang.TabIndex = 4;
            btnNhapHang.Text = "NHẬP HÀNG";
            btnNhapHang.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnNhapHang.Click += btnNhapHang_Click;
            // 
            // btnDashborad
            // 
            btnDashborad.BackColor = Color.FromArgb(30, 30, 35);
            btnDashborad.FillColor = Color.FromArgb(30, 30, 35);
            btnDashborad.FillHoverColor = Color.FromArgb(248, 164, 175);
            btnDashborad.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnDashborad.Location = new Point(0, 129);
            btnDashborad.MinimumSize = new Size(1, 1);
            btnDashborad.Name = "btnDashborad";
            btnDashborad.Padding = new Padding(12, 0, 0, 0);
            btnDashborad.Radius = 30;
            btnDashborad.RectColor = Color.FromArgb(30, 30, 35);
            btnDashborad.Size = new Size(268, 80);
            btnDashborad.Symbol = 61461;
            btnDashborad.SymbolSize = 20;
            btnDashborad.TabIndex = 0;
            btnDashborad.Text = "DASHBOARD";
            btnDashborad.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnDashborad.Click += btnTrangChu_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.BackColor = Color.FromArgb(30, 30, 35);
            btnNhanVien.FillColor = Color.FromArgb(30, 30, 35);
            btnNhanVien.FillHoverColor = Color.FromArgb(248, 164, 175);
            btnNhanVien.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnNhanVien.Location = new Point(0, 621);
            btnNhanVien.MinimumSize = new Size(1, 1);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Padding = new Padding(12, 0, 0, 0);
            btnNhanVien.Radius = 30;
            btnNhanVien.RectColor = Color.FromArgb(30, 30, 35);
            btnNhanVien.Size = new Size(268, 80);
            btnNhanVien.Symbol = 61632;
            btnNhanVien.SymbolSize = 20;
            btnNhanVien.TabIndex = 6;
            btnNhanVien.Text = "QUẢN LÝ";
            btnNhanVien.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // btnHoaDon
            // 
            btnHoaDon.BackColor = Color.FromArgb(30, 30, 35);
            btnHoaDon.FillColor = Color.FromArgb(30, 30, 35);
            btnHoaDon.FillHoverColor = Color.FromArgb(248, 164, 175);
            btnHoaDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnHoaDon.Location = new Point(0, 211);
            btnHoaDon.MinimumSize = new Size(1, 1);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Padding = new Padding(12, 0, 0, 0);
            btnHoaDon.Radius = 30;
            btnHoaDon.RectColor = Color.FromArgb(30, 30, 35);
            btnHoaDon.Size = new Size(268, 80);
            btnHoaDon.Symbol = 61562;
            btnHoaDon.SymbolSize = 20;
            btnHoaDon.TabIndex = 1;
            btnHoaDon.Text = "ĐƠN HÀNG";
            btnHoaDon.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnHoaDon.Click += btnHoaDon_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.FromArgb(30, 30, 35);
            btnThongKe.FillColor = Color.FromArgb(30, 30, 35);
            btnThongKe.FillHoverColor = Color.FromArgb(248, 164, 175);
            btnThongKe.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnThongKe.Location = new Point(0, 539);
            btnThongKe.MinimumSize = new Size(1, 1);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Padding = new Padding(12, 0, 0, 0);
            btnThongKe.Radius = 30;
            btnThongKe.RectColor = Color.FromArgb(30, 30, 35);
            btnThongKe.Size = new Size(268, 80);
            btnThongKe.Symbol = 61568;
            btnThongKe.SymbolSize = 20;
            btnThongKe.TabIndex = 5;
            btnThongKe.Text = "THỐNG KÊ";
            btnThongKe.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // btnSanPham
            // 
            btnSanPham.BackColor = Color.FromArgb(30, 30, 35);
            btnSanPham.FillColor = Color.FromArgb(30, 30, 35);
            btnSanPham.FillHoverColor = Color.FromArgb(248, 164, 175);
            btnSanPham.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnSanPham.Location = new Point(0, 293);
            btnSanPham.MinimumSize = new Size(1, 1);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Padding = new Padding(12, 0, 0, 0);
            btnSanPham.Radius = 30;
            btnSanPham.RectColor = Color.FromArgb(30, 30, 35);
            btnSanPham.Size = new Size(268, 80);
            btnSanPham.Symbol = 62096;
            btnSanPham.SymbolSize = 20;
            btnSanPham.TabIndex = 2;
            btnSanPham.Text = "SẢN PHẨM";
            btnSanPham.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnSanPham.Click += btnSanPham_Click;
            // 
            // btnDangXuat
            // 
            btnDangXuat.Anchor = AnchorStyles.Bottom;
            btnDangXuat.BackColor = Color.FromArgb(30, 30, 35);
            btnDangXuat.FillColor = Color.FromArgb(30, 30, 35);
            btnDangXuat.FillHoverColor = Color.FromArgb(248, 164, 175);
            btnDangXuat.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnDangXuat.Location = new Point(0, 843);
            btnDangXuat.MinimumSize = new Size(1, 1);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Padding = new Padding(12, 0, 0, 0);
            btnDangXuat.Radius = 30;
            btnDangXuat.RectColor = Color.FromArgb(30, 30, 35);
            btnDangXuat.Size = new Size(268, 80);
            btnDangXuat.Symbol = 61584;
            btnDangXuat.SymbolSize = 20;
            btnDangXuat.TabIndex = 8;
            btnDangXuat.Text = "ĐĂNG XUẤT";
            btnDangXuat.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // btnTaiKhoan
            // 
            btnTaiKhoan.BackColor = Color.FromArgb(30, 30, 35);
            btnTaiKhoan.FillColor = Color.FromArgb(30, 30, 35);
            btnTaiKhoan.FillHoverColor = Color.FromArgb(248, 164, 175);
            btnTaiKhoan.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnTaiKhoan.Location = new Point(0, 703);
            btnTaiKhoan.MinimumSize = new Size(1, 1);
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Padding = new Padding(12, 0, 0, 0);
            btnTaiKhoan.Radius = 30;
            btnTaiKhoan.RectColor = Color.FromArgb(30, 30, 35);
            btnTaiKhoan.Size = new Size(268, 80);
            btnTaiKhoan.Symbol = 61459;
            btnTaiKhoan.SymbolSize = 20;
            btnTaiKhoan.TabIndex = 7;
            btnTaiKhoan.Text = "CÀI ĐẶT";
            btnTaiKhoan.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // panelPhai
            // 
            panelPhai.BackColor = Color.FromArgb(30, 30, 35);
            panelPhai.Controls.Add(lblQuyenHan);
            panelPhai.Controls.Add(lblTenNguoiDung);
            panelPhai.Controls.Add(uiAvatar);
            panelPhai.Controls.Add(uiSymbolButtonThuNho);
            panelPhai.Controls.Add(uiSymbolButtonThoat);
            panelPhai.Controls.Add(monthCalendar1);
            panelPhai.Dock = DockStyle.Right;
            panelPhai.ForeColor = Color.FromArgb(30, 30, 35);
            panelPhai.Location = new Point(1052, 0);
            panelPhai.Name = "panelPhai";
            panelPhai.Size = new Size(318, 925);
            panelPhai.TabIndex = 2;
            // 
            // lblQuyenHan
            // 
            lblQuyenHan.BackColor = Color.Transparent;
            lblQuyenHan.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblQuyenHan.ForeColor = Color.FromArgb(128, 255, 128);
            lblQuyenHan.Location = new Point(61, 193);
            lblQuyenHan.Name = "lblQuyenHan";
            lblQuyenHan.Size = new Size(254, 32);
            lblQuyenHan.TabIndex = 13;
            lblQuyenHan.Text = "Name";
            lblQuyenHan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTenNguoiDung
            // 
            lblTenNguoiDung.BackColor = Color.Transparent;
            lblTenNguoiDung.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblTenNguoiDung.ForeColor = Color.Fuchsia;
            lblTenNguoiDung.Location = new Point(61, 161);
            lblTenNguoiDung.Name = "lblTenNguoiDung";
            lblTenNguoiDung.Size = new Size(254, 32);
            lblTenNguoiDung.TabIndex = 12;
            lblTenNguoiDung.Text = "Name";
            lblTenNguoiDung.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // uiAvatar
            // 
            uiAvatar.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiAvatar.Location = new Point(-10, 161);
            uiAvatar.MinimumSize = new Size(1, 1);
            uiAvatar.Name = "uiAvatar";
            uiAvatar.Size = new Size(80, 75);
            uiAvatar.TabIndex = 11;
            // 
            // uiSymbolButtonThuNho
            // 
            uiSymbolButtonThuNho.FillColor = Color.Transparent;
            uiSymbolButtonThuNho.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThuNho.Location = new Point(227, 22);
            uiSymbolButtonThuNho.MinimumSize = new Size(1, 1);
            uiSymbolButtonThuNho.Name = "uiSymbolButtonThuNho";
            uiSymbolButtonThuNho.RectColor = Color.Transparent;
            uiSymbolButtonThuNho.Size = new Size(33, 31);
            uiSymbolButtonThuNho.Symbol = 61544;
            uiSymbolButtonThuNho.TabIndex = 10;
            uiSymbolButtonThuNho.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThuNho.Click += uiSymbolButtonThuNho_Click;
            // 
            // uiSymbolButtonThoat
            // 
            uiSymbolButtonThoat.FillColor = Color.Transparent;
            uiSymbolButtonThoat.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThoat.Location = new Point(266, 22);
            uiSymbolButtonThoat.MinimumSize = new Size(1, 1);
            uiSymbolButtonThoat.Name = "uiSymbolButtonThoat";
            uiSymbolButtonThoat.RectColor = Color.Transparent;
            uiSymbolButtonThoat.Size = new Size(33, 31);
            uiSymbolButtonThoat.Symbol = 61453;
            uiSymbolButtonThoat.TabIndex = 9;
            uiSymbolButtonThoat.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiSymbolButtonThoat.Click += uiSymbolButtonThoat_Click;
            // 
            // monthCalendar1
            // 
            monthCalendar1.Location = new Point(0, 412);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 0;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(30, 30, 35);
            panelMain.Controls.Add(uC_Dashboard1);
            panelMain.Dock = DockStyle.Fill;
            panelMain.ForeColor = Color.FromArgb(30, 30, 35);
            panelMain.Location = new Point(268, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(784, 925);
            panelMain.TabIndex = 3;
            // 
            // uC_Dashboard1
            // 
            uC_Dashboard1.BackColor = Color.FromArgb(45, 45, 60);
            uC_Dashboard1.ForeColor = Color.FromArgb(45, 45, 60);
            uC_Dashboard1.Location = new Point(70, 106);
            uC_Dashboard1.Name = "uC_Dashboard1";
            uC_Dashboard1.Size = new Size(1258, 819);
            uC_Dashboard1.TabIndex = 0;
            // 
            // frmMain
            // 
            AllowShowTitle = false;
            BackColor = Color.FromArgb(30, 30, 35);
            ClientSize = new Size(1370, 925);
            Controls.Add(panelMain);
            Controls.Add(panelPhai);
            Controls.Add(panelMenu);
            Name = "frmMain";
            Padding = new Padding(0);
            RectColor = Color.FromArgb(30, 30, 35);
            ShowTitle = false;
            Text = "QUẢN LÝ BÁN HÀNG";
            ZoomScaleRect = new Rectangle(19, 19, 1200, 700);
            Load += frmMainAdmin_Load;
            panelMenu.ResumeLayout(false);
            panelPhai.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion


        private Sunny.UI.UIPanel panelMenu;
        private Sunny.UI.UISymbolButton btnDashborad;
        private Sunny.UI.UISymbolButton btnHoaDon;
        private Sunny.UI.UISymbolButton btnSanPham;
        private Sunny.UI.UISymbolButton btnKhachHang;
        private Sunny.UI.UISymbolButton btnNhapHang;
        private Sunny.UI.UISymbolButton btnNhanVien;
        private Sunny.UI.UISymbolButton btnTaiKhoan;
        private Sunny.UI.UISymbolButton btnDangXuat;
        private Panel panelPhai;
        private Panel panelMain;
        private MonthCalendar monthCalendar1;
        private UserControls.UC_Dashboard uC_Dashboard1;
        private Sunny.UI.UILedDisplay uiLedDisplay1;
        private Sunny.UI.UISymbolButton uiSymbolButtonThuNho;
        private Sunny.UI.UISymbolButton uiSymbolButtonThoat;
        private Sunny.UI.UISymbolButton btnThongKe;
        private Sunny.UI.UIAvatar uiAvatar;
        private Sunny.UI.UILabel lblTenNguoiDung;
        private Sunny.UI.UILabel lblQuyenHan;
    }
}