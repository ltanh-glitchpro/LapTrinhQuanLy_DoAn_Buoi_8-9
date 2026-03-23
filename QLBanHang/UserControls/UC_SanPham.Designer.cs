namespace QLBanHang.UserControls
{
    partial class UC_SanPham
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            uiLabel1 = new Sunny.UI.UILabel();
            cboBoLoc = new Sunny.UI.UIComboBox();
            cboTimKiemTheo = new Sunny.UI.UIComboBox();
            cboSapXep = new Sunny.UI.UIComboBox();
            txtTimKiem = new Sunny.UI.UITextBox();
            btnThem = new Sunny.UI.UISymbolButton();
            btnSua = new Sunny.UI.UISymbolButton();
            btnXoa = new Sunny.UI.UISymbolButton();
            flpDanhSachSP = new FlowLayoutPanel();
            uiLabel2 = new Sunny.UI.UILabel();
            uiLabel3 = new Sunny.UI.UILabel();
            uiLabel4 = new Sunny.UI.UILabel();
            SuspendLayout();
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 163);
            uiLabel1.ForeColor = Color.White;
            uiLabel1.Location = new Point(51, 34);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(314, 50);
            uiLabel1.TabIndex = 0;
            uiLabel1.Text = "🛍 SẢN PHẨM";
            // 
            // cboBoLoc
            // 
            cboBoLoc.DataSource = null;
            cboBoLoc.FillColor = Color.White;
            cboBoLoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cboBoLoc.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cboBoLoc.Items.AddRange(new object[] { "Tất cả trạng thái" });
            cboBoLoc.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cboBoLoc.Location = new Point(269, 125);
            cboBoLoc.Margin = new Padding(4, 5, 4, 5);
            cboBoLoc.MinimumSize = new Size(63, 0);
            cboBoLoc.Name = "cboBoLoc";
            cboBoLoc.Padding = new Padding(0, 0, 30, 2);
            cboBoLoc.Radius = 20;
            cboBoLoc.RectColor = Color.FromArgb(255, 192, 192);
            cboBoLoc.Size = new Size(187, 44);
            cboBoLoc.SymbolSize = 24;
            cboBoLoc.TabIndex = 1;
            cboBoLoc.Text = "Tất cả trạng thái";
            cboBoLoc.TextAlignment = ContentAlignment.MiddleLeft;
            cboBoLoc.Watermark = "";
            // 
            // cboTimKiemTheo
            // 
            cboTimKiemTheo.DataSource = null;
            cboTimKiemTheo.FillColor = Color.White;
            cboTimKiemTheo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cboTimKiemTheo.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cboTimKiemTheo.Items.AddRange(new object[] { "Tất cả" });
            cboTimKiemTheo.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cboTimKiemTheo.Location = new Point(66, 125);
            cboTimKiemTheo.Margin = new Padding(4, 5, 4, 5);
            cboTimKiemTheo.MinimumSize = new Size(63, 0);
            cboTimKiemTheo.Name = "cboTimKiemTheo";
            cboTimKiemTheo.Padding = new Padding(0, 0, 30, 2);
            cboTimKiemTheo.Radius = 20;
            cboTimKiemTheo.RectColor = Color.FromArgb(255, 192, 192);
            cboTimKiemTheo.Size = new Size(189, 44);
            cboTimKiemTheo.SymbolSize = 24;
            cboTimKiemTheo.TabIndex = 2;
            cboTimKiemTheo.Text = "Tất cả";
            cboTimKiemTheo.TextAlignment = ContentAlignment.MiddleLeft;
            cboTimKiemTheo.Watermark = "";
            // 
            // cboSapXep
            // 
            cboSapXep.DataSource = null;
            cboSapXep.FillColor = Color.White;
            cboSapXep.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            cboSapXep.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cboSapXep.Items.AddRange(new object[] { "Mới nhất", "Cũ nhất", "Giá tăng dần", "Giá giảm dần", "Tên A-Z" });
            cboSapXep.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cboSapXep.Location = new Point(473, 125);
            cboSapXep.Margin = new Padding(4, 5, 4, 5);
            cboSapXep.MinimumSize = new Size(63, 0);
            cboSapXep.Name = "cboSapXep";
            cboSapXep.Padding = new Padding(0, 0, 30, 2);
            cboSapXep.Radius = 20;
            cboSapXep.RectColor = Color.FromArgb(255, 192, 192);
            cboSapXep.Size = new Size(209, 44);
            cboSapXep.SymbolSize = 24;
            cboSapXep.TabIndex = 3;
            cboSapXep.Text = "Mới nhất";
            cboSapXep.TextAlignment = ContentAlignment.MiddleLeft;
            cboSapXep.Watermark = "Sắp xếp theo";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            txtTimKiem.Location = new Point(764, 76);
            txtTimKiem.Margin = new Padding(4, 5, 4, 5);
            txtTimKiem.MinimumSize = new Size(1, 16);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Padding = new Padding(5);
            txtTimKiem.Radius = 20;
            txtTimKiem.RectColor = Color.FromArgb(255, 192, 192);
            txtTimKiem.ShowText = false;
            txtTimKiem.Size = new Size(403, 44);
            txtTimKiem.Symbol = 61442;
            txtTimKiem.TabIndex = 4;
            txtTimKiem.TextAlignment = ContentAlignment.MiddleLeft;
            txtTimKiem.Watermark = "Tìm Kiếm (F3)";
            // 
            // btnThem
            // 
            btnThem.FillColor = Color.FromArgb(255, 170, 190);
            btnThem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnThem.ForeColor = Color.Black;
            btnThem.Location = new Point(1040, 125);
            btnThem.MinimumSize = new Size(1, 1);
            btnThem.Name = "btnThem";
            btnThem.Radius = 20;
            btnThem.Size = new Size(127, 44);
            btnThem.Symbol = 61543;
            btnThem.SymbolColor = Color.Black;
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.FillColor = Color.FromArgb(255, 224, 150);
            btnSua.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnSua.ForeColor = Color.Black;
            btnSua.Location = new Point(901, 126);
            btnSua.MinimumSize = new Size(1, 1);
            btnSua.Name = "btnSua";
            btnSua.Radius = 20;
            btnSua.Size = new Size(127, 44);
            btnSua.Symbol = 61508;
            btnSua.SymbolColor = Color.Black;
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            btnSua.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.FillColor = Color.FromArgb(255, 99, 132);
            btnXoa.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnXoa.Location = new Point(764, 126);
            btnXoa.MinimumSize = new Size(1, 1);
            btnXoa.Name = "btnXoa";
            btnXoa.Radius = 20;
            btnXoa.Size = new Size(127, 44);
            btnXoa.Symbol = 61460;
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xóa";
            btnXoa.TipsFont = new Font("Microsoft Sans Serif", 9F);
            btnXoa.Click += btnXoa_Click;
            // 
            // flpDanhSachSP
            // 
            flpDanhSachSP.AutoScroll = true;
            flpDanhSachSP.BackColor = Color.FromArgb(45, 45, 60);
            flpDanhSachSP.Location = new Point(66, 193);
            flpDanhSachSP.Name = "flpDanhSachSP";
            flpDanhSachSP.Padding = new Padding(40, 20, 0, 20);
            flpDanhSachSP.Size = new Size(1101, 543);
            flpDanhSachSP.TabIndex = 8;
            // 
            // uiLabel2
            // 
            uiLabel2.BackColor = Color.Transparent;
            uiLabel2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel2.ForeColor = Color.FromArgb(128, 255, 128);
            uiLabel2.Location = new Point(269, 99);
            uiLabel2.Name = "uiLabel2";
            uiLabel2.Size = new Size(173, 24);
            uiLabel2.TabIndex = 9;
            uiLabel2.Text = "Lọc theo trạng thái:";
            uiLabel2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiLabel3
            // 
            uiLabel3.BackColor = Color.Transparent;
            uiLabel3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel3.ForeColor = Color.FromArgb(255, 128, 0);
            uiLabel3.Location = new Point(66, 99);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(140, 25);
            uiLabel3.TabIndex = 10;
            uiLabel3.Text = "Tìm kiếm theo:";
            uiLabel3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uiLabel4
            // 
            uiLabel4.BackColor = Color.Transparent;
            uiLabel4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            uiLabel4.ForeColor = Color.FromArgb(192, 192, 0);
            uiLabel4.Location = new Point(473, 97);
            uiLabel4.Name = "uiLabel4";
            uiLabel4.Size = new Size(124, 26);
            uiLabel4.TabIndex = 11;
            uiLabel4.Text = "Sắp xếp theo:";
            uiLabel4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // UC_SanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(45, 45, 60);
            Controls.Add(uiLabel4);
            Controls.Add(uiLabel3);
            Controls.Add(uiLabel2);
            Controls.Add(cboBoLoc);
            Controls.Add(flpDanhSachSP);
            Controls.Add(txtTimKiem);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(cboSapXep);
            Controls.Add(cboTimKiemTheo);
            Controls.Add(uiLabel1);
            Name = "UC_SanPham";
            Size = new Size(1241, 758);
            Load += UC_SanPham_Load;
            Resize += UC_SanPham_Resize;
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UIComboBox cboBoLoc;
        private Sunny.UI.UIComboBox cboTimKiemTheo;
        private Sunny.UI.UIComboBox cboSapXep;
        private Sunny.UI.UITextBox txtTimKiem;
        private Sunny.UI.UISymbolButton btnThem;
        private Sunny.UI.UISymbolButton btnSua;
        private Sunny.UI.UISymbolButton btnXoa;
        private System.Windows.Forms.FlowLayoutPanel flpDanhSachSP;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel4;
    }
}