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
        }

        private void UC_Dashboard_Load(object sender, EventArgs e)
        {
            ApplyRoundedCorners();
            LoadData();
            Resize += UC_Dashboard_Resize;
        }

        void LoadData()
        {
            using (SqlConnection cn = new SqlConnection(conn))
            {
                cn.Open();

                // ===== Số đơn =====
                SqlCommand cmd1 = new SqlCommand(
                "SELECT COUNT(*) FROM HoaDonBan WHERE CAST(NgayBan AS DATE)=CAST(GETDATE() AS DATE)", cn);

                lblSoDon.Text = cmd1.ExecuteScalar().ToString();


                // ===== Doanh thu =====
                SqlCommand cmd2 = new SqlCommand(
                "SELECT ISNULL(SUM(TongTien),0) FROM HoaDonBan WHERE CAST(NgayBan AS DATE)=CAST(GETDATE() AS DATE)", cn);

                lblDoanhThu.Text = cmd2.ExecuteScalar().ToString() + " VNĐ";


                // ===== Sản phẩm =====
                SqlCommand cmd3 = new SqlCommand(
                "SELECT ISNULL(SUM(SoLuong),0) FROM ChiTietHoaDonBan ct " +
                "JOIN HoaDonBan hd ON ct.MaHoaDon = hd.MaHoaDon " +
                "WHERE CAST(hd.NgayBan AS DATE)=CAST(GETDATE() AS DATE)", cn);

                lblSoSP.Text = cmd3.ExecuteScalar().ToString();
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
