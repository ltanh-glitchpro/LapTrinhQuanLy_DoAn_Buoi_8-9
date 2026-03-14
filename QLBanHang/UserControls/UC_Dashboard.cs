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

                    // ===== 1. Số đơn =====
                    SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM HoaDonBan", cn);
                    var kq1 = await cmd1.ExecuteScalarAsync();
                    lblSoDon.Text = kq1?.ToString() ?? "0";

                    // ===== 2. Doanh thu =====
                    SqlCommand cmd2 = new SqlCommand("SELECT ISNULL(SUM(TongTien),0) FROM HoaDonBan", cn);
                    var kq2 = await cmd2.ExecuteScalarAsync();
                    lblDoanhThu.Text = string.Format("{0:N0} VNĐ", kq2 ?? 0);

                    // ===== 3. Sản phẩm =====
                    SqlCommand cmd3 = new SqlCommand("SELECT ISNULL(SUM(SoLuong),0) FROM ChiTietHoaDonBan", cn);
                    var kq3 = await cmd3.ExecuteScalarAsync();
                    lblSoSP.Text = kq3?.ToString() ?? "0";

                    // ===== 4. BIỂU ĐỒ TRÒN: TOP 5 SẢN PHẨM BÁN CHẠY NHẤT =====
                    string queryChart = @"
                        SELECT TOP 5 SP.TenSanPham, SUM(CT.SoLuong) as SoLuongBan
                        FROM ChiTietHoaDonBan CT
                        JOIN SanPham SP ON CT.MaSanPham = SP.MaSanPham
                        GROUP BY SP.TenSanPham
                        ORDER BY SoLuongBan DESC";

                    SqlCommand cmdChart = new SqlCommand(queryChart, cn);
                    using (SqlDataReader reader = await cmdChart.ExecuteReaderAsync())
                    {
                        var option = new UIPieOption();

                        // Cấu hình tiêu đề biểu đồ
                        option.Title = new UITitle();
                        option.Title.Text = "TOP 5 SẢN PHẨM BÁN CHẠY NHẤT";
                        option.Title.SubText = "Tính theo số lượng đã bán";
                        option.Title.Left = UILeftAlignment.Center;

                        // Cấu hình chú thích (Legend)
                        option.Legend = new UILegend();
                        option.Legend.Orient = UIOrient.Horizontal;
                        option.Legend.Top = UITopAlignment.Bottom;
                        option.Legend.Left = UILeftAlignment.Center;

                        // Cấu hình Series (Dữ liệu từng miếng bánh)
                        var series = new UIPieSeries();
                        series.Name = "Số lượng";
                        series.Center = new UICenter(50, 50);
                        series.Radius = 60;
                        series.Label.Show = true;

                        bool hasData = false;
                        while (await reader.ReadAsync())
                        {
                            hasData = true;
                            string tenSP = reader["TenSanPham"].ToString();
                            int soLuong = Convert.ToInt32(reader["SoLuongBan"]);

                            // 1. Thêm data vào miếng bánh
                            series.AddData(tenSP, soLuong);

                            // 2. DÒNG QUAN TRỌNG ĐỂ FIX LỖI: Thêm tên vào danh sách chú thích
                            option.Legend.AddData(tenSP);
                        }

                        if (hasData)
                        {
                            option.Series.Clear();
                            option.Series.Add(series);
                            uiPieChart1.SetOption(option); // Render lên UI
                        }
                    }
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
