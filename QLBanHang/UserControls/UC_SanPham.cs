using QLBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBanHang.UserControls
{
    public partial class UC_SanPham : UserControl
    {
        QLBHDbContext db = new QLBHDbContext(); // Khởi tạo DbContext

        public UC_SanPham()
        {
            InitializeComponent();
            this.Resize += UC_SanPham_Resize;
            // Bật tính năng vẽ nền mượt mà (Double Buffer) cho màn hình và FlowLayoutPanel
            this.DoubleBuffered = true;
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                           .SetValue(flpDanhSachSP, true, null);
        }

        // 2. Thay thế hàm LoadDanhSachSanPham cũ bằng hàm này
        private async Task LoadDanhSachSanPhamAsync()
        {
            try
            {
                // Tạm dừng vẽ giao diện để chống giật
                flpDanhSachSP.SuspendLayout();
                flpDanhSachSP.Controls.Clear();

                // Đẩy việc lấy dữ liệu (cực nặng) xuống chạy ngầm dưới Background Thread
                var lstSanPham = await Task.Run(() => db.SanPhams.Where(sp => sp.DangKinhDoanh == true).ToList());

                foreach (var sp in lstSanPham)
                {
                    UC_ProductCard card = new UC_ProductCard(
                        sp.MaSanPham,
                        sp.TenSanPham,
                        sp.GiaBan ?? 0,
                        sp.HinhAnh
                    );
                    card.Margin = new Padding(15);
                    flpDanhSachSP.Controls.Add(card);
                }

                // Bật lại vẽ giao diện (Lúc này 15 thẻ sẽ xuất hiện CÙNG 1 LÚC cực mượt)
                flpDanhSachSP.ResumeLayout(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private async void UC_SanPham_Load(object sender, EventArgs e)
        {
            ApplyRoundedCorners();
            await LoadDanhSachSanPhamAsync(); // Gọi hàm chạy ngầm
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Khởi tạo form Thêm Sản Phẩm
            Forms.frmThemSanPham frm = new Forms.frmThemSanPham();

            // Mở form lên dưới dạng hộp thoại Pop-up (ShowDialog)
            frm.ShowDialog();
            // Sau khi form Thêm Sản Phẩm đóng lại, tự động load lại danh sách sản phẩm để cập nhật
            LoadDanhSachSanPhamAsync();
        }
        void UC_SanPham_Resize(object sender, EventArgs e)
        {
            ApplyRoundedCorners();
        }

        void ApplyRoundedCorners()
        {
            int controlRadius = 20; // Độ bo tròn (bạn có thể tăng giảm số này)

            // Cắt bo góc cho chính UserControl Sản Phẩm này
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
