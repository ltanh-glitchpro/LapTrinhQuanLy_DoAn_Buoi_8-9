using Microsoft.EntityFrameworkCore;
using QLBanHang.Data;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBanHang.UserControls
{
    public partial class UC_ThongKeDoanhThu : UserControl
    {
        public UC_ThongKeDoanhThu()
        {
            InitializeComponent();

            // 1. Setup ComboBox Tiêu chí
            cboTieuChi.Items.Clear();
            cboTieuChi.Items.AddRange(new string[] { "Theo Ngày", "Theo Tháng", "Theo Năm" });
            cboTieuChi.SelectedIndex = 0;

            // 2. Mặc định load từ đầu tháng tới hiện tại
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;

            // 3. Gắn sự kiện
            btnLoc.Click += async (s, e) => await LoadThongKeAsync();
            // Tự động load lại biểu đồ khi đổi Tiêu chí (Ngày/Tháng/Năm)
            cboTieuChi.SelectedIndexChanged += async (s, e) => await LoadThongKeAsync();
            this.Load += async (s, e) =>
            {
                if (!this.DesignMode)
                {
                    CauHinhGridTopSP();
                    await LoadThongKeAsync();
                }
            };
        }

        // ========================================================
        // HÀM CHÍNH: LẤY DỮ LIỆU VÀ TÍNH TOÁN
        // ========================================================
        private async Task LoadThongKeAsync()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1); // Lấy đến hết ngày 23:59:59
            string tieuChi = cboTieuChi.SelectedItem?.ToString() ?? "Theo Ngày";

            try
            {
                using (var db = new QLBHDbContext())
                {
                    // Lấy tất cả Chi Tiết Hóa Đơn trong khoảng thời gian để tính toán
                    // Dùng AsNoTracking để load siêu tốc, Include để lấy giá nhập từ bảng Sản Phẩm
                    var dataRaw = await db.ChiTietHoaDonBans
                        .Include(ct => ct.MaHoaDonNavigation)
                        .Include(ct => ct.MaSanPhamNavigation)
                        .Where(ct => ct.MaHoaDonNavigation.NgayBan >= tuNgay && ct.MaHoaDonNavigation.NgayBan <= denNgay)
                        .AsNoTracking()
                        .ToListAsync();

                    // Lấy giá nhập mới nhất của từng sản phẩm để tính lợi nhuận
                    var dictGiaNhap = await db.ChiTietPhieuNhaps
                        .GroupBy(x => x.MaSanPham)
                        .Select(g => new { MaSP = g.Key, GiaNhap = g.OrderByDescending(c => c.MaPhieuNhap).FirstOrDefault().DonGiaNhap })
                        .ToDictionaryAsync(x => x.MaSP, x => x.GiaNhap);

                    // 1. CẬP NHẬT 4 THẺ KPI (TỔNG QUAN)
                    decimal tongDoanhThu = dataRaw.Sum(x => x.ThanhTien ?? (x.DonGiaBan * x.SoLuong));

                    // Lợi nhuận = (Giá Bán - Giá Nhập) * Số lượng
                    decimal tongLoiNhuan = dataRaw.Sum(x =>
                        (x.DonGiaBan - (dictGiaNhap.ContainsKey(x.MaSanPham) ? dictGiaNhap[x.MaSanPham] : 0)) * x.SoLuong);

                    int soDonHang = dataRaw.Select(x => x.MaHoaDon).Distinct().Count();
                    int soSpDaBan = dataRaw.Sum(x => x.SoLuong);

                    // Đổ số lên UI
                    lblDoanhThu.Text = FormatTien(tongDoanhThu);
                    lblLoiNhuan.Text = FormatTien(tongLoiNhuan);
                    lblSoDon.Text = soDonHang.ToString("N0");
                    lblSoSanPham.Text = soSpDaBan.ToString("N0");

                    // 2. GOM NHÓM DỮ LIỆU ĐỂ VẼ BIỂU ĐỒ (NHÓM THEO NGÀY/THÁNG/NĂM)
                    var bieuDoList = dataRaw.GroupBy(ct =>
                    {
                        var date = ct.MaHoaDonNavigation.NgayBan.Value;
                        if (tieuChi == "Theo Tháng") return date.ToString("MM/yyyy");
                        if (tieuChi == "Theo Năm") return date.ToString("yyyy");
                        return date.ToString("dd/MM/yyyy"); // Mặc định Theo Ngày
                    })
                    .Select(g => new
                    {
                        ThoiGian = g.Key,
                        DoanhThu = (double)g.Sum(x => x.ThanhTien ?? (x.DonGiaBan * x.SoLuong)),
                        LoiNhuan = (double)g.Sum(x => (x.DonGiaBan - (dictGiaNhap.ContainsKey(x.MaSanPham) ? dictGiaNhap[x.MaSanPham] : 0)) * x.SoLuong)
                    })
                    .OrderBy(x => x.ThoiGian)
                    .ToList();

                    // Gọi hàm Vẽ biểu đồ
                    VeBieuDoColumn(
                        bieuDoList.Select(x => x.ThoiGian).ToList(),
                        bieuDoList.Select(x => x.DoanhThu).ToList(),
                        bieuDoList.Select(x => x.LoiNhuan).ToList()
                    );

                    // 3. XỬ LÝ LẤY TOP 5 SẢN PHẨM BÁN CHẠY NHẤT
                    var topSP = dataRaw
                        .GroupBy(x => new { x.MaSanPham, x.MaSanPhamNavigation.TenSanPham })
                        .Select(g => new
                        {
                            TenSP = g.Key.TenSanPham,
                            SoLuong = g.Sum(x => x.SoLuong)
                        })
                        .OrderByDescending(x => x.SoLuong)
                        .Take(5)
                        .ToList();

                    dgvTopSanPham.Rows.Clear();
                    for (int i = 0; i < topSP.Count; i++)
                    {
                        dgvTopSanPham.Rows.Add(i + 1, topSP[i].TenSP, topSP[i].SoLuong);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi phân tích dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========================================================
        // HÀM VẼ BIỂU ĐỒ CỘT KÉP BẰNG SUNNY UI (ĐÃ FIX LỖI VERSION)
        // ========================================================
        // ========================================================
        // HÀM VẼ BIỂU ĐỒ CỘT KÉP BẰNG SUNNY UI (GỌN GÀNG, SẠCH LỖI)
        // ========================================================
        private void VeBieuDoColumn(List<string> labels, List<double> doanhThu, List<double> loiNhuan)
        {
            UIBarOption option = new UIBarOption();

            // 1. Cấu hình Tiêu đề
            option.Title = new UITitle();
            option.Title.Text = "BIỂU ĐỒ DOANH THU & LỢI NHUẬN";
            option.Title.SubText = cboTieuChi.SelectedItem?.ToString() ?? "";

            // Bật ToolTip (Rê chuột vào cột sẽ hiện ra bảng số tiền chi tiết - Rất chuyên nghiệp)
            if (option.ToolTip != null)
            {
                option.ToolTip.Visible = true;
            }

            // 2. Trục X 
            option.XAxis.Data.Clear();
            foreach (var lbl in labels)
            {
                option.XAxis.Data.Add(lbl);
            }

            // 3. Tạo Cột 1: Doanh Thu
            var barDoanhThu = new UIBarSeries();
            barDoanhThu.Name = "Doanh Thu";
            foreach (var val in doanhThu)
            {
                barDoanhThu.AddData(val);
            }
            option.Series.Add(barDoanhThu);

            // 4. Tạo Cột 2: Lợi Nhuận
            var barLoiNhuan = new UIBarSeries();
            barLoiNhuan.Name = "Lợi Nhuận";
            foreach (var val in loiNhuan)
            {
                barLoiNhuan.AddData(val);
            }
            option.Series.Add(barLoiNhuan);

            // 5. Nạp cấu hình vào Chart
            chartDoanhThu.SetOption(option);
        }

        // ========================================================
        // HÀM TRANG TRÍ DATA GRID VIEW TOP SẢN PHẨM (FIX LỖI MÀU)
        // ========================================================
        private void CauHinhGridTopSP()
        {
            dgvTopSanPham.ColumnCount = 3;
            dgvTopSanPham.Columns[0].Name = "Hạng";
            dgvTopSanPham.Columns[0].Width = 60;
            dgvTopSanPham.Columns[1].Name = "Tên Sản Phẩm";
            dgvTopSanPham.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvTopSanPham.Columns[2].Name = "Đã Bán";
            dgvTopSanPham.Columns[2].Width = 90;

            // 1. ÉP SUNNY UI DÙNG CUSTOM STYLE ĐỂ KHÔNG BỊ ĐÈ MÀU
            dgvTopSanPham.Style = UIStyle.Custom;

            // 2. KHẮC PHỤC LỖI MÀU DÒNG XEN KẼ (STRIPE)
            dgvTopSanPham.BackgroundColor = Color.FromArgb(45, 45, 60); // Màu nền trống
            dgvTopSanPham.StripeOddColor = Color.FromArgb(45, 45, 60);  // Dòng lẻ: Màu xám đen
            dgvTopSanPham.StripeEvenColor = Color.FromArgb(55, 55, 70); // Dòng chẵn: Xám sáng hơn 1 xíu cho đẹp
            dgvTopSanPham.GridColor = Color.FromArgb(80, 80, 100);      // Màu đường kẻ viền

            // 3. CHỈNH HEADER
            dgvTopSanPham.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 35);
            dgvTopSanPham.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTopSanPham.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            // 4. CHỈNH MÀU KHI CLICK CHỌN (Màu Hồng)
            dgvTopSanPham.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 60);
            dgvTopSanPham.DefaultCellStyle.ForeColor = Color.White;
            dgvTopSanPham.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 170, 190);
            dgvTopSanPham.DefaultCellStyle.SelectionForeColor = Color.Black;

            // 5. CẤU HÌNH KHÁC
            dgvTopSanPham.RowHeadersVisible = false;
            dgvTopSanPham.AllowUserToAddRows = false;
            dgvTopSanPham.ReadOnly = true;
            dgvTopSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        // Hàm hỗ trợ format tiền tệ rút gọn (Ví dụ: 1.500.000 -> 1.5 Tr)
        private string FormatTien(decimal tien)
        {
            if (tien >= 1000000)
                return (tien / 1000000M).ToString("0.##") + " Tr";
            else if (tien >= 1000)
                return (tien / 1000M).ToString("0.##") + " K";
            return tien.ToString("N0") + " đ";
        }
        // bo góc giao diện
        void ApplyRoundedCorners()
        {
            int controlRadius = 20;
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

        private void UC_ThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            if(!this.DesignMode)
            {
                ApplyRoundedCorners();
            }
        }
    }
}