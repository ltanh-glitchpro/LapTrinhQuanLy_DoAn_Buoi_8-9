using System;
using System.Drawing;
using System.Windows.Forms;
using Sunny.UI;
using QLBanHang.UserControls;

namespace QLBanHang.Forms
{
    public partial class frmMainAdmin : UIForm
    {
        private System.Windows.Forms.Timer marqueeTimer;
        private string marqueeText = string.Empty;
        private int marqueePos = 0;

        public frmMainAdmin()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            this.Style = UIStyle.Black;
        }

        private void frmMainAdmin_Load(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Dashboard());

            // initialize marquee for uiLedDisplay1
            if (uiLedDisplay1 != null)
            {
                // keep original text and add some spacing for smooth loop
                marqueeText = uiLedDisplay1.Text + "    ";
                marqueePos = 0;

                marqueeTimer = new System.Windows.Forms.Timer();
                marqueeTimer.Interval = 200; // ms, tweak for speed
                marqueeTimer.Tick += MarqueeTimer_Tick;
                marqueeTimer.Start();
            }
        }

        private void MarqueeTimer_Tick(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(marqueeText) || uiLedDisplay1 == null) return;

            marqueePos++;
            if (marqueePos >= marqueeText.Length) marqueePos = 0;

            // rotate text so it appears to scroll from right to left
            uiLedDisplay1.Text = marqueeText.Substring(marqueePos) + marqueeText.Substring(0, marqueePos);
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                // stop marquee timer
                if (marqueeTimer != null)
                {
                    marqueeTimer.Stop();
                    marqueeTimer.Tick -= MarqueeTimer_Tick;
                    marqueeTimer.Dispose();
                    marqueeTimer = null;
                }
                Close();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (marqueeTimer != null)
            {
                marqueeTimer.Stop();
                marqueeTimer.Tick -= MarqueeTimer_Tick;
                marqueeTimer.Dispose();
                marqueeTimer = null;
            }
            base.OnFormClosed(e);
        }
        private void LoadUserControl(UserControl uc)
        {
            panelMain.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            uc.Location = new Point((panelMain.Width - uc.Width) / 2, (panelMain.Height - uc.Height) / 2);
            uc.Anchor = AnchorStyles.None;
            panelMain.Controls.Add(uc);
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_DonHang());
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Dashboard());
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_SanPham());
        }

        private void uiSymbolButtonThuNho_Click(object sender, EventArgs e)
        {
            // thu nhỏ form về taskbar
            this.WindowState = FormWindowState.Minimized;
        }

        private void uiSymbolButtonThoat_Click(object sender, EventArgs e)
        {
            // hỏi người dùng có chắc muốn thoát không
            var res = MessageBox.Show("Bạn có chắc muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                // stop marquee timer
                if (marqueeTimer != null)
                {
                    marqueeTimer.Stop();
                    marqueeTimer.Tick -= MarqueeTimer_Tick;
                    marqueeTimer.Dispose();
                    marqueeTimer = null;
                }
                Application.Exit();
            }
        }
    }
}