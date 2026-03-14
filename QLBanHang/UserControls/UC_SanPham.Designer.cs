namespace QLBanHang.UserControls
{
    partial class UC_SanPham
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            uiLabel1 = new Sunny.UI.UILabel();
            cboBoLoc = new Sunny.UI.UIComboBox();
            cboTimKiemTheo = new Sunny.UI.UIComboBox();
            btnThem = new Sunny.UI.UIButton();
            txtTimKiem = new Sunny.UI.UITextBox();
            flpDanhSachSP = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 163);
            uiLabel1.ForeColor = Color.White;
            uiLabel1.Location = new Point(56, 21);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(245, 50);
            uiLabel1.TabIndex = 0;
            uiLabel1.Text = "SẢN PHẨM";
            // 
            // cboBoLoc
            // 
            cboBoLoc.DataSource = null;
            cboBoLoc.FillColor = Color.White;
            cboBoLoc.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            cboBoLoc.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cboBoLoc.Items.AddRange(new object[] { "Tất cả" });
            cboBoLoc.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cboBoLoc.Location = new Point(66, 91);
            cboBoLoc.Margin = new Padding(4, 5, 4, 5);
            cboBoLoc.MinimumSize = new Size(63, 0);
            cboBoLoc.Name = "cboBoLoc";
            cboBoLoc.Padding = new Padding(0, 0, 30, 2);
            cboBoLoc.Radius = 20;
            cboBoLoc.RectColor = Color.FromArgb(255, 192, 192);
            cboBoLoc.Size = new Size(207, 41);
            cboBoLoc.SymbolSize = 24;
            cboBoLoc.TabIndex = 1;
            cboBoLoc.Text = "Tất cả";
            cboBoLoc.TextAlignment = ContentAlignment.MiddleLeft;
            cboBoLoc.Watermark = "";
            // 
            // cboTimKiemTheo
            // 
            cboTimKiemTheo.DataSource = null;
            cboTimKiemTheo.FillColor = Color.White;
            cboTimKiemTheo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            cboTimKiemTheo.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cboTimKiemTheo.Items.AddRange(new object[] { "Tên Sản Phẩm" });
            cboTimKiemTheo.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cboTimKiemTheo.Location = new Point(281, 91);
            cboTimKiemTheo.Margin = new Padding(4, 5, 4, 5);
            cboTimKiemTheo.MinimumSize = new Size(63, 0);
            cboTimKiemTheo.Name = "cboTimKiemTheo";
            cboTimKiemTheo.Padding = new Padding(0, 0, 30, 2);
            cboTimKiemTheo.Radius = 20;
            cboTimKiemTheo.RectColor = Color.FromArgb(255, 192, 192);
            cboTimKiemTheo.Size = new Size(164, 44);
            cboTimKiemTheo.SymbolSize = 24;
            cboTimKiemTheo.TabIndex = 2;
            cboTimKiemTheo.Text = "Tên SP";
            cboTimKiemTheo.TextAlignment = ContentAlignment.MiddleLeft;
            cboTimKiemTheo.Watermark = "";
            // 
            // btnThem
            // 
            btnThem.FillColor = Color.FromArgb(255, 192, 192);
            btnThem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnThem.ForeColor = Color.Black;
            btnThem.Location = new Point(1027, 91);
            btnThem.MinimumSize = new Size(1, 1);
            btnThem.Name = "btnThem";
            btnThem.Radius = 20;
            btnThem.Size = new Size(125, 44);
            btnThem.TabIndex = 3;
            btnThem.Text = "Thêm";
            btnThem.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnThem.Click += btnThem_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            txtTimKiem.Location = new Point(453, 91);
            txtTimKiem.Margin = new Padding(4, 5, 4, 5);
            txtTimKiem.MinimumSize = new Size(1, 16);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Padding = new Padding(5);
            txtTimKiem.Radius = 20;
            txtTimKiem.RectColor = Color.FromArgb(255, 192, 192);
            txtTimKiem.ShowText = false;
            txtTimKiem.Size = new Size(375, 44);
            txtTimKiem.TabIndex = 4;
            txtTimKiem.TextAlignment = ContentAlignment.MiddleLeft;
            txtTimKiem.Watermark = "Tìm Kiếm";
            // 
            // flpDanhSachSP
            // 
            flpDanhSachSP.AutoScroll = true;
            flpDanhSachSP.Location = new Point(66, 169);
            flpDanhSachSP.Name = "flpDanhSachSP";
            flpDanhSachSP.Padding = new Padding(40, 20, 0, 20);
            flpDanhSachSP.Size = new Size(1101, 567);
            flpDanhSachSP.TabIndex = 5;
            // 
            // UC_SanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(45, 45, 60);
            Controls.Add(flpDanhSachSP);
            Controls.Add(txtTimKiem);
            Controls.Add(cboBoLoc);
            Controls.Add(btnThem);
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
        private Sunny.UI.UIButton btnThem;
        private Sunny.UI.UITextBox txtTimKiem;
        private FlowLayoutPanel flpDanhSachSP;
    }
}
