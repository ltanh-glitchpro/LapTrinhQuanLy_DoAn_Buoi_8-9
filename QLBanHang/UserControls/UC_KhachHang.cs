using Microsoft.EntityFrameworkCore;
using QLBanHang.Data;
using Sunny.UI;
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
    public partial class UC_KhachHang : UserControl
    {
        // Use a new DbContext per operation to avoid concurrent usage issues
        private readonly BindingSource bindingSource = new BindingSource();
        private System.Windows.Forms.Timer searchTimer = new System.Windows.Forms.Timer();

        public UC_KhachHang()
        {
            InitializeComponent();
            // shared DbContext removed - each async operation will create its own context

            // Ép lưới giãn full màn hình
            dgvKhachHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnThem.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // Cấu hình sự kiện và giao diện
            ApplyGridStyle();
            LoadComboTimKiem();

            // Cấu hình Timer tìm kiếm (Debounce)
            searchTimer.Interval = 400;
            searchTimer.Tick += SearchTimer_Tick;
            txtTimKiem.TextChanged += (s, e) => { searchTimer.Stop(); searchTimer.Start(); };

            // Bắt sự kiện phím tắt (UX giống Đơn Hàng)
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            dgvKhachHang.KeyDown += dgvKhachHang_KeyDown;
            dgvKhachHang.CellMouseClick += dgvKhachHang_CellMouseClick;

            this.Load += UC_KhachHang_Load;
            dgvKhachHang.Sorted += (s, e) => ApplyRowStyle(); // Giữ màu chẵn lẻ sau khi sắp xếp
        }

        private async void UC_KhachHang_Load(object sender, EventArgs e)
        {
            if (!this.DesignMode)
            {
                ApplyRoundedCorners(); // Áp dụng bo góc cho toàn bộ UserControl
                await LoadDataAsync();
            }
        }

        // ==========================================
        // 1. LOAD DỮ LIỆU BẤT ĐỒNG BỘ (CHỐNG ĐƠ APP)
        // ==========================================
        private async Task LoadDataAsync()
        {
            try
            {
                string keyword = txtTimKiem.Text.ToLower().Trim();
                string tieuChi = cbTimKiem.SelectedItem?.ToString() ?? "Tất cả";

                // Create a fresh context for this operation to avoid concurrent usage of the same DbContext
                using var ctx = new QLBHDbContext();

                var query = ctx.KhachHangs.AsQueryable();

                // Dùng ToListAsync để xử lý ngầm, không làm đơ giao diện
                var rawData = await query.Select(kh => new
                {
                    kh.MaKhachHang,
                    kh.HoTen,
                    kh.DienThoai,
                    kh.DiaChi,
                    kh.DiemTichLuy,
                    SoDonMua = kh.HoaDonBans.Count(),
                    TongChiTieu = kh.HoaDonBans.Sum(hd => (decimal?)hd.TongTien) ?? 0
                }).OrderByDescending(k => k.TongChiTieu).ToListAsync();

                // Lọc dữ liệu bằng LINQ to Objects
                var dataFiltered = rawData.Where(kh =>
                {
                    if (string.IsNullOrEmpty(keyword)) return true;

                    string hoTen = kh.HoTen?.ToLower() ?? "";
                    string sdt = kh.DienThoai?.ToLower() ?? "";
                    string hang = (kh.DiemTichLuy ?? 0) >= 100 ? "vip vàng" :
                                  (kh.DiemTichLuy ?? 0) >= 50 ? "vip bạc" :
                                  (kh.DiemTichLuy ?? 0) >= 20 ? "thành viên" : "khách mới";

                    // TẠO BIẾN TÌM KIẾM MÃ KHÁCH HÀNG (chữ thường)
                    string maKH = "kh" + kh.MaKhachHang.ToString("D5");

                    switch (tieuChi)
                    {
                        case "Mã khách hàng": return maKH.Contains(keyword); // TRƯỜNG HỢP MỚI
                        case "Họ tên": return hoTen.Contains(keyword);
                        case "Số điện thoại": return sdt.Contains(keyword);
                        case "Địa chỉ": return (kh.DiaChi?.ToLower() ?? "").Contains(keyword);
                        case "Hạng thành viên": return hang.Contains(keyword);
                        case "Tất cả":
                        default: return hoTen.Contains(keyword) || sdt.Contains(keyword) || hang.Contains(keyword) || maKH.Contains(keyword);
                    }
                }).ToList();

                // Format dữ liệu đẩy lên Grid
                var finalData = dataFiltered.Select((kh, index) => new
                {
                    STT = index + 1,
                    // ÉP ĐỊNH DẠNG CHỮ "KH" VÀO LƯỚI
                    MaKhachHang = "KH" + kh.MaKhachHang.ToString("D5"),
                    HoTen = kh.HoTen,
                    DienThoai = kh.DienThoai,
                    DiaChi = kh.DiaChi,
                    DiemTichLuy = kh.DiemTichLuy,
                    HangThanhVien = (kh.DiemTichLuy ?? 0) >= 100 ? "VIP Vàng" :
                                    (kh.DiemTichLuy ?? 0) >= 50 ? "VIP Bạc" :
                                    (kh.DiemTichLuy ?? 0) >= 20 ? "Thành Viên" : "Khách Mới",
                    SoDonMua = kh.SoDonMua,
                    TongChiTieu = string.Format("{0:N0} VNĐ", kh.TongChiTieu),
                    ChiTiet = "Xem / Sửa"
                }).ToList();

                dgvKhachHang.Rows.Clear();
                foreach (var item in finalData)
                {
                    dgvKhachHang.Rows.Add(
                        item.STT,
                        item.MaKhachHang,
                        item.HoTen,
                        item.DienThoai,
                        item.DiaChi,
                        item.DiemTichLuy,
                        item.HangThanhVien,
                        item.SoDonMua,
                        item.TongChiTieu,
                        item.ChiTiet
                    );
                }

                ApplyRowStyle(); // Áp dụng màu sắc chẵn/lẻ sau khi có data
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void SearchTimer_Tick(object sender, EventArgs e)
        {
            searchTimer.Stop();
            await LoadDataAsync();
        }

        // ==========================================
        // 2. GIAO DIỆN GRID (CHUẨN UX CỦA BẠN)
        // ==========================================
        private void LoadComboTimKiem()
        {
            cbTimKiem.Items.Clear();
            // THÊM "Mã khách hàng" VÀO COMBOBOX
            cbTimKiem.Items.AddRange(new string[] { "Tất cả", "Mã khách hàng", "Họ tên", "Số điện thoại", "Địa chỉ", "Hạng thành viên" });
            cbTimKiem.SelectedIndex = 0;
            cbTimKiem.SelectedIndexChanged += async (s, e) => await LoadDataAsync();
        }

        private void ApplyGridStyle()
        {
            dgvKhachHang.AutoGenerateColumns = false;
            dgvKhachHang.EnableHeadersVisualStyles = false;
            dgvKhachHang.BackgroundColor = Color.FromArgb(30, 30, 45); // Nền tối
            dgvKhachHang.BorderStyle = BorderStyle.None;
            // Thêm viền cho header và các ô
            dgvKhachHang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvKhachHang.CellBorderStyle = DataGridViewCellBorderStyle.Single;

            // Header nền xám chữ trắng, cao hơn 1 chút
            dgvKhachHang.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(80, 80, 80);
            dgvKhachHang.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvKhachHang.ColumnHeadersHeight = 50;
            dgvKhachHang.GridColor = Color.FromArgb(200, 200, 200);

            dgvKhachHang.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvKhachHang.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 180, 200); // Selection Hồng
            dgvKhachHang.DefaultCellStyle.SelectionForeColor = Color.Black;

            // Cân bằng cột: dùng Fill và điều chỉnh FillWeight cho tỉ lệ hợp lý
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.RowHeadersVisible = false;
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Header căn giữa
            dgvKhachHang.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Đặt chiều cao dòng mặc định và viền
            dgvKhachHang.RowTemplate.Height = 50;
            dgvKhachHang.RowTemplate.DividerHeight = 6;

            // Điều chỉnh tỷ lệ các cột (FillWeight)
            try
            {
                colSTT.FillWeight = 35;
                colMaKhachHang.FillWeight = 110;
                colHoTen.FillWeight = 180;
                colDienThoai.FillWeight = 150;
                colDiaChi.FillWeight = 150;
                colDiemTichLuy.FillWeight = 65;
                colHangThanhVien.FillWeight = 120;
                colSoDonMua.FillWeight = 65;
                colTongChiTieu.FillWeight = 150;
                colChiTiet.FillWeight = 100;
            }
            catch { /* ignore designer-time issues */ }
        }

        private void ApplyRowStyle()
        {
            for (int i = 0; i < dgvKhachHang.Rows.Count; i++)
            {
                DataGridViewRow row = dgvKhachHang.Rows[i];

                // THÊM DÒNG NÀY: Luôn đánh lại STT cho chuẩn sau khi sắp xếp
                row.Cells["colSTT"].Value = i + 1;

                // Đan xen Trắng / Hồng nhạt
                if (i % 2 == 0) row.DefaultCellStyle.BackColor = Color.White;
                else row.DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 225);

                row.Height = 55;
                row.DividerHeight = 6;

                // Tô màu Hạng Thành Viên
                if (dgvKhachHang.Columns.Contains("colHangThanhVien"))
                {
                    string hang = row.Cells["colHangThanhVien"].Value?.ToString();
                    if (hang == "VIP Vàng") { row.Cells["colHangThanhVien"].Style.ForeColor = Color.Goldenrod; row.Cells["colHangThanhVien"].Style.Font = new Font("Segoe UI", 10, FontStyle.Bold); }
                    else if (hang == "VIP Bạc") { row.Cells["colHangThanhVien"].Style.ForeColor = Color.SlateGray; row.Cells["colHangThanhVien"].Style.Font = new Font("Segoe UI", 10, FontStyle.Bold); }
                    else if (hang == "Thành Viên") { row.Cells["colHangThanhVien"].Style.ForeColor = Color.Teal; }
                }
            }
        }

        // ==========================================
        // 3. SỰ KIỆN CHUỘT & BÀN PHÍM (THAO TÁC NHANH)
        // ==========================================
        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            // Nhấn mũi tên xuống -> Nhảy con trỏ xuống Grid
            if (e.KeyCode == Keys.Down && dgvKhachHang.Rows.Count > 0)
            {
                dgvKhachHang.Focus();
                if (dgvKhachHang.CurrentRow == null || dgvKhachHang.CurrentRow.Index < 0)
                    dgvKhachHang.CurrentCell = dgvKhachHang.Rows[0].Cells[2];
                e.Handled = true;
            }
        }

        private async void dgvKhachHang_KeyDown(object sender, KeyEventArgs e)
        {
            if (dgvKhachHang.CurrentRow == null || dgvKhachHang.CurrentRow.Index < 0) return;

            // CẮT CHỮ "KH" ĐỂ ÉP KIỂU
            int maKH = Convert.ToInt32(dgvKhachHang.CurrentRow.Cells["colMaKhachHang"].Value.ToString().Replace("KH", ""));

            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Chặn nhảy dòng
                Forms.frmThemKhachHang frm = new Forms.frmThemKhachHang(maKH);
                if (frm.ShowDialog() == DialogResult.OK) await LoadDataAsync();
            }
            else if (e.KeyCode == Keys.Delete)
            {
                e.SuppressKeyPress = true;
                ThucHienXoaKhachHang(maKH);
            }
        }

        private async void dgvKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvKhachHang.Columns[e.ColumnIndex].Name == "colChiTiet")
            {
                // CẮT CHỮ "KH" ĐỂ ÉP KIỂU
                int maKH = Convert.ToInt32(dgvKhachHang.Rows[e.RowIndex].Cells["colMaKhachHang"].Value.ToString().Replace("KH", ""));
                Forms.frmThemKhachHang frm = new Forms.frmThemKhachHang(maKH);
                if (frm.ShowDialog() == DialogResult.OK) await LoadDataAsync();
            }
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            Forms.frmThemKhachHang frm = new Forms.frmThemKhachHang(0);
            if (frm.ShowDialog() == DialogResult.OK) await LoadDataAsync();
        }

        // ==========================================
        // 4. MENU CHUỘT PHẢI (CONTEXT MENU)
        // ==========================================
        private void dgvKhachHang_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvKhachHang.ClearSelection();
                dgvKhachHang.Rows[e.RowIndex].Selected = true;
                dgvKhachHang.CurrentCell = dgvKhachHang.Rows[e.RowIndex].Cells[2]; // Gắn Focus

                UIContextMenuStrip menu = taoMenuChuotPhai();
                menu.Show(Cursor.Position);
            }
        }

        private UIContextMenuStrip taoMenuChuotPhai()
        {
            UIContextMenuStrip menu = new UIContextMenuStrip();
            menu.Font = new Font("Segoe UI", 11F);

            // Nút Sửa
            ToolStripMenuItem itemSua = new ToolStripMenuItem("Cập nhật thông tin");
            itemSua.Click += async (s, e) =>
            {
                // CẮT CHỮ "KH" ĐỂ ÉP KIỂU
                int maKH = Convert.ToInt32(dgvKhachHang.CurrentRow.Cells["colMaKhachHang"].Value.ToString().Replace("KH", ""));
                Forms.frmThemKhachHang frm = new Forms.frmThemKhachHang(maKH);
                if (frm.ShowDialog() == DialogResult.OK) await LoadDataAsync();
            };
            menu.Items.Add(itemSua);

            menu.Items.Add(new ToolStripSeparator());

            // Nút Xóa
            ToolStripMenuItem itemXoa = new ToolStripMenuItem("Xóa khách hàng");
            itemXoa.ForeColor = Color.Red;
            itemXoa.Click += (s, e) =>
            {
                // CẮT CHỮ "KH" ĐỂ ÉP KIỂU
                int maKH = Convert.ToInt32(dgvKhachHang.CurrentRow.Cells["colMaKhachHang"].Value.ToString().Replace("KH", ""));
                ThucHienXoaKhachHang(maKH);
            };
            menu.Items.Add(itemXoa);

            return menu;
        }

        private async void ThucHienXoaKhachHang(int maKH)
        {
            try
            {
                // Dùng khối using để tạo một kết nối độc lập, làm xong sẽ tự động hủy (Giải phóng RAM)
                using (var dbContext = new QLBHDbContext())
                {
                    var kh = dbContext.KhachHangs.Find(maKH);
                    if (kh != null)
                    {
                        // Ràng buộc Khóa Ngoại: Dùng dbContext mới để đếm số hóa đơn
                        int soDon = dbContext.HoaDonBans.Count(hd => hd.MaKhachHang == maKH);
                        if (soDon > 0)
                        {
                            MessageBox.Show("Khách hàng này đã phát sinh giao dịch (mua hàng). Không thể xóa để bảo toàn dữ liệu tài chính!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        var res = MessageBox.Show($"Bạn có chắc chắn muốn XÓA khách hàng '{kh.HoTen}' không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        if (res == DialogResult.Yes)
                        {
                            dbContext.KhachHangs.Remove(kh);
                            await dbContext.SaveChangesAsync(); // Lưu thay đổi bằng async
                            MessageBox.Show("Xóa thành công!", "Thông báo");

                            // Gọi hàm load lại danh sách sau khi đã xóa xong
                            await LoadDataAsync();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                // Nhấn F2: Thêm Sản Phẩm Mới
                case Keys.F2:
                case Keys.Control | Keys.N:
                    btnThem_Click(null, null);
                    return true;

                // Nhấn F3: Đưa con trỏ chuột vào ô Tìm Kiếm
                case Keys.F3:
                case Keys.Control | Keys.F:
                    txtTimKiem.Focus();
                    txtTimKiem.SelectAll();
                    return true;

                // Nhấn F5: Làm mới/Tải lại danh sách
                case Keys.F5:
                    _ = LoadDataAsync(); // Gọi hàm async
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}