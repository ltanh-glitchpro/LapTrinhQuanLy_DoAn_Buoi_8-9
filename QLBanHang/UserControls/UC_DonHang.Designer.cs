namespace QLBanHang.UserControls
{
    partial class UC_DonHang
    {
        private Sunny.UI.UILabel lblTongDon;
        private Sunny.UI.UILabel lblTongDoanhThu;
        private System.ComponentModel.IContainer components = null;
        private Sunny.UI.UILabel lblTitle;
        private Sunny.UI.UIComboBox cbTimKiem;
        private Sunny.UI.UITextBox txtTimKiem;
        private Sunny.UI.UIButton btnTao;
        private Sunny.UI.UIPanel panelContainer;
        private Sunny.UI.UIDropDownStyle comboBoxStyle;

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
            lblTongDon = new Sunny.UI.UILabel();
            lblTongDoanhThu = new Sunny.UI.UILabel();
            lblTitle = new Sunny.UI.UILabel();
            cbTimKiem = new Sunny.UI.UIComboBox();
            txtTimKiem = new Sunny.UI.UITextBox();
            btnTao = new Sunny.UI.UIButton();
            panelContainer = new Sunny.UI.UIPanel();
            dgvHoaDon = new Sunny.UI.UIDataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            XemChiTiet = new DataGridViewLinkColumn();
            panelContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            SuspendLayout();
            // 
            // lblTongDon
            // 
            lblTongDon.AutoSize = true;
            lblTongDon.BackColor = Color.Transparent;
            lblTongDon.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongDon.ForeColor = Color.Gold;
            lblTongDon.Location = new Point(40, 680);
            lblTongDon.Name = "lblTongDon";
            lblTongDon.Size = new Size(127, 28);
            lblTongDon.TabIndex = 0;
            lblTongDon.Text = "Tổng đơn: 0";
            // 
            // lblTongDoanhThu
            // 
            lblTongDoanhThu.AutoSize = true;
            lblTongDoanhThu.BackColor = Color.Transparent;
            lblTongDoanhThu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongDoanhThu.ForeColor = Color.Gold;
            lblTongDoanhThu.Location = new Point(250, 680);
            lblTongDoanhThu.Name = "lblTongDoanhThu";
            lblTongDoanhThu.Size = new Size(236, 28);
            lblTongDoanhThu.TabIndex = 1;
            lblTongDoanhThu.Text = "Tổng doanh thu: 0 VND";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(40, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(226, 50);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "ĐƠN HÀNG";
            // 
            // cbTimKiem
            // 
            cbTimKiem.BackColor = Color.FromArgb(45, 45, 60);
            cbTimKiem.DataSource = null;
            cbTimKiem.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDownList;
            cbTimKiem.FillColor = Color.White;
            cbTimKiem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            cbTimKiem.ForeColor = Color.Black;
            cbTimKiem.ItemHoverColor = Color.FromArgb(155, 200, 255);
            cbTimKiem.Items.AddRange(new object[] { "Họ tên" });
            cbTimKiem.ItemSelectForeColor = Color.FromArgb(235, 243, 255);
            cbTimKiem.Location = new Point(41, 80);
            cbTimKiem.Margin = new Padding(4, 5, 4, 5);
            cbTimKiem.MinimumSize = new Size(63, 0);
            cbTimKiem.Name = "cbTimKiem";
            cbTimKiem.Padding = new Padding(0, 0, 30, 2);
            cbTimKiem.Radius = 15;
            cbTimKiem.RectColor = Color.FromArgb(255, 150, 170);
            cbTimKiem.Size = new Size(225, 44);
            cbTimKiem.SymbolSize = 24;
            cbTimKiem.TabIndex = 3;
            cbTimKiem.Text = "Họ tên";
            cbTimKiem.TextAlignment = ContentAlignment.MiddleLeft;
            cbTimKiem.Watermark = "";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            txtTimKiem.Location = new Point(300, 80);
            txtTimKiem.Margin = new Padding(4, 5, 4, 5);
            txtTimKiem.MinimumSize = new Size(1, 16);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Padding = new Padding(5);
            txtTimKiem.Radius = 15;
            txtTimKiem.RectColor = Color.FromArgb(255, 150, 170);
            txtTimKiem.ShowText = false;
            txtTimKiem.Size = new Size(350, 44);
            txtTimKiem.TabIndex = 4;
            txtTimKiem.TextAlignment = ContentAlignment.MiddleLeft;
            txtTimKiem.Watermark = "Tìm kiếm";
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // btnTao
            // 
            btnTao.FillColor = Color.FromArgb(255, 150, 170);
            btnTao.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnTao.ForeColor = Color.Black;
            btnTao.Location = new Point(1105, 80);
            btnTao.MinimumSize = new Size(1, 1);
            btnTao.Name = "btnTao";
            btnTao.Radius = 15;
            btnTao.RectColor = Color.FromArgb(115, 179, 255);
            btnTao.Size = new Size(100, 44);
            btnTao.TabIndex = 5;
            btnTao.Text = "TẠO";
            btnTao.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnTao.Click += btnTao_Click;
            // 
            // panelContainer
            // 
            panelContainer.Controls.Add(dgvHoaDon);
            panelContainer.FillColor = Color.White;
            panelContainer.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            panelContainer.Location = new Point(40, 140);
            panelContainer.Margin = new Padding(4, 5, 4, 5);
            panelContainer.MinimumSize = new Size(1, 1);
            panelContainer.Name = "panelContainer";
            panelContainer.Radius = 20;
            panelContainer.Size = new Size(1165, 520);
            panelContainer.TabIndex = 6;
            panelContainer.Text = null;
            panelContainer.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // dgvHoaDon
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 243, 255);
            dgvHoaDon.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvHoaDon.BackgroundColor = Color.White;
            dgvHoaDon.BorderStyle = BorderStyle.None;
            dgvHoaDon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvHoaDon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvHoaDon.ColumnHeadersHeight = 32;
            dgvHoaDon.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8, XemChiTiet });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvHoaDon.DefaultCellStyle = dataGridViewCellStyle3;
            dgvHoaDon.Dock = DockStyle.Fill;
            dgvHoaDon.EnableHeadersVisualStyles = false;
            dgvHoaDon.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvHoaDon.GridColor = Color.FromArgb(255, 150, 170);
            dgvHoaDon.Location = new Point(0, 0);
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvHoaDon.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvHoaDon.RowHeadersWidth = 51;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvHoaDon.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvHoaDon.RowTemplate.Height = 35;
            dgvHoaDon.SelectedIndex = -1;
            dgvHoaDon.Size = new Size(1165, 520);
            dgvHoaDon.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvHoaDon.TabIndex = 1;
            dgvHoaDon.CellContentClick += dgvHoaDon_CellContentClick;
            dgvHoaDon.CellDoubleClick += dgvHoaDon_CellDoubleClick;
            dgvHoaDon.CellMouseClick += dgvHoaDon_CellMouseClick;
            dgvHoaDon.KeyDown += dgvHoaDon_KeyDown;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "STT";
            dataGridViewTextBoxColumn1.MinimumWidth = 6;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.Width = 50;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Mã HĐ";
            dataGridViewTextBoxColumn2.MinimumWidth = 6;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.Width = 125;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Ngày bán";
            dataGridViewTextBoxColumn3.MinimumWidth = 6;
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.Width = 125;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Khách hàng";
            dataGridViewTextBoxColumn4.MinimumWidth = 6;
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.Width = 125;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Nhân viên";
            dataGridViewTextBoxColumn5.MinimumWidth = 6;
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.Width = 125;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Thanh toán";
            dataGridViewTextBoxColumn6.MinimumWidth = 6;
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.Width = 125;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Khuyến mãi";
            dataGridViewTextBoxColumn7.MinimumWidth = 6;
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.Width = 125;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.HeaderText = "Tổng tiền";
            dataGridViewTextBoxColumn8.MinimumWidth = 6;
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.Width = 125;
            // 
            // XemChiTiet
            // 
            XemChiTiet.DataPropertyName = "XemChiTiet";
            XemChiTiet.HeaderText = "Chi Tiết";
            XemChiTiet.MinimumWidth = 6;
            XemChiTiet.Name = "XemChiTiet";
            XemChiTiet.Width = 125;
            // 
            // UC_DonHang
            // 
            BackColor = Color.FromArgb(45, 45, 60);
            Controls.Add(cbTimKiem);
            Controls.Add(lblTongDon);
            Controls.Add(lblTongDoanhThu);
            Controls.Add(lblTitle);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTao);
            Controls.Add(panelContainer);
            FillColor = Color.FromArgb(45, 45, 60);
            ForeColor = Color.FromArgb(45, 45, 60);
            Name = "UC_DonHang";
            Radius = 25;
            RectColor = Color.FromArgb(45, 45, 60);
            Size = new Size(1241, 758);
            Load += UC_DonHang_Load;
            panelContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private Sunny.UI.UIDataGridView dgvHoaDon;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewLinkColumn XemChiTiet;
    }
}