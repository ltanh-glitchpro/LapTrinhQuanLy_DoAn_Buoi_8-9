namespace QLBanHang.UserControls
{
    partial class UC_Dashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelCard1 = new Panel();
            label1 = new Label();
            lblSoDon = new Label();
            panelCard2 = new Panel();
            label2 = new Label();
            lblDoanhThu = new Label();
            panelCard3 = new Panel();
            label3 = new Label();
            lblSoSP = new Label();
            lblTitle = new Label();
            uiPieChart1 = new Sunny.UI.UIPieChart();
            panelCard1.SuspendLayout();
            panelCard2.SuspendLayout();
            panelCard3.SuspendLayout();
            SuspendLayout();
            // 
            // panelCard1
            // 
            panelCard1.BackColor = Color.MediumPurple;
            panelCard1.Controls.Add(label1);
            panelCard1.Controls.Add(lblSoDon);
            panelCard1.Location = new Point(30, 80);
            panelCard1.Name = "panelCard1";
            panelCard1.Size = new Size(331, 120);
            panelCard1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Size = new Size(198, 25);
            label1.TabIndex = 0;
            label1.Text = "Số đơn bán trong ngày";
            // 
            // lblSoDon
            // 
            lblSoDon.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblSoDon.ForeColor = Color.White;
            lblSoDon.Location = new Point(20, 60);
            lblSoDon.Name = "lblSoDon";
            lblSoDon.Size = new Size(100, 43);
            lblSoDon.TabIndex = 1;
            lblSoDon.Text = "0";
            // 
            // panelCard2
            // 
            panelCard2.BackColor = Color.Orange;
            panelCard2.Controls.Add(label2);
            panelCard2.Controls.Add(lblDoanhThu);
            panelCard2.Location = new Point(449, 80);
            panelCard2.Name = "panelCard2";
            panelCard2.Size = new Size(331, 120);
            panelCard2.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(20, 20);
            label2.Name = "label2";
            label2.Size = new Size(140, 25);
            label2.TabIndex = 0;
            label2.Text = "Doanh thu ngày";
            // 
            // lblDoanhThu
            // 
            lblDoanhThu.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblDoanhThu.ForeColor = Color.White;
            lblDoanhThu.Location = new Point(20, 60);
            lblDoanhThu.Name = "lblDoanhThu";
            lblDoanhThu.Size = new Size(100, 43);
            lblDoanhThu.TabIndex = 1;
            lblDoanhThu.Text = "0 VNĐ";
            // 
            // panelCard3
            // 
            panelCard3.BackColor = Color.DeepSkyBlue;
            panelCard3.Controls.Add(label3);
            panelCard3.Controls.Add(lblSoSP);
            panelCard3.Location = new Point(868, 80);
            panelCard3.Name = "panelCard3";
            panelCard3.Size = new Size(331, 120);
            panelCard3.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(20, 20);
            label3.Name = "label3";
            label3.Size = new Size(202, 25);
            label3.TabIndex = 0;
            label3.Text = "Sản phẩm bán hôm nay";
            // 
            // lblSoSP
            // 
            lblSoSP.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblSoSP.ForeColor = Color.White;
            lblSoSP.Location = new Point(20, 60);
            lblSoSP.Name = "lblSoSP";
            lblSoSP.Size = new Size(100, 43);
            lblSoSP.TabIndex = 1;
            lblSoSP.Text = "0";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(30, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(218, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "TRANG CHỦ";
            // 
            // uiPieChart1
            // 
            uiPieChart1.BackColor = Color.FromArgb(45, 45, 60);
            uiPieChart1.FillColor = Color.SlateGray;
            uiPieChart1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiPieChart1.ForeColor = Color.FromArgb(45, 45, 60);
            uiPieChart1.LegendFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiPieChart1.Location = new Point(183, 355);
            uiPieChart1.MinimumSize = new Size(1, 1);
            uiPieChart1.Name = "uiPieChart1";
            uiPieChart1.Radius = 30;
            uiPieChart1.RectColor = Color.FromArgb(45, 45, 60);
            uiPieChart1.Size = new Size(862, 375);
            uiPieChart1.SubFont = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiPieChart1.TabIndex = 6;
            // 
            // UC_Dashboard
            // 
            BackColor = Color.FromArgb(45, 45, 60);
            Controls.Add(uiPieChart1);
            Controls.Add(lblTitle);
            Controls.Add(panelCard1);
            Controls.Add(panelCard2);
            Controls.Add(panelCard3);
            ForeColor = Color.FromArgb(45, 45, 60);
            Name = "UC_Dashboard";
            Size = new Size(1241, 758);
            Load += UC_Dashboard_Load;
            panelCard1.ResumeLayout(false);
            panelCard1.PerformLayout();
            panelCard2.ResumeLayout(false);
            panelCard2.PerformLayout();
            panelCard3.ResumeLayout(false);
            panelCard3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private Panel panelCard1;
        private Panel panelCard2;
        private Panel panelCard3;

        private Label lblTitle;

        private Label lblSoDon;
        private Label lblDoanhThu;
        private Label lblSoSP;

        private Label label1;
        private Label label2;
        private Label label3;
        private Sunny.UI.UIPieChart uiPieChart1;
    }
}