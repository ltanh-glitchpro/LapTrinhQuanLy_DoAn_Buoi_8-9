using Microsoft.EntityFrameworkCore;
using QLBanHang.Data;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBanHang.UserControls
{
    public partial class UC_KhachHang : UIUserControl
    {
        private QLBHDbContext _context;

        public UC_KhachHang()
        {
            InitializeComponent();
            _context = new QLBHDbContext();
            cbTimKiem.SelectedIndex = 0;

            ApplyGridStyle();
            SetupContextMenu();

            // Gán sự kiện
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnXuatExcel.Click += btnXuatExcel_Click;
            btnNhapExcel.Click += btnNhapExcel_Click;
            txtTimKiem.TextChanged += (s, e) => LoadData();
            cbTimKiem.SelectedIndexChanged += (s, e) => LoadData();

            // Bắt sự kiện click cột "Xem chi tiết"
            dgvKhachHang.CellContentClick += dgvKhachHang_CellContentClick;

            this.Load += (s, e) => { ApplyRoundedCorners(); LoadData(); };
        }

        // ================= MÀU SẮC CHUẨN (LIGHT BLUE HEADER & STRIPED ROWS) =================
        private void ApplyGridStyle()
        {
            dgvKhachHang.Style = UIStyle.Custom;
            dgvKhachHang.EnableHeadersVisualStyles = false;

            // Nền bên dưới lưới
            dgvKhachHang.BackgroundColor = Color.FromArgb(45, 45, 60);

            // Kẻ ô vuông vắn
            dgvKhachHang.BorderStyle = BorderStyle.None;
            dgvKhachHang.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvKhachHang.GridColor = Color.FromArgb(180, 200, 230); // Viền kẻ màu xanh xám
            dgvKhachHang.RowTemplate.Height = 45;
            dgvKhachHang.DefaultCellStyle.Padding = new Padding(5);

            // Đầu cột (Tiêu đề màu Xanh Dương đậm)
            dgvKhachHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKhachHang.ColumnHeadersHeight = 50;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(80, 160, 255);
            dgvKhachHang.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            dgvKhachHang.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvKhachHang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            // Màu xen kẽ dòng (Dòng chẵn Xanh Nhạt, Dòng lẻ Trắng)
            dgvKhachHang.StripeEvenColor = Color.FromArgb(235, 243, 255);
            dgvKhachHang.StripeOddColor = Color.White;

            // Chữ trong ô
            dgvKhachHang.DefaultCellStyle.BackColor = Color.White;
            dgvKhachHang.DefaultCellStyle.ForeColor = Color.FromArgb(48, 48, 48); // Chữ màu xám đen
            dgvKhachHang.DefaultCellStyle.SelectionBackColor = Color.FromArgb(80, 160, 255); // Click vào ra màu xanh
            dgvKhachHang.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvKhachHang.DefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Regular);

            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.MultiSelect = true; // Bật tính năng Ctrl + Click
        }

        void ApplyRoundedCorners()
        {
            // Chỉ bo góc viền Form ngoài
            this.Region = GetRoundedRegion(new Rectangle(0, 0, this.Width, this.Height), 20);
        }

        Region GetRoundedRegion(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return new Region(path);
        }

        // ================= TẢI DỮ LIỆU & RÀNG BUỘC HẠNG THÀNH VIÊN =================
        private void LoadData()
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim().ToLower();
                string tieuChi = cbTimKiem.Text;

                // Kết nối bảng HoaDon để đếm số đơn mua
                var list = _context.KhachHangs
                    .Select(k => new {
                        k.MaKhachHang,
                        k.HoTen,
                        k.DienThoai,
                        k.DiaChi,
                        k.DiemTichLuy,
                        SoDonMua = k.HoaDonBans.Count()
                    }).AsEnumerable();

                // Lọc dữ liệu
                if (!string.IsNullOrEmpty(keyword))
                {
                    if (tieuChi == "Mã Khách Hàng") list = list.Where(k => ("kh" + k.MaKhachHang).Contains(keyword));
                    else if (tieuChi == "Tên Khách Hàng") list = list.Where(k => k.HoTen.ToLower().Contains(keyword));
                    else if (tieuChi == "Điện Thoại") list = list.Where(k => k.DienThoai.Contains(keyword));
                    else list = list.Where(k => k.HoTen.ToLower().Contains(keyword) || k.DienThoai.Contains(keyword) || ("kh" + k.MaKhachHang).Contains(keyword));
                }

                dgvKhachHang.Rows.Clear();
                int stt = 1;

                // Đổ dữ liệu
                foreach (var k in list.OrderByDescending(x => x.MaKhachHang))
                {

                    // THUẬT TOÁN XẾP HẠNG THÀNH VIÊN
                    string hangTV = "Khách Mới";
                    int diem = k.DiemTichLuy ?? 0;

                    if (diem >= 500) hangTV = "VIP Kim Cương";
                    else if (diem >= 300) hangTV = "VIP Vàng";
                    else if (diem >= 100) hangTV = "VIP Bạc";
                    else if (diem > 0) hangTV = "Thành Viên";

                    dgvKhachHang.Rows.Add(
                        stt++,
                        "KH" + k.MaKhachHang.ToString("D5"),
                        k.HoTen,
                        k.DienThoai,
                        k.DiaChi,
                        k.DiemTichLuy,
                        k.SoDonMua,
                        hangTV,
                        "Xem chi tiết"
                    );
                }

                // CẬP NHẬT TỔNG SỐ KHÁCH HÀNG
                lblTongKhach.Text = $"Tổng số khách hàng: {dgvKhachHang.Rows.Count}";

            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        // ================= NGHIỆP VỤ THÊM / SỬA / XÓA =================
        private void btnThem_Click(object sender, EventArgs e)
        {
            // TODO: Mở form thêm KH
             Forms.frmThemKhachHang frm = new Forms.frmThemKhachHang(0);
             if (frm.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 khách hàng để Sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dgvKhachHang.SelectedRows.Count > 1)
            {
                MessageBox.Show("Chỉ có thể sửa 1 khách hàng mỗi lần! Vui lòng bỏ chọn bớt.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maChuVaSo = dgvKhachHang.SelectedRows[0].Cells["colMaKH"].Value.ToString();
            int maKH = int.Parse(maChuVaSo.Replace("KH", ""));

            // Gọi Form Thêm/Sửa Khách Hàng của bạn.
            // Forms.frmThemKhachHang frm = new Forms.frmThemKhachHang(maKH, false); // false = Chế độ sửa
            // if (frm.ShowDialog() == DialogResult.OK) LoadData();

            MessageBox.Show($"Sẵn sàng mở Form Sửa cho Khách Hàng: KH{maKH:D5}\n(Mở comment code Form Sửa trong UC_KhachHang.cs để chạy)", "Tính năng Sửa", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvKhachHang.Columns[e.ColumnIndex].Name == "colXemChiTiet")
            {
                string maChuVaSo = dgvKhachHang.Rows[e.RowIndex].Cells["colMaKH"].Value.ToString();
                int maKH = int.Parse(maChuVaSo.Replace("KH", ""));

                // Forms.frmThemKhachHang frm = new Forms.frmThemKhachHang(maKH, true); // true = Chế độ chỉ xem
                // frm.ShowDialog();

                MessageBox.Show($"Bạn vừa bấm Xem Chi Tiết Khách Hàng: KH{maKH:D5}", "Xem Chi Tiết", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.SelectedRows.Count == 0) return;

            var ids = dgvKhachHang.SelectedRows.Cast<DataGridViewRow>()
                .Select(r => int.Parse(r.Cells["colMaKH"].Value.ToString().Replace("KH", ""))).ToList();

            if (MessageBox.Show($"Bạn có chắc chắn muốn Xóa {ids.Count} khách hàng đã chọn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using var trans = await _context.Database.BeginTransactionAsync();
                try
                {
                    foreach (int id in ids)
                    {
                        if (await _context.HoaDonBans.AnyAsync(h => h.MaKhachHang == id))
                        {
                            MessageBox.Show($"Khách KH{id:D5} đã mua hàng, không thể xóa để bảo toàn lịch sử hóa đơn!", "Cảnh báo"); continue;
                        }
                        var kh = await _context.KhachHangs.FindAsync(id);
                        if (kh != null) _context.KhachHangs.Remove(kh);
                    }
                    await _context.SaveChangesAsync();
                    await trans.CommitAsync();
                    LoadData();
                }
                catch { await trans.RollbackAsync(); }
            }
        }

        // ================= IMPORT / EXPORT EXCEL =================
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV File|*.csv", FileName = "Backup_KhachHang.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var sb = new StringBuilder().AppendLine("MaKH,HoTen,SDT,DiaChi,Diem");
                foreach (var k in _context.KhachHangs.ToList())
                    sb.AppendLine($"{k.MaKhachHang},{k.HoTen},{k.DienThoai},{k.DiaChi},{k.DiemTichLuy}");
                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Xuất file Backup thành công!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnNhapExcel_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "CSV File|*.csv" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var lines = File.ReadAllLines(ofd.FileName).Skip(1);
                    foreach (var line in lines)
                    {
                        var d = line.Split(',');
                        int maGoc = int.Parse(d[0]);
                        if (!await _context.KhachHangs.AnyAsync(k => k.MaKhachHang == maGoc))
                            _context.KhachHangs.Add(new KhachHang { HoTen = d[1], DienThoai = d[2], DiaChi = d[3], DiemTichLuy = int.Parse(d[4]) });
                    }
                    await _context.SaveChangesAsync();
                    LoadData();
                    MessageBox.Show("Import dữ liệu hoàn tất!", "Thành Công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch { MessageBox.Show("Lỗi định dạng file! Vui lòng chọn file Backup hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        // ================= PHÍM TẮT & MENU =================
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F2: btnThem_Click(null, null); return true;
                case Keys.F3: txtTimKiem.Focus(); txtTimKiem.SelectAll(); return true;
                case Keys.F4: btnSua_Click(null, null); return true;
                case Keys.Delete: btnXoa_Click(null, null); return true;
                case Keys.F5: LoadData(); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void SetupContextMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Xem chi tiết", null, (s, e) => {
                if (dgvKhachHang.SelectedRows.Count > 0) btnSua_Click(null, null);
            });
            menu.Items.Add("Sửa thông tin", null, btnSua_Click);
            menu.Items.Add("Xóa khách hàng", null, btnXoa_Click);
            dgvKhachHang.ContextMenuStrip = menu;

            // Giữ Selection khi click chuột phải
            dgvKhachHang.CellMouseDown += (s, e) => {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && !dgvKhachHang.Rows[e.RowIndex].Selected)
                {
                    dgvKhachHang.ClearSelection();
                    dgvKhachHang.Rows[e.RowIndex].Selected = true;
                }
            };
        }
    }
}