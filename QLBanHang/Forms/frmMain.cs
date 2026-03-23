using System;
using System.Drawing;
using System.Windows.Forms;
using Sunny.UI;
using QLBanHang.UserControls;
using System.Drawing.Drawing2D;

namespace QLBanHang.Forms
{
    public partial class frmMain : UIForm
    {// =========================================================
        // 1. BIẾN LƯU THÔNG TIN NGƯỜI ĐĂNG NHẬP (TRUY CẬP MỌI NƠI)
        // =========================================================
        public static int MaNhanVienDangNhap = 1;
        public static string TenNhanVienDangNhap = "";
        public static string QuyenHanDangNhap = ""; // <-- THÊM BIẾN MỚI NÀY

        private System.Windows.Forms.Timer marqueeTimer;
        private string marqueeText = string.Empty;
        private int marqueePos = 0;
        private Sunny.UI.UIContextMenuStrip menuThongKe;
        public frmMain()
        {
            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            this.Style = UIStyle.Black;
            // 2. Gọi hàm khởi tạo Menu khi Form vừa chạy
            TaoMenuThongKe();

            // 3. Đăng ký sự kiện Click cho nút Thống kê (phòng hờ bạn chưa click đúp bên Designer)
            btnThongKe.Click += btnThongKe_Click;

            // =========================================================
            // GẮN THÔNG TIN LÊN 2 LABEL RIÊNG BIỆT CHO ĐẸP
            // =========================================================
            lblTenNguoiDung.Text = TenNhanVienDangNhap;

            // (Lưu ý: Đảm bảo bạn đã kéo thả và đặt tên 1 label là lblQuyenHan bên giao diện nhé)
            if (lblQuyenHan != null)
            {
                lblQuyenHan.Text = QuyenHanDangNhap;
            }
        }
        // =========================================================
        // HÀM TẠO GIAO DIỆN DROP-DOWN MENU CHO NÚT THỐNG KÊ
        // =========================================================
        private void TaoMenuThongKe()
        {
            menuThongKe = new Sunny.UI.UIContextMenuStrip();
            menuThongKe.Font = new Font("Segoe UI", 12F, FontStyle.Bold); // In đậm chữ cho nổi bật
            menuThongKe.MinimumSize = new Size(btnThongKe.Width, 0);

            // 1. Cấu hình cơ bản
            menuThongKe.BackColor = Color.FromArgb(45, 45, 60);
            menuThongKe.ShowImageMargin = false;

            // 2. GẮN BỘ VẼ GIAO DIỆN MỚI (BO GÓC HOVER + CĂN GIỮA CHỮ)
            menuThongKe.Renderer = new RoundedMenuRenderer(new DarkMenuColorTable());

            // 3. Bo góc khung Menu tổng
            menuThongKe.Opening += (s, e) =>
            {
                int radius = 15;
                var path = new GraphicsPath();
                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(menuThongKe.Width - radius, 0, radius, radius, 270, 90);
                path.AddArc(menuThongKe.Width - radius, menuThongKe.Height - radius, radius, radius, 0, 90);
                path.AddArc(0, menuThongKe.Height - radius, radius, radius, 90, 90);
                path.CloseFigure();
                menuThongKe.Region = new Region(path);
            };

            // 4. Hàm tạo nút (Ép kích thước để có thể căn giữa)
            ToolStripMenuItem TaoNut(string text)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(text);
                item.AutoSize = false; // Tắt tự động co giãn
                item.Size = new Size(btnThongKe.Width, 45); // Ép chiều ngang bằng thanh menu, chiều cao 45 cho rộng rãi
                return item;
            }

            // Tạo các nút
            ToolStripMenuItem itemDoanhThu = TaoNut("Thống kê Doanh thu");
            itemDoanhThu.Click += (s, e) =>
            {
                SetActiveButton(btnThongKe);
                //Gắn UserControl Thống Kê Doanh Thu vào Panel chính khi bấm vào nút này
                LoadUserControl(new UC_ThongKeDoanhThu());
            };

            ToolStripMenuItem itemSanPham = TaoNut("Thống kê Sản phẩm");
            itemSanPham.Click += (s, e) => { SetActiveButton(btnThongKe); MessageBox.Show("Mở Thống Kê Sản Phẩm"); };

            ToolStripMenuItem itemKhachHang = TaoNut("Thống kê Khách hàng");
            itemKhachHang.Click += (s, e) => { SetActiveButton(btnThongKe); MessageBox.Show("Mở Thống Kê Khách Hàng"); };

            ToolStripMenuItem itemNhanVien = TaoNut("Thống kê Nhân viên");
            itemNhanVien.Click += (s, e) => { SetActiveButton(btnThongKe); MessageBox.Show("Mở Thống Kê Nhân Viên"); };

            // Nhét vào Menu
            menuThongKe.Items.Add(itemDoanhThu);
            menuThongKe.Items.Add(new ToolStripSeparator());
            menuThongKe.Items.Add(itemSanPham);
            menuThongKe.Items.Add(new ToolStripSeparator());
            menuThongKe.Items.Add(itemKhachHang);
            menuThongKe.Items.Add(new ToolStripSeparator());
            menuThongKe.Items.Add(itemNhanVien);
        }

        // =========================================================
        // SỰ KIỆN KHI BẤM VÀO NÚT THỐNG KÊ BÊN TRÁI MÀN HÌNH
        // =========================================================
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnThongKe);

            // THAY ĐỔI LỚN NHẤT NẰM Ở ĐÂY: 
            // Tọa độ mới X = 0 (Sát lề trái), Y = btnThongKe.Height (Ngay dưới đáy nút Thống kê)
            menuThongKe.Show(btnThongKe, new Point(0, btnThongKe.Height));
        }

        private void frmMainAdmin_Load(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Dashboard());
            SetActiveButton(btnDashborad);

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
        // ========================================================
        // HÀM LÀM NỔI BẬT NÚT ĐANG ĐƯỢC CHỌN (ACTIVE BUTTON)
        // ========================================================
        private void SetActiveButton(UISymbolButton activeButton)
        {
            // 1. Duyệt qua tất cả các nút trong menu bên trái
            foreach (Control ctrl in panelMenu.Controls)
            {
                if (ctrl is UISymbolButton btn)
                {
                    // Trả tất cả các nút về màu nền xám đen mặc định
                    btn.FillColor = Color.FromArgb(30, 30, 35);
                }
            }

            // 2. Tô màu Hồng cho nút đang được click
            if (activeButton != null)
            {
                activeButton.FillColor = Color.FromArgb(248, 164, 175); // Màu hồng pastel
            }
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_DonHang());
            SetActiveButton(btnHoaDon);
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_Dashboard());
            SetActiveButton(btnDashborad);
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_SanPham());
            SetActiveButton(btnSanPham);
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

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_KhachHang());
            SetActiveButton(btnKhachHang);
        }

        private void btnNhapHang_Click(object sender, EventArgs e)
        {
            LoadUserControl(new UC_NhapKho());
            SetActiveButton(btnNhapHang);
        }
    }
    // =========================================================================
    // CLASS QUẢN LÝ VẼ MENU CUSTOM (CĂN GIỮA + BO GÓC HOVER)
    // =========================================================================
    public class RoundedMenuRenderer : ToolStripProfessionalRenderer
    {
        public RoundedMenuRenderer(ProfessionalColorTable table) : base(table) { }

        // 1. Vẽ nền khi Hover (Bo góc thay vì Vuông)
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item is ToolStripMenuItem && e.Item.Selected)
            {
                // Tạo một hình chữ nhật thụt vào 4 pixel để góc bo không bị chạm sát lề menu
                Rectangle rect = new Rectangle(4, 2, e.Item.Width - 8, e.Item.Height - 4);
                int radius = 12; // Độ bo tròn của vùng Hover (Càng to càng tròn)

                using (GraphicsPath path = new GraphicsPath())
                {
                    int d = radius * 2;
                    path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                    path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                    path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                    path.CloseFigure();

                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; // Chống răng cưa cho mượt

                    // Bôi nền màu hồng khi Hover
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(255, 170, 190)))
                    {
                        e.Graphics.FillPath(brush, path);
                    }
                }
            }
            else
            {
                // Giữ nguyên nền tối mặc định nếu không Rê chuột
                base.OnRenderMenuItemBackground(e);
            }
        }

        // 2. Vẽ chữ căn giữa tuyệt đối và tự động đổi màu
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e.Item is ToolStripMenuItem)
            {
                // Chuột vào -> Chữ Đen. Chuột ra -> Chữ Trắng
                e.TextColor = e.Item.Selected ? Color.Black : Color.White;

                // Xác định không gian để căn giữa
                Rectangle textRect = new Rectangle(0, 0, e.Item.Width, e.Item.Height);

                // Vẽ chữ căn giữa hoàn hảo
                TextRenderer.DrawText(e.Graphics, e.Text, e.TextFont, textRect, e.TextColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            else
            {
                base.OnRenderItemText(e);
            }
        }
    }
    // =========================================================================
    // CLASS QUẢN LÝ MÀU SẮC CHO MENU (CUSTOM THEO DARK THEME CỦA ĐỒ ÁN)
    // =========================================================================
    public class DarkMenuColorTable : ProfessionalColorTable
    {
        // Màu nền chung
        public override Color ToolStripDropDownBackground => Color.FromArgb(45, 45, 60);
        // Màu viền (cho tiệp với màu nền)
        public override Color MenuBorder => Color.FromArgb(45, 45, 60);
        // Màu nền khi rê chuột vào item (Hover - Dùng tông Hồng nhạt của bạn)
        public override Color MenuItemSelected => Color.FromArgb(255, 170, 190);
        // Xóa đường viền lúc Hover
        public override Color MenuItemBorder => Color.Transparent;
        // Màu của đường kẻ ngang (Separator)
        public override Color SeparatorDark => Color.FromArgb(80, 80, 100);
        public override Color SeparatorLight => Color.Transparent;
        // Chỉnh màu viền rác bên trái (Nơi chứa icon mặc định)
        public override Color ImageMarginGradientBegin => Color.FromArgb(45, 45, 60);
        public override Color ImageMarginGradientMiddle => Color.FromArgb(45, 45, 60);
        public override Color ImageMarginGradientEnd => Color.FromArgb(45, 45, 60);
    }
}