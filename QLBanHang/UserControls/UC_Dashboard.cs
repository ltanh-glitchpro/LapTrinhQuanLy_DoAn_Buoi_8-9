using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Sunny.UI;

namespace QLBanHang.UserControls
{
    public partial class UC_Dashboard : UserControl
    {
        string conn = @"Data Source=LAPTOP-TUANANH;Initial Catalog=QLBanHang;Integrated Security=True; TrustServerCertificate=True";

        public UC_Dashboard()
        {
            InitializeComponent();
            this.Load += UC_Dashboard_Load;
        }

        private async void UC_Dashboard_Load(object sender, EventArgs e)
        {
            ApplyRoundedCorners();
            await LoadDataAsync(); // Gọi hàm chạy ngầm
            Resize += UC_Dashboard_Resize;
        }

        // 2. Đổi hàm LoadData cũ thành hàm Async
        async Task LoadDataAsync()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(conn))
                {
                    await cn.OpenAsync(); // Mở kết nối ngầm

                    // ===== Số đơn =====
                    SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM HoaDonBan", cn);
                    var kq1 = await cmd1.ExecuteScalarAsync(); // Truy vấn ngầm
                    lblSoDon.Text = kq1?.ToString() ?? "0";

                    // ===== Doanh thu =====
                    SqlCommand cmd2 = new SqlCommand("SELECT ISNULL(SUM(TongTien),0) FROM HoaDonBan", cn);
                    var kq2 = await cmd2.ExecuteScalarAsync(); // Truy vấn ngầm
                    lblDoanhThu.Text = string.Format("{0:N0} VNĐ", kq2 ?? 0);

                    // ===== Sản phẩm =====
                    SqlCommand cmd3 = new SqlCommand("SELECT ISNULL(SUM(SoLuong),0) FROM ChiTietHoaDonBan", cn);
                    var kq3 = await cmd3.ExecuteScalarAsync(); // Truy vấn ngầm
                    lblSoSP.Text = kq3?.ToString() ?? "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load Dashboard: " + ex.Message);
            }
        }

        void UC_Dashboard_Resize(object? sender, EventArgs e)
        {
            ApplyRoundedCorners();
        }

        void ApplyRoundedCorners()
        {
            int cardRadius = 16;
            int controlRadius = 20;

            panelCard1.Region = GetRoundedRegion(panelCard1.ClientRectangle, cardRadius);
            panelCard2.Region = GetRoundedRegion(panelCard2.ClientRectangle, cardRadius);
            panelCard3.Region = GetRoundedRegion(panelCard3.ClientRectangle, cardRadius);

            // Round the whole usercontrol background a bit
            this.Region = GetRoundedRegion(new Rectangle(0, 0, this.Width, this.Height), controlRadius);
        }

        Region GetRoundedRegion(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.StartFigure();
            path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return new Region(path);
        }
    }
}
