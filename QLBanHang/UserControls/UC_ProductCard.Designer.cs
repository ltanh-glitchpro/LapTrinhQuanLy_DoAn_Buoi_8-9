namespace QLBanHang.UserControls
{
    partial class UC_ProductCard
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
            uiPanel1 = new Sunny.UI.UIPanel();
            uiLinklblXemchitiet = new Sunny.UI.UILinkLabel();
            lblGiaBan = new Sunny.UI.UILabel();
            lblTenSP = new Sunny.UI.UILabel();
            pictureBox1 = new PictureBox();
            uiPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // uiPanel1
            // 
            uiPanel1.BackColor = Color.FromArgb(45, 45, 60);
            uiPanel1.Controls.Add(uiLinklblXemchitiet);
            uiPanel1.Controls.Add(lblGiaBan);
            uiPanel1.Controls.Add(lblTenSP);
            uiPanel1.Controls.Add(pictureBox1);
            uiPanel1.Dock = DockStyle.Fill;
            uiPanel1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiPanel1.Location = new Point(0, 0);
            uiPanel1.Margin = new Padding(4, 5, 4, 5);
            uiPanel1.MinimumSize = new Size(1, 1);
            uiPanel1.Name = "uiPanel1";
            uiPanel1.Radius = 20;
            uiPanel1.RectColor = Color.White;
            uiPanel1.Size = new Size(200, 276);
            uiPanel1.TabIndex = 0;
            uiPanel1.Text = null;
            uiPanel1.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // uiLinklblXemchitiet
            // 
            uiLinklblXemchitiet.ActiveLinkColor = Color.Black;
            uiLinklblXemchitiet.BackColor = Color.Transparent;
            uiLinklblXemchitiet.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            uiLinklblXemchitiet.ForeColor = Color.FromArgb(48, 48, 48);
            uiLinklblXemchitiet.LinkBehavior = LinkBehavior.AlwaysUnderline;
            uiLinklblXemchitiet.Location = new Point(37, 236);
            uiLinklblXemchitiet.Name = "uiLinklblXemchitiet";
            uiLinklblXemchitiet.Size = new Size(125, 29);
            uiLinklblXemchitiet.TabIndex = 3;
            uiLinklblXemchitiet.TabStop = true;
            uiLinklblXemchitiet.Text = "Xem Chi Tiết";
            uiLinklblXemchitiet.TextAlign = ContentAlignment.MiddleCenter;
            uiLinklblXemchitiet.VisitedLinkColor = Color.FromArgb(230, 80, 80);
            // 
            // lblGiaBan
            // 
            lblGiaBan.BackColor = Color.Transparent;
            lblGiaBan.Font = new Font("Segoe UI", 10.2F);
            lblGiaBan.ForeColor = Color.FromArgb(48, 48, 48);
            lblGiaBan.Location = new Point(3, 207);
            lblGiaBan.Name = "lblGiaBan";
            lblGiaBan.Size = new Size(194, 29);
            lblGiaBan.TabIndex = 2;
            lblGiaBan.Text = "uiLabel1";
            lblGiaBan.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTenSP
            // 
            lblTenSP.BackColor = Color.Transparent;
            lblTenSP.Font = new Font("Segoe UI", 10.2F);
            lblTenSP.ForeColor = Color.FromArgb(48, 48, 48);
            lblTenSP.Location = new Point(3, 178);
            lblTenSP.Name = "lblTenSP";
            lblTenSP.Size = new Size(194, 29);
            lblTenSP.TabIndex = 1;
            lblTenSP.Text = "uiLabel1";
            lblTenSP.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Location = new Point(18, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(164, 149);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // UC_ProductCard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(45, 45, 60);
            Controls.Add(uiPanel1);
            Name = "UC_ProductCard";
            Size = new Size(200, 276);
            uiPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UILabel lblTenSP;
        private PictureBox pictureBox1;
        private Sunny.UI.UILabel lblGiaBan;
        private Sunny.UI.UILinkLabel uiLinklblXemchitiet;
    }
}
