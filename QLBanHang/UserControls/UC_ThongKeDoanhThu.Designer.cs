namespace QLBanHang.UserControls
{
    partial class UC_ThongKeDoanhThu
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            lblTitle = new Sunny.UI.UILabel();
            cboTieuChi = new Sunny.UI.UIComboBox();
            btnLoc = new Sunny.UI.UIButton();
            pnlDoanhThu = new Sunny.UI.UIPanel();
            lblDoanhThu = new Sunny.UI.UILabel();
            uiLabel1 = new Sunny.UI.UILabel();
            pnlLoiNhuan = new Sunny.UI.UIPanel();
            lblLoiNhuan = new Sunny.UI.UILabel();
            uiLabel3 = new Sunny.UI.UILabel();
            pnlDonHang = new Sunny.UI.UIPanel();
            lblSoDon = new Sunny.UI.UILabel();
            uiLabel5 = new Sunny.UI.UILabel();
            pnlSanPham = new Sunny.UI.UIPanel();
            lblSoSanPham = new Sunny.UI.UILabel();
            uiLabel7 = new Sunny.UI.UILabel();
            chartDoanhThu = new Sunny.UI.UIBarChart();
            dgvTopSanPham = new Sunny.UI.UIDataGridView();
            dtpTuNgay = new DateTimePicker();
            dtpDenNgay = new DateTimePicker();
            lblTuNgay = new Sunny.UI.UILabel();
            lblDenNgay = new Sunny.UI.UILabel();
            pnlDoanhThu.SuspendLayout();
            pnlLoiNhuan.SuspendLayout();
            pnlDonHang.SuspendLayout();
            pnlSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopSanPham).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(30, 7);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(424, 40);
            lblTitle.TabIndex = 10;
            lblTitle.Text = "THỐNG KÊ DOANH THU";
            // 
            // cboTieuChi
            // 
            cboTieuChi.DataSource = null;
            cboTieuChi.FillColor = Color.White;
            cboTieuChi.Font = new Font("Segoe UI", 12F);
            cboTieuChi.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cboTieuChi.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cboTieuChi.Location = new Point(30, 67);
            cboTieuChi.Margin = new Padding(4, 5, 4, 5);
            cboTieuChi.MinimumSize = new Size(63, 0);
            cboTieuChi.Name = "cboTieuChi";
            cboTieuChi.Padding = new Padding(0, 0, 30, 2);
            cboTieuChi.RectColor = SystemColors.ActiveCaption;
            cboTieuChi.Size = new Size(180, 40);
            cboTieuChi.SymbolSize = 24;
            cboTieuChi.TabIndex = 9;
            cboTieuChi.TextAlignment = ContentAlignment.MiddleLeft;
            cboTieuChi.Watermark = "";
            // 
            // btnLoc
            // 
            btnLoc.Cursor = Cursors.Hand;
            btnLoc.FillColor = Color.FromArgb(255, 170, 190);
            btnLoc.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnLoc.ForeColor = Color.Black;
            btnLoc.Location = new Point(953, 67);
            btnLoc.MinimumSize = new Size(1, 1);
            btnLoc.Name = "btnLoc";
            btnLoc.Radius = 20;
            btnLoc.Size = new Size(228, 40);
            btnLoc.TabIndex = 6;
            btnLoc.Text = "LỌC DỮ LIỆU";
            btnLoc.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            // 
            // pnlDoanhThu
            // 
            pnlDoanhThu.BackColor = Color.Transparent;
            pnlDoanhThu.Controls.Add(lblDoanhThu);
            pnlDoanhThu.Controls.Add(uiLabel1);
            pnlDoanhThu.FillColor = Color.FromArgb(30, 30, 35);
            pnlDoanhThu.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            pnlDoanhThu.Location = new Point(30, 117);
            pnlDoanhThu.Margin = new Padding(4, 5, 4, 5);
            pnlDoanhThu.MinimumSize = new Size(1, 1);
            pnlDoanhThu.Name = "pnlDoanhThu";
            pnlDoanhThu.Radius = 15;
            pnlDoanhThu.RectColor = Color.Transparent;
            pnlDoanhThu.Size = new Size(280, 120);
            pnlDoanhThu.TabIndex = 5;
            pnlDoanhThu.Text = null;
            pnlDoanhThu.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblDoanhThu
            // 
            lblDoanhThu.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblDoanhThu.ForeColor = Color.FromArgb(255, 170, 190);
            lblDoanhThu.Location = new Point(10, 63);
            lblDoanhThu.Name = "lblDoanhThu";
            lblDoanhThu.Size = new Size(260, 50);
            lblDoanhThu.TabIndex = 0;
            lblDoanhThu.Text = "0 VNĐ";
            // 
            // uiLabel1
            // 
            uiLabel1.Font = new Font("Segoe UI", 12F);
            uiLabel1.ForeColor = Color.LightGray;
            uiLabel1.Location = new Point(10, 10);
            uiLabel1.Name = "uiLabel1";
            uiLabel1.Size = new Size(260, 30);
            uiLabel1.TabIndex = 1;
            uiLabel1.Text = "💰 TỔNG DOANH THU";
            // 
            // pnlLoiNhuan
            // 
            pnlLoiNhuan.Controls.Add(lblLoiNhuan);
            pnlLoiNhuan.Controls.Add(uiLabel3);
            pnlLoiNhuan.FillColor = Color.FromArgb(30, 30, 35);
            pnlLoiNhuan.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            pnlLoiNhuan.Location = new Point(330, 117);
            pnlLoiNhuan.Margin = new Padding(4, 5, 4, 5);
            pnlLoiNhuan.MinimumSize = new Size(1, 1);
            pnlLoiNhuan.Name = "pnlLoiNhuan";
            pnlLoiNhuan.Radius = 15;
            pnlLoiNhuan.RectColor = Color.Transparent;
            pnlLoiNhuan.Size = new Size(280, 120);
            pnlLoiNhuan.TabIndex = 4;
            pnlLoiNhuan.Text = null;
            pnlLoiNhuan.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblLoiNhuan
            // 
            lblLoiNhuan.BackColor = Color.Transparent;
            lblLoiNhuan.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblLoiNhuan.ForeColor = Color.LimeGreen;
            lblLoiNhuan.Location = new Point(10, 63);
            lblLoiNhuan.Name = "lblLoiNhuan";
            lblLoiNhuan.Size = new Size(260, 50);
            lblLoiNhuan.TabIndex = 0;
            lblLoiNhuan.Text = "0 VNĐ";
            // 
            // uiLabel3
            // 
            uiLabel3.BackColor = Color.Transparent;
            uiLabel3.Font = new Font("Segoe UI", 12F);
            uiLabel3.ForeColor = Color.LightGray;
            uiLabel3.Location = new Point(10, 10);
            uiLabel3.Name = "uiLabel3";
            uiLabel3.Size = new Size(260, 30);
            uiLabel3.TabIndex = 1;
            uiLabel3.Text = "📈 LỢI NHUẬN THUẦN";
            // 
            // pnlDonHang
            // 
            pnlDonHang.Controls.Add(lblSoDon);
            pnlDonHang.Controls.Add(uiLabel5);
            pnlDonHang.FillColor = Color.FromArgb(30, 30, 35);
            pnlDonHang.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            pnlDonHang.Location = new Point(630, 117);
            pnlDonHang.Margin = new Padding(4, 5, 4, 5);
            pnlDonHang.MinimumSize = new Size(1, 1);
            pnlDonHang.Name = "pnlDonHang";
            pnlDonHang.Radius = 15;
            pnlDonHang.RectColor = Color.Transparent;
            pnlDonHang.Size = new Size(280, 120);
            pnlDonHang.TabIndex = 3;
            pnlDonHang.Text = null;
            pnlDonHang.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblSoDon
            // 
            lblSoDon.BackColor = Color.Transparent;
            lblSoDon.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblSoDon.ForeColor = Color.DeepSkyBlue;
            lblSoDon.Location = new Point(10, 63);
            lblSoDon.Name = "lblSoDon";
            lblSoDon.Size = new Size(260, 50);
            lblSoDon.TabIndex = 0;
            lblSoDon.Text = "0";
            // 
            // uiLabel5
            // 
            uiLabel5.BackColor = Color.Transparent;
            uiLabel5.Font = new Font("Segoe UI", 12F);
            uiLabel5.ForeColor = Color.LightGray;
            uiLabel5.Location = new Point(10, 10);
            uiLabel5.Name = "uiLabel5";
            uiLabel5.Size = new Size(260, 30);
            uiLabel5.TabIndex = 1;
            uiLabel5.Text = "📦 TỔNG SỐ ĐƠN HÀNG";
            // 
            // pnlSanPham
            // 
            pnlSanPham.Controls.Add(lblSoSanPham);
            pnlSanPham.Controls.Add(uiLabel7);
            pnlSanPham.FillColor = Color.FromArgb(30, 30, 35);
            pnlSanPham.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            pnlSanPham.Location = new Point(930, 117);
            pnlSanPham.Margin = new Padding(4, 5, 4, 5);
            pnlSanPham.MinimumSize = new Size(1, 1);
            pnlSanPham.Name = "pnlSanPham";
            pnlSanPham.Radius = 15;
            pnlSanPham.RectColor = Color.Transparent;
            pnlSanPham.Size = new Size(280, 120);
            pnlSanPham.TabIndex = 2;
            pnlSanPham.Text = null;
            pnlSanPham.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblSoSanPham
            // 
            lblSoSanPham.BackColor = Color.Transparent;
            lblSoSanPham.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblSoSanPham.ForeColor = Color.Gold;
            lblSoSanPham.Location = new Point(10, 63);
            lblSoSanPham.Name = "lblSoSanPham";
            lblSoSanPham.Size = new Size(260, 50);
            lblSoSanPham.TabIndex = 0;
            lblSoSanPham.Text = "0";
            // 
            // uiLabel7
            // 
            uiLabel7.BackColor = Color.Transparent;
            uiLabel7.Font = new Font("Segoe UI", 12F);
            uiLabel7.ForeColor = Color.LightGray;
            uiLabel7.Location = new Point(10, 10);
            uiLabel7.Name = "uiLabel7";
            uiLabel7.Size = new Size(260, 30);
            uiLabel7.TabIndex = 1;
            uiLabel7.Text = "\U0001f6d2 SẢN PHẨM ĐÃ BÁN";
            // 
            // chartDoanhThu
            // 
            chartDoanhThu.BackColor = Color.FromArgb(45, 45, 60);
            chartDoanhThu.Font = new Font("Segoe UI", 10F);
            chartDoanhThu.LegendFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            chartDoanhThu.Location = new Point(30, 261);
            chartDoanhThu.MinimumSize = new Size(1, 1);
            chartDoanhThu.Name = "chartDoanhThu";
            chartDoanhThu.RectColor = Color.FromArgb(255, 192, 255);
            chartDoanhThu.Size = new Size(780, 459);
            chartDoanhThu.SubFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            chartDoanhThu.TabIndex = 1;
            // 
            // dgvTopSanPham
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 243, 255);
            dgvTopSanPham.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvTopSanPham.BackgroundColor = Color.FromArgb(30, 30, 35);
            dgvTopSanPham.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvTopSanPham.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvTopSanPham.ColumnHeadersHeight = 32;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvTopSanPham.DefaultCellStyle = dataGridViewCellStyle3;
            dgvTopSanPham.EnableHeadersVisualStyles = false;
            dgvTopSanPham.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvTopSanPham.GridColor = Color.FromArgb(80, 160, 255);
            dgvTopSanPham.Location = new Point(830, 261);
            dgvTopSanPham.Name = "dgvTopSanPham";
            dgvTopSanPham.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvTopSanPham.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvTopSanPham.RowHeadersWidth = 51;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvTopSanPham.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvTopSanPham.SelectedIndex = -1;
            dgvTopSanPham.Size = new Size(380, 459);
            dgvTopSanPham.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvTopSanPham.TabIndex = 0;
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Font = new Font("Segoe UI", 7.8F);
            dtpTuNgay.Location = new Point(349, 70);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(203, 25);
            dtpTuNgay.TabIndex = 11;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Font = new Font("Segoe UI", 7.8F);
            dtpDenNgay.Location = new Point(708, 71);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(192, 25);
            dtpDenNgay.TabIndex = 12;
            // 
            // lblTuNgay
            // 
            lblTuNgay.BackColor = Color.Transparent;
            lblTuNgay.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblTuNgay.ForeColor = Color.FromArgb(255, 192, 128);
            lblTuNgay.Location = new Point(247, 71);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(99, 24);
            lblTuNgay.TabIndex = 13;
            lblTuNgay.Text = "TỪ NGÀY:";
            // 
            // lblDenNgay
            // 
            lblDenNgay.BackColor = Color.Transparent;
            lblDenNgay.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblDenNgay.ForeColor = Color.FromArgb(255, 192, 128);
            lblDenNgay.Location = new Point(588, 71);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(114, 24);
            lblDenNgay.TabIndex = 14;
            lblDenNgay.Text = "ĐẾN NGÀY:";
            // 
            // UC_ThongKeDoanhThu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(45, 45, 60);
            Controls.Add(lblDenNgay);
            Controls.Add(lblTuNgay);
            Controls.Add(dtpDenNgay);
            Controls.Add(dtpTuNgay);
            Controls.Add(dgvTopSanPham);
            Controls.Add(chartDoanhThu);
            Controls.Add(pnlSanPham);
            Controls.Add(pnlDonHang);
            Controls.Add(pnlLoiNhuan);
            Controls.Add(pnlDoanhThu);
            Controls.Add(btnLoc);
            Controls.Add(cboTieuChi);
            Controls.Add(lblTitle);
            Name = "UC_ThongKeDoanhThu";
            Size = new Size(1241, 758);
            Load += UC_ThongKeDoanhThu_Load;
            pnlDoanhThu.ResumeLayout(false);
            pnlLoiNhuan.ResumeLayout(false);
            pnlDonHang.ResumeLayout(false);
            pnlSanPham.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTopSanPham).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UILabel lblTitle;
        private Sunny.UI.UIComboBox cboTieuChi;
        private Sunny.UI.UIButton btnLoc;
        private Sunny.UI.UIPanel pnlDoanhThu;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel lblDoanhThu;
        private Sunny.UI.UIPanel pnlLoiNhuan;
        private Sunny.UI.UILabel lblLoiNhuan;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UIPanel pnlDonHang;
        private Sunny.UI.UILabel lblSoDon;
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UIPanel pnlSanPham;
        private Sunny.UI.UILabel lblSoSanPham;
        private Sunny.UI.UILabel uiLabel7;
        private Sunny.UI.UIBarChart chartDoanhThu;
        private Sunny.UI.UIDataGridView dgvTopSanPham;
        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private Sunny.UI.UILabel lblTuNgay;
        private Sunny.UI.UILabel lblDenNgay;
    }
}