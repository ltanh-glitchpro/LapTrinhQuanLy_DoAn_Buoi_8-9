namespace QLBanHang.UserControls
{
    partial class UC_KhachHang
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            cbTimKiem = new Sunny.UI.UIComboBox();
            lblTitle = new Sunny.UI.UILabel();
            txtTimKiem = new Sunny.UI.UITextBox();
            btnThem = new Sunny.UI.UIButton();
            dgvKhachHang = new Sunny.UI.UIDataGridView();
            colSTT = new DataGridViewTextBoxColumn();
            colMaKhachHang = new DataGridViewTextBoxColumn();
            colHoTen = new DataGridViewTextBoxColumn();
            colDienThoai = new DataGridViewTextBoxColumn();
            colDiaChi = new DataGridViewTextBoxColumn();
            colDiemTichLuy = new DataGridViewTextBoxColumn();
            colHangThanhVien = new DataGridViewTextBoxColumn();
            colSoDonMua = new DataGridViewTextBoxColumn();
            colTongChiTieu = new DataGridViewTextBoxColumn();
            colChiTiet = new DataGridViewLinkColumn();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            SuspendLayout();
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
            cbTimKiem.TabIndex = 8;
            cbTimKiem.Text = "Họ tên";
            cbTimKiem.TextAlignment = ContentAlignment.MiddleLeft;
            cbTimKiem.Watermark = "";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(40, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(270, 50);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "KHÁCH HÀNG";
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
            txtTimKiem.TabIndex = 9;
            txtTimKiem.TextAlignment = ContentAlignment.MiddleLeft;
            txtTimKiem.Watermark = "Tìm kiếm";
            // 
            // btnThem
            // 
            btnThem.FillColor = Color.FromArgb(255, 150, 170);
            btnThem.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnThem.ForeColor = Color.Black;
            btnThem.Location = new Point(1105, 80);
            btnThem.MinimumSize = new Size(1, 1);
            btnThem.Name = "btnThem";
            btnThem.Radius = 15;
            btnThem.RectColor = Color.FromArgb(115, 179, 255);
            btnThem.Size = new Size(100, 44);
            btnThem.TabIndex = 10;
            btnThem.Text = "THÊM";
            btnThem.TipsFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnThem.Click += btnThem_Click;
            // 
            // dgvKhachHang
            // 
            dataGridViewCellStyle1.BackColor = Color.FromArgb(235, 243, 255);
            dgvKhachHang.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvKhachHang.BackgroundColor = Color.White;
            dgvKhachHang.BorderStyle = BorderStyle.None;
            dgvKhachHang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvKhachHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvKhachHang.ColumnHeadersHeight = 32;
            dgvKhachHang.Columns.AddRange(new DataGridViewColumn[] { colSTT, colMaKhachHang, colHoTen, colDienThoai, colDiaChi, colDiemTichLuy, colHangThanhVien, colSoDonMua, colTongChiTieu, colChiTiet });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvKhachHang.DefaultCellStyle = dataGridViewCellStyle3;
            dgvKhachHang.EnableHeadersVisualStyles = false;
            dgvKhachHang.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvKhachHang.GridColor = Color.FromArgb(255, 150, 170);
            dgvKhachHang.Location = new Point(40, 152);
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(235, 243, 255);
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(48, 48, 48);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(80, 160, 255);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvKhachHang.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvKhachHang.RowHeadersWidth = 51;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            dgvKhachHang.RowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvKhachHang.RowTemplate.Height = 35;
            dgvKhachHang.SelectedIndex = -1;
            dgvKhachHang.Size = new Size(1165, 560);
            dgvKhachHang.StripeOddColor = Color.FromArgb(235, 243, 255);
            dgvKhachHang.TabIndex = 6;
            dgvKhachHang.CellContentClick += dgvKhachHang_CellContentClick;
            // 
            // colSTT
            // 
            colSTT.DataPropertyName = "STT";
            colSTT.HeaderText = "STT";
            colSTT.MinimumWidth = 6;
            colSTT.Name = "colSTT";
            colSTT.Width = 50;
            // 
            // colMaKhachHang
            // 
            colMaKhachHang.DataPropertyName = "MaKhachHang";
            colMaKhachHang.HeaderText = "Mã KH";
            colMaKhachHang.MinimumWidth = 6;
            colMaKhachHang.Name = "colMaKhachHang";
            colMaKhachHang.Width = 125;
            // 
            // colHoTen
            // 
            colHoTen.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colHoTen.DataPropertyName = "HoTen";
            colHoTen.HeaderText = "Tên Khách Hàng";
            colHoTen.MinimumWidth = 6;
            colHoTen.Name = "colHoTen";
            // 
            // colDienThoai
            // 
            colDienThoai.DataPropertyName = "DienThoai";
            colDienThoai.HeaderText = "Số Điện Thoại";
            colDienThoai.MinimumWidth = 6;
            colDienThoai.Name = "colDienThoai";
            colDienThoai.Width = 125;
            // 
            // colDiaChi
            // 
            colDiaChi.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDiaChi.DataPropertyName = "DiaChi";
            colDiaChi.HeaderText = "Địa chỉ";
            colDiaChi.MinimumWidth = 6;
            colDiaChi.Name = "colDiaChi";
            // 
            // colDiemTichLuy
            // 
            colDiemTichLuy.DataPropertyName = "DiemTichLuy";
            colDiemTichLuy.HeaderText = "Điểm Tích Lũy";
            colDiemTichLuy.MinimumWidth = 6;
            colDiemTichLuy.Name = "colDiemTichLuy";
            colDiemTichLuy.Width = 125;
            // 
            // colHangThanhVien
            // 
            colHangThanhVien.DataPropertyName = "HangThanhVien";
            colHangThanhVien.HeaderText = "Hạng thành viên";
            colHangThanhVien.MinimumWidth = 6;
            colHangThanhVien.Name = "colHangThanhVien";
            colHangThanhVien.Width = 125;
            // 
            // colSoDonMua
            // 
            colSoDonMua.DataPropertyName = "SoDonMua";
            colSoDonMua.HeaderText = "Số đơn đã mua";
            colSoDonMua.MinimumWidth = 6;
            colSoDonMua.Name = "colSoDonMua";
            colSoDonMua.Width = 125;
            // 
            // colTongChiTieu
            // 
            colTongChiTieu.DataPropertyName = "TongChiTieu";
            colTongChiTieu.HeaderText = "Tổng chi tiêu";
            colTongChiTieu.MinimumWidth = 6;
            colTongChiTieu.Name = "colTongChiTieu";
            colTongChiTieu.Width = 125;
            // 
            // colChiTiet
            // 
            colChiTiet.DataPropertyName = "ChiTiet";
            colChiTiet.HeaderText = "Xem chi tiết";
            colChiTiet.MinimumWidth = 6;
            colChiTiet.Name = "colChiTiet";
            colChiTiet.UseColumnTextForLinkValue = true;
            colChiTiet.Width = 250;
            // 
            // UC_KhachHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(45, 45, 60);
            Controls.Add(cbTimKiem);
            Controls.Add(lblTitle);
            Controls.Add(txtTimKiem);
            Controls.Add(btnThem);
            Controls.Add(dgvKhachHang);
            Name = "UC_KhachHang";
            Size = new Size(1241, 758);
            Load += UC_KhachHang_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Sunny.UI.UIComboBox cbTimKiem;
        private Sunny.UI.UILabel lblTitle;
        private Sunny.UI.UITextBox txtTimKiem;
        private Sunny.UI.UIButton btnThem;
        private Sunny.UI.UIDataGridView dgvKhachHang;
        private DataGridViewTextBoxColumn colSTT;
        private DataGridViewTextBoxColumn colMaKhachHang;
        private DataGridViewTextBoxColumn colHoTen;
        private DataGridViewTextBoxColumn colDienThoai;
        private DataGridViewTextBoxColumn colDiaChi;
        private DataGridViewTextBoxColumn colDiemTichLuy;
        private DataGridViewTextBoxColumn colHangThanhVien;
        private DataGridViewTextBoxColumn colSoDonMua;
        private DataGridViewTextBoxColumn colTongChiTieu;
        private DataGridViewLinkColumn colChiTiet;
    }
}
