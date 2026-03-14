using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Sunny.UI;
using QLBanHang.Data;
using Microsoft.EntityFrameworkCore;

namespace QLBanHang.UserControls
{
    public partial class UC_DonHang : UIUserControl
    {
        private QLBHDbContext _context;

        public UC_DonHang()
        {
            InitializeComponent();

            _context = new QLBHDbContext();

            this.BackColor = Color.FromArgb(25, 25, 40);

            ApplyGridStyle();

            // Đăng ký sự kiện KeyDown cho ô tìm kiếm để dùng mũi tên
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;

            // Đăng ký sự kiện khi đổi lựa chọn ở ComboBox thì tự động tìm kiếm lại
            cbTimKiem.SelectedIndexChanged += (s, e) => txtTimKiem_TextChanged(null, null);

            this.Load += UC_DonHang_Load;
        }

        private void UC_DonHang_Load(object sender, EventArgs e)
        {
            LoadComboTimKiem();
            LoadHoaDon();
        }

        // ================= STYLE GRID =================
        private void ApplyGridStyle()
        {
            dgvHoaDon.EnableHeadersVisualStyles = false;
            dgvHoaDon.BackgroundColor = Color.FromArgb(30, 30, 45);
            dgvHoaDon.BorderStyle = BorderStyle.None;

            // Hiện viền đơn cho header và ô
            dgvHoaDon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvHoaDon.CellBorderStyle = DataGridViewCellBorderStyle.Single;

            // Header nền xám, chữ trắng, cao hơn một chút
            dgvHoaDon.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(80, 80, 80);
            dgvHoaDon.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHoaDon.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvHoaDon.ColumnHeadersHeight = 50;

            dgvHoaDon.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvHoaDon.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 180, 200);
            dgvHoaDon.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.RowHeadersVisible = false;

            dgvHoaDon.RowTemplate.Height = 50;
            dgvHoaDon.RowTemplate.DividerHeight = 6;

            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.ScrollBars = ScrollBars.Vertical;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvHoaDon.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Điều chỉnh tỉ lệ cột bằng FillWeight
            try
            {
                dataGridViewTextBoxColumn1.FillWeight = 30; // STT
                dataGridViewTextBoxColumn2.FillWeight = 110; // Mã hóa đơn
                dataGridViewTextBoxColumn3.FillWeight = 100; // Ngày bán
                dataGridViewTextBoxColumn4.FillWeight = 180; // Khách hàng
                dataGridViewTextBoxColumn5.FillWeight = 120; // Nhân viên
                dataGridViewTextBoxColumn6.FillWeight = 100; // Thanh toán
                dataGridViewTextBoxColumn7.FillWeight = 120; // Khuyến mãi
                dataGridViewTextBoxColumn8.FillWeight = 120; // Tổng tiền
                XemChiTiet.FillWeight = 90; // Chi tiết
            }
            catch { }
        }

        // ================= LOAD COMBO TÌM KIẾM =================
        private void LoadComboTimKiem()
        {
            var listTieuChi = new List<string>()
            {
                "Tất cả",
                "Mã hóa đơn",
                "Ngày bán",
                "Khách hàng",
                "Nhân viên",
                "Thanh toán",
                "Khuyến mãi",
                "Tổng Tiền"
            };

            cbTimKiem.DataSource = listTieuChi;
            cbTimKiem.SelectedIndex = 0; // Mặc định chọn "Tất cả"
        }

        // ================= LOAD HÓA ĐƠN =================
        private async Task LoadHoaDon()
        {
            try
            {
                var data = _context.HoaDonBans
                    .Include(x => x.MaKhachHangNavigation)
                    .Include(x => x.MaNhanVienNavigation)
                    .Include(x => x.MaKhuyenMaiNavigation)
                    .Include(x => x.MaHtttNavigation)
                    .OrderByDescending(x => x.NgayBan)
                    .ToList();

                dgvHoaDon.Rows.Clear();

                int stt = 1;

                foreach (var hd in data)
                {
                    dgvHoaDon.Rows.Add(
                        stt++,
                        "HD" + hd.MaHoaDon.ToString("D5"),
                        hd.NgayBan?.ToString("dd/MM/yyyy") ?? "",
                        hd.MaKhachHangNavigation?.HoTen ?? "Khách lẻ",
                        hd.MaNhanVienNavigation?.HoTen ?? "",
                        hd.MaHtttNavigation?.TenHttt ?? "",
                        hd.MaKhuyenMaiNavigation?.TenChuongTrinh ?? "",
                        string.Format("{0:N0} VND", hd.TongTien ?? 0),
                        "Xem chi tiết"
                    );
                }

                ApplyRowStyle();

                lblTongDon.Text = "Tổng đơn: " + data.Count;

                lblTongDoanhThu.Text = "Tổng doanh thu: " +
                    string.Format("{0:N0} VND",
                    data.Sum(x => x.TongTien ?? 0));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        // ================= STYLE ROW =================
        private void ApplyRowStyle()
        {
            for (int i = 0; i < dgvHoaDon.Rows.Count; i++)
            {
                DataGridViewRow row = dgvHoaDon.Rows[i];

                row.DefaultCellStyle.SelectionBackColor =
                    Color.FromArgb(255, 170, 190);

                if (i % 2 == 0)
                {
                    // trắng
                    row.DefaultCellStyle.BackColor = Color.White;
                }
                else
                {
                    // hồng
                    row.DefaultCellStyle.BackColor =
                        Color.FromArgb(255, 220, 225);
                }

                row.DefaultCellStyle.ForeColor = Color.Black;

                // khoảng cách giữa các dòng
                row.Height = 55;

                row.DividerHeight = 6;
            }
        }

        // ================= SEARCH ĐA NĂNG =================
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.ToLower().Trim();
            string tieuChi = cbTimKiem.SelectedItem?.ToString() ?? "Tất cả";

            // Lấy toàn bộ dữ liệu gốc ra trước
            var baseData = _context.HoaDonBans
                .Include(x => x.MaKhachHangNavigation)
                .Include(x => x.MaNhanVienNavigation)
                .Include(x => x.MaKhuyenMaiNavigation)
                .Include(x => x.MaHtttNavigation)
                .OrderByDescending(x => x.NgayBan)
                .ToList();

            // Lọc dữ liệu dựa trên tiêu chí
            var dataFiltered = baseData.Where(hd =>
            {
                if (string.IsNullOrEmpty(keyword)) return true;

                // Chuẩn bị chuỗi so sánh an toàn
                string maHD = "hd" + hd.MaHoaDon.ToString("D5");
                string ngayBan = hd.NgayBan?.ToString("dd/MM/yyyy") ?? "";
                string khachHang = hd.MaKhachHangNavigation?.HoTen?.ToLower() ?? "khách lẻ";
                string nhanVien = hd.MaNhanVienNavigation?.HoTen?.ToLower() ?? "";
                string thanhToan = hd.MaHtttNavigation?.TenHttt?.ToLower() ?? "";
                string khuyenMai = hd.MaKhuyenMaiNavigation?.TenChuongTrinh?.ToLower() ?? "";

                switch (tieuChi)
                {
                    case "Mã hóa đơn": return maHD.Contains(keyword);
                    case "Ngày bán": return ngayBan.Contains(keyword);
                    case "Khách hàng": return khachHang.Contains(keyword);
                    case "Nhân viên": return nhanVien.Contains(keyword);
                    case "Thanh toán": return thanhToan.Contains(keyword);
                    case "Khuyến mãi": return khuyenMai.Contains(keyword);
                    case "Tổng Tiền":
                        string tongTien = (hd.TongTien ?? 0).ToString("N0");
                        return tongTien.Contains(keyword);
                    case "Tất cả":
                    default:
                        return maHD.Contains(keyword) ||
                               ngayBan.Contains(keyword) ||
                               khachHang.Contains(keyword) ||
                               nhanVien.Contains(keyword) ||
                               thanhToan.Contains(keyword) ||
                               khuyenMai.Contains(keyword);
                }
            }).ToList();

            // Đổ dữ liệu đã lọc ra Grid
            dgvHoaDon.Rows.Clear();
            int stt = 1;
            foreach (var hd in dataFiltered)
            {
                dgvHoaDon.Rows.Add(
                    stt++,
                    "HD"+hd.MaHoaDon.ToString("D5"),
                    hd.NgayBan?.ToString("dd/MM/yyyy") ?? "",
                    hd.MaKhachHangNavigation?.HoTen ?? "Khách lẻ",
                    hd.MaNhanVienNavigation?.HoTen ?? "",
                    hd.MaHtttNavigation?.TenHttt ?? "",
                    hd.MaKhuyenMaiNavigation?.TenChuongTrinh ?? "",
                    string.Format("{0:N0} VND", hd.TongTien ?? 0),
                    "Xem chi tiết"
                );
            }
            ApplyRowStyle();

            // Cập nhật lại thống kê phía dưới theo kết quả tìm kiếm
            lblTongDon.Text = "Tổng đơn: " + dataFiltered.Count;
            lblTongDoanhThu.Text = "Tổng doanh thu: " +
                string.Format("{0:N0} VND", dataFiltered.Sum(x => x.TongTien ?? 0));
        }

        // ================= DÙNG MŨI TÊN ĐỂ XUỐNG DGV =================
        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                if (dgvHoaDon.Rows.Count > 0)
                {
                    dgvHoaDon.Focus();
                    // Nếu chưa chọn dòng nào, mặc định chọn dòng đầu tiên (cột 2 để tránh bị lỗi hiển thị)
                    if (dgvHoaDon.CurrentRow == null || dgvHoaDon.CurrentRow.Index < 0)
                    {
                        dgvHoaDon.CurrentCell = dgvHoaDon.Rows[0].Cells[2];
                    }
                    e.Handled = true;
                }
            }
        }

        // ================= BUTTON TẠO =================
        private void btnTao_Click(object sender, EventArgs e)
        {
            Forms.frmTaoHoaDon frm = new Forms.frmTaoHoaDon();
            frm.ShowDialog();
            // THÊM DÒNG NÀY: Để lưới tự động load lại dữ liệu mới nhất sau khi tắt form Tạo Hóa Đơn
            LoadHoaDon();
        }

        private void dgvHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            // Kiểm tra xem có click đúng vào cột "XemChiTiet" không (Và không phải click vào tiêu đề)
            if (e.RowIndex >= 0 && dgvHoaDon.Columns[e.ColumnIndex].Name == "XemChiTiet")
            {
                // Lấy Mã Hóa Đơn ở cột số 1 (cột dataGridViewTextBoxColumn2 đang bị ẩn)
                int maHD = Convert.ToInt32(dgvHoaDon.Rows[e.RowIndex].Cells[1].Value.ToString().Replace("HD", ""));
                Forms.frmChiTietHoaDon frm = new Forms.frmChiTietHoaDon(maHD,false);
                frm.ShowDialog();
            }
        }

        private UIContextMenuStrip taoMenuChuotPhai()
        {
            UIContextMenuStrip menu = new UIContextMenuStrip();
            menu.Font = new Font("Segoe UI", 11F);

            // 1. Nút Sửa
            ToolStripMenuItem itemSua = new ToolStripMenuItem("Sửa hóa đơn");
            itemSua.Image = null; // Sau này bạn có thể gán Icon vào đây (Properties.Resources.IconSua)
            itemSua.Click += (s, e) =>
            {
                int maHD = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells[1].Value.ToString().Replace("HD", ""));
                // Truyền mã HD vào Form Tạo Hóa Đơn để sửa (Bạn cần update form frmTaoHoaDon để nhận tham số này)
                MessageBox.Show("Chức năng Sửa Hóa đơn số: " + maHD, "Đang phát triển");
            };
            menu.Items.Add(itemSua);

            // 2. Nút In PDF
            ToolStripMenuItem itemIn = new ToolStripMenuItem("Xuất / In Hóa Đơn (PDF)");
            itemIn.Click += (s, e) =>
            {
                int maHD = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells[1].Value.ToString().Replace("HD", ""));
                MessageBox.Show("Chức năng tạo PDF cho Hóa đơn số: " + maHD, "Đang phát triển");
            };
            menu.Items.Add(itemIn);

            // Vạch kẻ ngang phân cách
            menu.Items.Add(new ToolStripSeparator());

            // 3. Nút Hủy
            ToolStripMenuItem itemHuy = new ToolStripMenuItem("Hủy đơn hàng này");
            itemHuy.ForeColor = Color.Red; // Cảnh báo màu đỏ
            itemHuy.Click += (s, e) =>
            {
                int maHD = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells[1].Value.ToString().Replace("HD", ""));
                var res = MessageBox.Show($"Bạn có chắc chắn muốn HỦY hóa đơn {maHD} không?\nSố lượng sản phẩm sẽ được hoàn lại vào kho.", "Xác nhận Hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (res == DialogResult.Yes)
                {
                    // TODO: Viết code Update TrangThai = 'Đã hủy' và cộng lại kho ở đây
                    MessageBox.Show("Đã hủy thành công!", "Thông báo");
                }
            };
            menu.Items.Add(itemHuy);

            return menu;
        }
        private void dgvHoaDon_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            // Nếu người dùng click Chuột Phải (Right) và không click vào Tiêu đề cột (RowIndex >= 0)
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                // Ép DataGridView bôi đen đúng cái dòng vừa click chuột phải
                dgvHoaDon.ClearSelection();
                dgvHoaDon.Rows[e.RowIndex].Selected = true;
                dgvHoaDon.CurrentCell = dgvHoaDon.Rows[e.RowIndex].Cells[2];

                // Hiển thị Menu tại đúng vị trí con trỏ chuột
                UIContextMenuStrip menu = taoMenuChuotPhai();
                menu.Show(Cursor.Position);
            }
        }

        private void dgvHoaDon_KeyDown(object sender, KeyEventArgs e)
        {
            // Nếu lưới trống hoặc chưa chọn dòng nào thì thoát luôn
            if (dgvHoaDon.CurrentRow == null || dgvHoaDon.CurrentRow.Index < 0) return;

            // Lấy Mã Hóa Đơn của dòng đang được chọn sáng (Cột số 1 đang ẩn)
            int maHD = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells[1].Value.ToString().Replace("HD", ""));

            // 1. Phím Enter -> Xem / Sửa chi tiết
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Chặn hành vi tự động nhảy xuống dòng của phím Enter trong DataGridView

                // Tái sử dụng lại Form Xem chi tiết nãy vừa làm
                Forms.frmChiTietHoaDon frm = new Forms.frmChiTietHoaDon(maHD);
                frm.ShowDialog();
            }
            // 2. Tổ hợp phím Ctrl + P -> Xuất In Hóa Đơn
            else if (e.Control && e.KeyCode == Keys.P)
            {
                e.SuppressKeyPress = true;
                MessageBox.Show("Sẽ mở tính năng In PDF cho Hóa đơn: " + maHD, "Đang phát triển", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            // 3. Phím Delete -> Xóa / Hủy Hóa Đơn
            else if (e.KeyCode == Keys.Delete)
            {
                e.SuppressKeyPress = true;
                var res = MessageBox.Show($"Bạn có chắc chắn muốn HỦY hóa đơn {maHD} không?\nSố lượng sản phẩm sẽ được hoàn lại vào kho.", "Xác nhận Hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (res == DialogResult.Yes)
                {
                    // TODO: Viết code Update TrangThai = 'Đã hủy' và cộng lại kho ở đây (sẽ làm ở bước sau)
                    MessageBox.Show("Đã hủy thành công!", "Thông báo");
                }
            }
        }

        private void dgvHoaDon_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem người dùng có click trúng dòng dữ liệu hợp lệ không (Bỏ qua việc click vào Tiêu đề cột)
            if (e.RowIndex >= 0)
            {
                try
                {
                    // Lấy Mã Hóa Đơn từ cột số 1 của dòng vừa click
                    int maHD = Convert.ToInt32(dgvHoaDon.Rows[e.RowIndex].Cells[1].Value.ToString().Replace("HD", ""));

                    // Mở Form Chi Tiết và truyền mã vào
                    Forms.frmChiTietHoaDon frm = new Forms.frmChiTietHoaDon(maHD);

                    // Nếu bên trong form chi tiết có thao tác XÓA hóa đơn, nó sẽ trả về OK
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        // Tải lại lưới dữ liệu để cập nhật (hóa đơn bị xóa sẽ biến mất)
                        LoadHoaDon();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi mở chi tiết hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                // Nhấn F2: Thêm Sản Phẩm Mới
                case Keys.F2:
                case Keys.Control | Keys.N:
                    btnTao_Click(null, null);
                    return true;

                // Nhấn F3: Đưa con trỏ chuột vào ô Tìm Kiếm
                case Keys.F3:
                case Keys.Control | Keys.F:
                    txtTimKiem.Focus();
                    txtTimKiem.SelectAll();
                    return true;

                // Nhấn F5: Làm mới/Tải lại danh sách
                case Keys.F5:
                    _ = LoadHoaDon(); // Gọi hàm async
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}