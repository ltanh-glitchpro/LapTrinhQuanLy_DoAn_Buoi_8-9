using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Sunny.UI;
using QLBanHang.Data;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Text;
using System.Drawing.Drawing2D;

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
            cbTimKiem.SelectedIndex = 0; // Mặc định tìm kiếm theo Mã Hóa Đơn

            ApplyGridStyle();
            SetupContextMenu();

            btnTao.Click += btnTao_Click;
            btnXoa.Click += btnXoa_Click;
            btnXuatExcel.Click += btnXuatExcel_Click;
            btnNhapExcel.Click += btnNhapExcel_Click;

            txtTimKiem.TextChanged += TxtTimKiem_TextChanged;
            cbTimKiem.SelectedIndexChanged += (s, e) => LoadHoaDon();
            dgvHoaDon.CellContentClick += dgvHoaDon_CellContentClick;

            this.Load += UC_DonHang_Load;
        }

        // ================= HÀM HỖ TRỢ BO GÓC GIỐNG UC_KhachHang =================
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

        // ================= STYLE LƯỚI ĐẸP & BO GÓC =================
        private void ApplyGridStyle()
        {
            if (dgvHoaDon == null) return;

            // Ép lưới bo tròn góc
            dgvHoaDon.SizeChanged += (s, e) =>
            {
                dgvHoaDon.Region = GetRoundedRegion(new Rectangle(0, 0, dgvHoaDon.Width, dgvHoaDon.Height), 15);
            };

            dgvHoaDon.Style = UIStyle.Custom;
            dgvHoaDon.EnableHeadersVisualStyles = false;
            dgvHoaDon.BorderStyle = BorderStyle.None;
            dgvHoaDon.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvHoaDon.GridColor = Color.FromArgb(80, 80, 100);
            dgvHoaDon.RowTemplate.Height = 45;
            dgvHoaDon.DefaultCellStyle.Padding = new Padding(5, 5, 5, 5);

            dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHoaDon.ColumnHeadersHeight = 50;
            dgvHoaDon.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 35);
            dgvHoaDon.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHoaDon.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            dgvHoaDon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

            dgvHoaDon.BackgroundColor = Color.FromArgb(45, 45, 60);
            dgvHoaDon.StripeOddColor = Color.FromArgb(45, 45, 60);
            dgvHoaDon.StripeEvenColor = Color.FromArgb(55, 55, 70);

            dgvHoaDon.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 60);
            dgvHoaDon.DefaultCellStyle.ForeColor = Color.White;
            dgvHoaDon.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 170, 190);
            dgvHoaDon.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.MultiSelect = true; // Cho phép giữ Ctrl để chọn nhiều dòng
        }

        void ApplyRoundedCornersUC()
        {
            int controlRadius = 20;
            this.Region = GetRoundedRegion(new Rectangle(0, 0, this.Width, this.Height), controlRadius);
        }

        private void UC_DonHang_Resize(object sender, EventArgs e)
        {
            ApplyRoundedCornersUC();
        }

        private void UC_DonHang_Load(object sender, EventArgs e)
        {
            if (!this.DesignMode)
            {
                ApplyRoundedCornersUC();
                this.Resize += UC_DonHang_Resize;
            }
            LoadHoaDon();
        }
        // ================= TẢI DỮ LIỆU & ĐỊNH DẠNG MÃ HD =================
        private void LoadHoaDon()
        {
            try
            {
                // Bước 1: Biến từ khóa nhập vào thành CHỮ THƯỜNG để không phân biệt hoa/thường
                string keyword = txtTimKiem.Text.Trim().ToLower();
                string tieuChi = cbTimKiem.Text;

                var query = _context.HoaDonBans
                                    .Include(h => h.MaKhachHangNavigation)
                                    .Include(h => h.MaNhanVienNavigation)
                                    .Include(h => h.MaHtttNavigation)
                                    .AsEnumerable();

                // Bước 2: Lọc dữ liệu (Đã thêm các lớp bảo vệ != null để tìm kiếm mượt mà không lỗi)
                if (!string.IsNullOrEmpty(keyword))
                {
                    if (tieuChi == "Mã Hóa Đơn")
                    {
                        query = query.Where(h => h.MaHoaDon.ToString().Contains(keyword) || ("hd" + h.MaHoaDon.ToString()).Contains(keyword));
                    }
                    else if (tieuChi == "Tên Khách Hàng")
                    {
                        query = query.Where(h => h.MaKhachHangNavigation != null && h.MaKhachHangNavigation.HoTen.ToLower().Contains(keyword));
                    }
                    else if (tieuChi == "Điện Thoại")
                    {
                        query = query.Where(h => h.MaKhachHangNavigation != null && h.MaKhachHangNavigation.DienThoai.Contains(keyword));
                    }
                    else if (tieuChi == "Thu Ngân")
                    {
                        query = query.Where(h => h.MaNhanVienNavigation != null && h.MaNhanVienNavigation.HoTen.ToLower().Contains(keyword));
                    }
                    else if (tieuChi == "Thanh Toán")
                    {
                        query = query.Where(h => h.MaHtttNavigation != null && h.MaHtttNavigation.TenHttt.ToLower().Contains(keyword));
                    }
                    else if (tieuChi == "Tổng Tiền")
                    {
                        query = query.Where(h => h.TongTien.ToString().Contains(keyword));
                    }
                    else if (tieuChi == "Ngày Bán")
                    {
                        query = query.Where(h => h.NgayBan.HasValue && h.NgayBan.Value.ToString("dd/MM/yyyy HH:mm").Contains(keyword));
                    }
                    else if (tieuChi == "Tất cả")
                    {
                        query = query.Where(h =>
                            (h.MaHoaDon.ToString().Contains(keyword)) ||
                            (("hd" + h.MaHoaDon.ToString()).Contains(keyword)) ||
                            (h.MaKhachHangNavigation != null && h.MaKhachHangNavigation.HoTen.ToLower().Contains(keyword)) ||
                            (h.MaKhachHangNavigation != null && h.MaKhachHangNavigation.DienThoai.Contains(keyword)) ||
                            (h.MaNhanVienNavigation != null && h.MaNhanVienNavigation.HoTen.ToLower().Contains(keyword)) ||
                            (h.MaHtttNavigation != null && h.MaHtttNavigation.TenHttt.ToLower().Contains(keyword)) ||
                            (h.TongTien.ToString().Contains(keyword)) ||
                            (h.NgayBan.HasValue && h.NgayBan.Value.ToString("dd/MM/yyyy HH:mm").Contains(keyword))
                        );
                    }
                }

                var danhSach = query.OrderByDescending(h => h.NgayBan).ToList();
                dgvHoaDon.Rows.Clear();

                decimal tongDoanhThu = 0;
                int stt = 1;

                foreach (var hd in danhSach)
                {
                    dgvHoaDon.Rows.Add(
                        stt++,
                        "HD" + hd.MaHoaDon.ToString("D4"),
                        hd.MaKhachHangNavigation?.HoTen ?? "Khách lẻ",
                        hd.MaKhachHangNavigation?.DienThoai ?? "",
                        hd.MaNhanVienNavigation?.HoTen ?? "Unknown",
                        hd.NgayBan?.ToString("dd/MM/yyyy HH:mm"),
                        hd.MaHtttNavigation?.TenHttt ?? "Tiền mặt",
                        (hd.TongTien ?? 0).ToString("N0") + " đ"
                    );
                    tongDoanhThu += hd.TongTien ?? 0;
                }

                lblTongDon.Text = $"Tổng số đơn: {danhSach.Count}";
                lblTongDoanhThu.Text = $"Doanh thu: {tongDoanhThu.ToString("N0")} đ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtTimKiem_TextChanged(object sender, EventArgs e) { LoadHoaDon(); }

        // ================= CÁC CHỨC NĂNG =================
        private void btnTao_Click(object sender, EventArgs e)
        {
            Forms.frmTaoHoaDon frm = new Forms.frmTaoHoaDon();
            if (frm.ShowDialog() == DialogResult.OK) LoadHoaDon();
        }

        // HÀM HỖ TRỢ: CHUYỂN "HD0001" NGƯỢC LẠI THÀNH SỐ 1
        private int LayMaHDCuaDongDuocChon()
        {
            string maChuVaSo = dgvHoaDon.SelectedRows[0].Cells["colMaHD"].Value.ToString();
            return int.Parse(maChuVaSo.Replace("HD", ""));
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.SelectedRows.Count == 0) { MessageBox.Show("Vui lòng chọn 1 hóa đơn để Sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            int maHD = LayMaHDCuaDongDuocChon(); // Đã chuyển đổi chữ về số DB hiểu được
            Forms.frmChiTietHoaDon frm = new Forms.frmChiTietHoaDon(maHD);
            frm.ShowDialog();
            LoadHoaDon();
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 hóa đơn cần Xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1. Gom tất cả các Mã Hóa Đơn đang được chọn
            List<int> danhSachMaHD = new List<int>();
            foreach (DataGridViewRow row in dgvHoaDon.SelectedRows)
            {
                string maChuVaSo = row.Cells["colMaHD"].Value.ToString();
                int maHD = int.Parse(maChuVaSo.Replace("HD", ""));
                danhSachMaHD.Add(maHD);
            }

            string thongBao = danhSachMaHD.Count == 1
                ? $"Bạn có chắc muốn XÓA hóa đơn HD{danhSachMaHD[0]:D4} và HOÀN TRẢ hàng vào kho?"
                : $"Bạn có chắc muốn XÓA {danhSachMaHD.Count} hóa đơn đã chọn và HOÀN TRẢ hàng vào kho?";

            if (MessageBox.Show(thongBao, "Xác nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    int countXoa = 0;
                    using (var transaction = await _context.Database.BeginTransactionAsync())
                    {
                        try
                        {
                            foreach (int maHD in danhSachMaHD)
                            {
                                var hd = await _context.HoaDonBans
                                    .Include(h => h.ChiTietHoaDonBans)
                                    .FirstOrDefaultAsync(h => h.MaHoaDon == maHD);

                                if (hd != null)
                                {
                                    // =====================================================================
                                    // BƯỚC 1: XÓA DỮ LIỆU ĐỔI TRẢ (Giải quyết triệt để lỗi FK_DoiTra_HoaDon)
                                    // =====================================================================
                                    var listDoiTra = await _context.DoiTraHangs.Where(dt => dt.MaHoaDon == maHD).ToListAsync();
                                    if (listDoiTra.Any())
                                    {
                                        _context.DoiTraHangs.RemoveRange(listDoiTra);
                                    }

                                    // =====================================================================
                                    // BƯỚC 2: HOÀN KHO & XÓA CHI TIẾT HÓA ĐƠN
                                    // =====================================================================
                                    foreach (var ct in hd.ChiTietHoaDonBans)
                                    {
                                        var sp = await _context.SanPhams.FindAsync(ct.MaSanPham);
                                        if (sp != null) sp.SoLuongTon += ct.SoLuong;
                                    }
                                    _context.ChiTietHoaDonBans.RemoveRange(hd.ChiTietHoaDonBans);

                                    // =====================================================================
                                    // BƯỚC 3: XÓA HÓA ĐƠN CHA
                                    // =====================================================================
                                    _context.HoaDonBans.Remove(hd);

                                    countXoa++;
                                }
                            }

                            await _context.SaveChangesAsync();
                            await transaction.CommitAsync();

                            MessageBox.Show($"Đã xóa thành công {countXoa} hóa đơn (bao gồm cả lịch sử đổi trả) và hoàn kho!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadHoaDon();
                        }
                        catch (Exception ex)
                        {
                            await transaction.RollbackAsync();
                            throw ex;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Bắt lỗi InnerException để hiển thị thông báo rõ ràng hơn nếu còn lỗi Database khác
                    string loiChiTiet = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    MessageBox.Show("Lỗi khi xóa: " + loiChiTiet, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV File|*.csv", FileName = "Backup_DonHang.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();

                    // Cấu trúc chuẩn để Import ngược lại:
                    sb.AppendLine("MaHoaDonGoc,MaKhachHang,MaNhanVien,NgayBan,MaHttt,MaSanPham,SoLuong,DonGiaBan");

                    // Lấy toàn bộ Hóa Đơn kèm theo Chi Tiết trực tiếp từ Database (Sử dụng Entity Framework)
                    var listHD = _context.HoaDonBans.Include(h => h.ChiTietHoaDonBans).ToList();

                    foreach (var hd in listHD)
                    {
                        string maKhach = hd.MaKhachHang?.ToString() ?? ""; // Khách lẻ thì để trống
                        string ngayBan = hd.NgayBan?.ToString("dd/MM/yyyy HH:mm") ?? DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                        foreach (var ct in hd.ChiTietHoaDonBans)
                        {
                            // Ghi từng dòng chi tiết (Mỗi dòng chi tiết mang theo thông tin hóa đơn tổng)
                            sb.AppendLine($"{hd.MaHoaDon},{maKhach},{hd.MaNhanVien},{ngayBan},{hd.MaHttt},{ct.MaSanPham},{ct.SoLuong},{ct.DonGiaBan}");
                        }
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Xuất file Backup thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Lỗi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private async void btnNhapExcel_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog() { Filter = "CSV File|*.csv", Title = "Chọn file Backup Đơn Hàng" };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] lines = File.ReadAllLines(ofd.FileName, Encoding.UTF8);
                    if (lines.Length <= 1)
                    {
                        MessageBox.Show("File trống hoặc không có dữ liệu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Nhóm các dòng theo MaHoaDonGoc (Cột 0) để biết chi tiết nào thuộc hóa đơn nào
                    var groupedOrders = lines.Skip(1)
                        .Where(l => !string.IsNullOrWhiteSpace(l))
                        .Select(l => l.Split(','))
                        .Where(arr => arr.Length >= 8)
                        .GroupBy(arr => arr[0]);

                    int countThanhCong = 0;
                    int countBoQua = 0; // Thêm biến này để đếm xem có bao nhiêu đơn bị bỏ qua do đã tồn tại

                    using (var transaction = await _context.Database.BeginTransactionAsync())
                    {
                        try
                        {
                            foreach (var group in groupedOrders)
                            {
                                // ================= THÊM KIỂM TRA TRÙNG LẶP Ở ĐÂY =================
                                int maHoaDonGoc = int.Parse(group.Key);
                                bool daTonTai = await _context.HoaDonBans.AnyAsync(h => h.MaHoaDon == maHoaDonGoc);

                                if (daTonTai)
                                {
                                    countBoQua++;
                                    continue; // Nếu đơn này đã có trong CSDL rồi thì bỏ qua, nhảy sang đơn tiếp theo
                                }
                                // =================================================================

                                var firstRow = group.First();
                                string maKhachStr = firstRow[1].Trim();
                                int maNV = int.Parse(firstRow[2].Trim());
                                DateTime ngayBan = DateTime.ParseExact(firstRow[3].Trim(), "dd/MM/yyyy HH:mm", null);
                                int maHttt = int.Parse(firstRow[4].Trim());

                                // ================= KIỂM TRA MÃ CÓ TỒN TẠI KHÔNG =================
                                int? maKhach = string.IsNullOrEmpty(maKhachStr) ? (int?)null : int.Parse(maKhachStr);

                                if (maKhach.HasValue && !await _context.KhachHangs.AnyAsync(k => k.MaKhachHang == maKhach.Value))
                                    throw new Exception($"Mã khách hàng '{maKhach.Value}' không tồn tại trong hệ thống hiện tại.");

                                if (!await _context.NhanViens.AnyAsync(nv => nv.MaNhanVien == maNV))
                                    throw new Exception($"Mã nhân viên '{maNV}' không tồn tại.");

                                if (!await _context.HinhThucThanhToans.AnyAsync(h => h.MaHttt == maHttt))
                                    throw new Exception($"Mã thanh toán '{maHttt}' không tồn tại.");

                                // ================= TẠO HÓA ĐƠN =================
                                HoaDonBan hdNew = new HoaDonBan
                                {
                                    MaKhachHang = maKhach,
                                    MaNhanVien = maNV,
                                    NgayBan = ngayBan,
                                    MaHttt = maHttt,
                                    TongTien = 0
                                };
                                _context.HoaDonBans.Add(hdNew);
                                await _context.SaveChangesAsync(); // Lưu tạm để DB cấp Mã Hóa Đơn mới

                                decimal tongTienHang = 0;

                                // ================= XỬ LÝ CHI TIẾT & TRỪ KHO =================
                                foreach (var row in group)
                                {
                                    int maSP = int.Parse(row[5].Trim());
                                    int soLuong = int.Parse(row[6].Trim());
                                    decimal donGia = decimal.Parse(row[7].Trim());
                                    decimal thanhTien = soLuong * donGia;

                                    var sp = await _context.SanPhams.FindAsync(maSP);
                                    if (sp == null)
                                        throw new Exception($"Mã sản phẩm '{maSP}' không có trong hệ thống.");

                                    if (sp.SoLuongTon < soLuong)
                                        throw new Exception($"Sản phẩm '{sp.TenSanPham}' (Mã: {maSP}) không đủ tồn kho. Tồn: {sp.SoLuongTon}, Cần: {soLuong}");

                                    sp.SoLuongTon -= soLuong; // Trừ tồn kho

                                    ChiTietHoaDonBan ctNew = new ChiTietHoaDonBan
                                    {
                                        MaHoaDon = hdNew.MaHoaDon, // Lấy mã mới vừa sinh ra
                                        MaSanPham = maSP,
                                        SoLuong = soLuong,
                                        DonGiaBan = donGia,
                                        ThanhTien = thanhTien
                                    };
                                    _context.ChiTietHoaDonBans.Add(ctNew);
                                    tongTienHang += thanhTien;
                                }

                                // Cập nhật lại tổng tiền
                                hdNew.TongTien = tongTienHang;
                                _context.HoaDonBans.Update(hdNew);
                                await _context.SaveChangesAsync();

                                countThanhCong++;
                            }

                            // Nếu qua được hết vòng lặp không lỗi lầm gì thì mới COMMIT
                            await transaction.CommitAsync();

                            // Cập nhật lại câu thông báo cho rõ ràng
                            string thongBao = $"Đã Import (Khôi phục) thành công {countThanhCong} hóa đơn mới vào hệ thống!";
                            if (countBoQua > 0)
                            {
                                thongBao += $"\nBỏ qua {countBoQua} hóa đơn vì đã tồn tại sẵn trong CSDL.";
                            }
                            MessageBox.Show(thongBao, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadHoaDon();
                        }
                        catch (Exception ex)
                        {
                            // Lỗi gì thì Rollback hủy hết thao tác
                            await transaction.RollbackAsync();
                            MessageBox.Show("Quá trình Import bị từ chối, không có dữ liệu nào được thêm vào.\nLý do: " + ex.Message, "Lỗi Nghiệp Vụ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi đọc file Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvHoaDon.Columns[e.ColumnIndex].Name == "colXemChiTiet")
            {
                string maChuVaSo = dgvHoaDon.Rows[e.RowIndex].Cells["colMaHD"].Value.ToString();
                int maHD = int.Parse(maChuVaSo.Replace("HD", ""));

                Forms.frmChiTietHoaDon frm = new Forms.frmChiTietHoaDon(maHD, false);
                if (frm.ShowDialog() == DialogResult.OK) LoadHoaDon();
            }
        }

        // ================= PHÍM TẮT (SHORTCUTS) =================
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F2: btnTao_Click(null, null); return true;
                case Keys.F3: txtTimKiem.Focus(); txtTimKiem.SelectAll(); return true;
                case Keys.F4: btnSua_Click(null, null); return true;
                case Keys.Delete: btnXoa_Click(null, null); return true;
                case Keys.Control | Keys.S: btnXuatExcel_Click(null, null); return true;
                case Keys.F5: LoadHoaDon(); return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Chức nặng click chuột phải trên dòng đơn hàng
        private void SetupContextMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Xem chi tiết", null, (s, e) => {
                if (dgvHoaDon.SelectedRows.Count > 0)
                {
                    int maHD = LayMaHDCuaDongDuocChon();
                    Forms.frmChiTietHoaDon frm = new Forms.frmChiTietHoaDon(maHD, false);
                    if (frm.ShowDialog() == DialogResult.OK) LoadHoaDon();
                }
            });
            menu.Items.Add("Xóa", null, btnXoa_Click);
            // THÊM DÒNG NÀY VÀO ĐÂY:
            menu.Items.Add("Đổi / Trả Hàng", null, (s, e) => XuLyDoiTraHang());

            dgvHoaDon.ContextMenuStrip = menu;

            dgvHoaDon.CellMouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    // QUAN TRỌNG: Chỉ Clear selection nếu người dùng click chuột phải vào một dòng CHƯA được chọn.
                    // Nếu click chuột phải vào một trong những dòng ĐÃ chọn (đang bôi đen) thì GIỮ NGUYÊN để thực hiện xóa nhiều.
                    if (!dgvHoaDon.Rows[e.RowIndex].Selected)
                    {
                        dgvHoaDon.ClearSelection();
                        dgvHoaDon.Rows[e.RowIndex].Selected = true;
                    }
                }
            };
        }
        private async void XuLyDoiTraHang()
        {
            // 1. Kiểm tra xem đã chọn hóa đơn nào chưa
            if (dgvHoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 hóa đơn để làm thủ tục Đổi/Trả!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy mã hóa đơn đang được bôi đen
            int maHD = LayMaHDCuaDongDuocChon();

            // 2. Kiểm tra xem hóa đơn này đã bị Đổi/Trả trước đó chưa
            bool daDoiTra = await _context.DoiTraHangs.AnyAsync(dt => dt.MaHoaDon == maHD);
            if (daDoiTra)
            {
                MessageBox.Show($"Hóa đơn HD{maHD:D4} này ĐÃ ĐƯỢC LÀM THỦ TỤC ĐỔI/TRẢ trước đó rồi, không thể thực hiện lại!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn làm thủ tục TRẢ HÀNG cho hóa đơn HD{maHD:D4}?\nHệ thống sẽ hoàn tiền và cộng lại hàng vào tồn kho.", "Xác nhận Trả hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        // Kéo hóa đơn và chi tiết lên
                        var hd = await _context.HoaDonBans
                                             .Include(h => h.ChiTietHoaDonBans)
                                             .FirstOrDefaultAsync(h => h.MaHoaDon == maHD);

                        if (hd != null)
                        {
                            // 3. Hoàn lại số lượng tồn kho cho các sản phẩm trong đơn này
                            foreach (var ct in hd.ChiTietHoaDonBans)
                            {
                                var sp = await _context.SanPhams.FindAsync(ct.MaSanPham);
                                if (sp != null)
                                {
                                    sp.SoLuongTon += ct.SoLuong; // Cộng trả lại kho
                                }
                            }

                            // 4. Tạo lịch sử ghi nhận vào bảng DoiTraHang
                            DoiTraHang dtNew = new DoiTraHang
                            {
                                MaHoaDon = maHD,
                                NgayDoiTra = DateTime.Now,
                                LyDoDoiTra = "Khách hàng trả lại toàn bộ đơn", // Bạn có thể làm Form để gõ lý do sau
                                TongTienHoanTra = hd.TongTien // Hoàn 100% tiền
                            };
                            _context.DoiTraHangs.Add(dtNew);

                            // 5. Lưu xuống Database
                            await _context.SaveChangesAsync();
                            await transaction.CommitAsync();

                            MessageBox.Show($"Làm thủ tục trả hàng thành công!\nĐã hoàn số tiền {hd.TongTien:N0} đ và nhập lại sản phẩm vào kho.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadHoaDon(); // Refresh lại lưới
                        }
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        MessageBox.Show("Lỗi khi xử lý trả hàng: " + ex.Message, "Lỗi Nghiệp Vụ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}