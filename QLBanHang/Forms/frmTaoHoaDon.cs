using QLBanHang.Data;
using Sunny.UI;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace QLBanHang.Forms
{
    public partial class frmTaoHoaDon : UIForm
    {
        private QLBHDbContext db = new QLBHDbContext();
        public int id = 0;

        public frmTaoHoaDon()
        {
            InitializeComponent();
            // 1. Tự động sinh Số Hóa Đơn ngẫu nhiên theo thời gian thực
            txtSoHoaDon.Text = "(Mã Tự động sinh)";
            txtSoHoaDon.ReadOnly = true; // Khóa không cho sửa tay

            // 2. Cho phép gõ chữ vào cbKhachHang thay vì chỉ được chọn
            cbKhachHang.DropDownStyle = Sunny.UI.UIDropDownStyle.DropDown;
        }

        private void LoadComboBoxData()
        {
            try
            {
                // ================= 1. KHÁCH HÀNG =================
                var khachHangs = db.KhachHangs
                                   .Select(k => new { k.MaKhachHang, k.HoTen })
                                   .ToList();
                cbKhachHang.DataSource = khachHangs;
                cbKhachHang.DisplayMember = "HoTen";
                cbKhachHang.ValueMember = "MaKhachHang";
                cbKhachHang.SelectedIndex = -1; // Reset trắng ban đầu

                // ================= 2. NHÂN VIÊN =================
                var nhanViens = db.NhanViens
                                  .Select(nv => new { nv.MaNhanVien, nv.HoTen })
                                  .ToList();
                cbNhanVien.DataSource = nhanViens;
                cbNhanVien.DisplayMember = "HoTen";
                cbNhanVien.ValueMember = "MaNhanVien";
                cbNhanVien.SelectedIndex = -1;
                cbNhanVien.SelectedValue = Forms.frmMain.MaNhanVienDangNhap;
                cbNhanVien.Enabled = false;

                // ================= 3. HÌNH THỨC THANH TOÁN =================
                var httts = db.HinhThucThanhToans
                              .Select(h => new { h.MaHttt, h.TenHttt })
                              .ToList();
                cbHTTT.DataSource = httts;
                cbHTTT.DisplayMember = "TenHttt";
                cbHTTT.ValueMember = "MaHttt";
                if (httts.Count > 0) cbHTTT.SelectedIndex = 0; // Mặc định chọn dòng đầu tiên (Tiền mặt)

                // ================= 4. KHUYẾN MÃI (CHỈ LẤY KM CÒN HẠN) =================
                DateTime today = DateTime.Now.Date;
                var khuyenMais = db.KhuyenMais
                                   .Where(km => km.NgayBatDau <= today && km.NgayKetThuc >= today)
                                   .Select(km => new
                                   {
                                       km.MaKhuyenMai,
                                       Display = km.TenChuongTrinh + " (-" + km.PhanTramGiam + "%)"
                                   })
                                   .ToList();

                // Thêm 1 dòng ảo "Không áp dụng" lên đầu danh sách
                khuyenMais.Insert(0, new { MaKhuyenMai = "", Display = "Không áp dụng" });

                cbKhuyenMai.DataSource = khuyenMais;
                cbKhuyenMai.DisplayMember = "Display";
                cbKhuyenMai.ValueMember = "MaKhuyenMai";
                cbKhuyenMai.SelectedIndex = 0; // Mặc định là Không áp dụng

                // ================= 5. SẢN PHẨM =================
                // Chỉ lấy những sản phẩm đang kinh doanh và Số lượng tồn > 0
                var sanPhams = db.SanPhams
                                 .Where(sp => sp.DangKinhDoanh == true && sp.SoLuongTon > 0)
                                 .Select(sp => new { sp.MaSanPham, sp.TenSanPham })
                                 .ToList();
                cbSanPham.DataSource = sanPhams;
                cbSanPham.DisplayMember = "TenSanPham";
                cbSanPham.ValueMember = "MaSanPham";
                cbSanPham.SelectedIndex = -1;

                // ĐĂNG KÝ SỰ KIỆN: Khi người dùng chọn Sản Phẩm -> Tự động nhảy giá bán
                cbSanPham.SelectedIndexChanged += CbSanPham_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Sự kiện tự động nhảy Đơn Giá khi chọn Sản Phẩm
        private void CbSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSanPham.SelectedValue != null && cbSanPham.SelectedIndex != -1)
            {
                // Lấy mã sản phẩm đang chọn
                int maSP = Convert.ToInt32(cbSanPham.SelectedValue);

                // Tìm sản phẩm đó trong Database
                var sp = db.SanPhams.FirstOrDefault(x => x.MaSanPham == maSP);

                if (sp != null)
                {
                    // Hiển thị giá bán ra ô txtDonGia (Chỉ hiện số nguyên không lấy phần thập phân)
                    txtDonGia.Text = Convert.ToInt32(sp.GiaBan).ToString();
                }
            }
            else
            {
                txtDonGia.Text = "0";
            }
        }

        private void ApplyGridBehavior()
        {
            dgvChiTiet.StyleCustomMode = true;
            dgvChiTiet.RectColor = this.BackColor;

            dgvChiTiet.BorderStyle = BorderStyle.None;
            dgvChiTiet.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvChiTiet.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dgvChiTiet.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChiTiet.GridColor = Color.FromArgb(255, 200, 210);
            dgvChiTiet.BackgroundColor = Color.White;

            dgvChiTiet.EnableHeadersVisualStyles = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowTemplate.Height = 50;
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void frmTaoHoaDon_Load(object sender, EventArgs e)
        {
            // 1. Thiết lập mặc định
            dpNgayBan.Value = DateTime.Now;
            txtSoLuong.Text = "1";

            // 2. Định dạng giao diện lưới
            ApplyGridBehavior();

            // 3. Đổ dữ liệu từ Database lên Form
            LoadComboBoxData();
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đầu vào
            if (cbSanPham.SelectedValue == null || cbSanPham.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là một số nguyên lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Lấy thông tin sản phẩm từ giao diện
            int maSP = Convert.ToInt32(cbSanPham.SelectedValue);
            string tenSP = cbSanPham.Text;
            decimal donGia = Convert.ToDecimal(txtDonGia.Text);

            // 3. Truy vấn Database để kiểm tra Tồn Kho
            var spTrongKho = db.SanPhams.FirstOrDefault(x => x.MaSanPham == maSP);
            if (spTrongKho == null) return;

            // 4. Kiểm tra xem sản phẩm này đã có trong lưới (DataGridView) chưa
            DataGridViewRow rowTonTai = null;
            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                if (row.Cells["colMaSP"].Value != null && Convert.ToInt32(row.Cells["colMaSP"].Value) == maSP)
                {
                    rowTonTai = row;
                    break;
                }
            }

            // Tính tổng số lượng nếu sản phẩm đã có sẵn trong lưới
            int tongSoLuongTamTinh = soLuong;
            if (rowTonTai != null)
            {
                tongSoLuongTamTinh += Convert.ToInt32(rowTonTai.Cells["colSoLuong"].Value);
            }

            // 5. So sánh với Số Lượng Tồn Kho
            if (tongSoLuongTamTinh > spTrongKho.SoLuongTon)
            {
                MessageBox.Show($"Sản phẩm '{tenSP}' hiện chỉ còn {spTrongKho.SoLuongTon} cái trong kho!\nKhông đủ số lượng để bán.", "Hết hàng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 6. Tính Thành Tiền = Số lượng * Đơn giá
            decimal thanhTien = tongSoLuongTamTinh * donGia;

            // 7. Cập nhật vào Grid
            if (rowTonTai != null) // Đã có -> Cập nhật số lượng và thành tiền mới
            {
                rowTonTai.Cells["colSoLuong"].Value = tongSoLuongTamTinh;
                rowTonTai.Cells["colThanhTien"].Value = thanhTien;
            }
            else // Chưa có -> Thêm một dòng mới hoàn toàn
            {
                dgvChiTiet.Rows.Add(maSP, tenSP, donGia, soLuong, thanhTien);
            }
            TinhTongTien();
        }


        private void uiSymbolButtonThoat_Click(object sender, EventArgs e)
        {
            // Đóng form hiện tại
            this.Close();
        }

        private void uiSymbolButtonThuNho_Click(object sender, EventArgs e)
        {
            // Thu nhỏ form hiện tại
            this.WindowState = FormWindowState.Minimized;
        }

        private void cbKhuyenMai_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Nếu DGV đang có hàng mà quản lý/thu ngân đổi Khuyến mãi, phải tính lại tiền ngay
            if (dgvChiTiet.Rows.Count > 0)
            {
                TinhTongTien();
            }
        }
        private void cbKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Đảm bảo người dùng đã chọn một khách hàng hợp lệ
            if (cbKhachHang.SelectedValue != null && cbKhachHang.SelectedIndex != -1)
            {
                // Ép kiểu an toàn SelectedValue ra mã khách hàng
                if (int.TryParse(cbKhachHang.SelectedValue.ToString(), out int maKH))
                {
                    // Tìm khách hàng này trong Database
                    var kh = db.KhachHangs.FirstOrDefault(x => x.MaKhachHang == maKH);

                    if (kh != null && kh.DiemTichLuy.HasValue)
                    {
                        int diem = kh.DiemTichLuy.Value;

                        // THIẾT LẬP QUY TẮC GIẢM GIÁ DỰA TRÊN ĐIỂM
                        if (diem >= 50)
                        {
                            // Nếu điểm >= 50: Áp dụng mã VIP (KM13)
                            cbKhuyenMai.SelectedValue = "KM13";
                        }
                        else if (diem >= 20)
                        {
                            // Nếu điểm >= 20: Áp dụng mã Thân thiết (KM02)
                            cbKhuyenMai.SelectedValue = "KM02";
                        }
                        else
                        {
                            // Dưới 20 điểm: Không áp dụng khuyến mãi
                            cbKhuyenMai.SelectedIndex = 0;
                        }

                        // Tránh lỗi nếu mã khuyến mãi đó đã hết hạn (không có trong ComboBox)
                        if (cbKhuyenMai.SelectedIndex == -1)
                        {
                            cbKhuyenMai.SelectedIndex = 0; // Trả về Không áp dụng
                        }
                    }
                }
            }
        }
        private void cbKhachHang_Leave(object sender, EventArgs e)
        {
            string tenKhach = cbKhachHang.Text.Trim();
            if (string.IsNullOrEmpty(tenKhach)) return;

            // Kiểm tra xem tên này đã có trong CSDL chưa
            var khExist = db.KhachHangs.FirstOrDefault(k => k.HoTen.ToLower() == tenKhach.ToLower());

            if (khExist == null)
            {
                // Nếu chưa có -> Tạo mới luôn
                var khMoi = new KhachHang { HoTen = tenKhach, DienThoai = "Chưa có", DiemTichLuy = 0 };
                db.KhachHangs.Add(khMoi);
                db.SaveChanges();

                // Load lại ComboBox và chọn đúng người vừa thêm
                LoadComboBoxData();
                cbKhachHang.SelectedValue = khMoi.MaKhachHang;
            }
        }
        // Hàm tính toán tiền nong
        private void TinhTongTien()
        {
            decimal tongTienHang = 0; // Giá trị của lblVND1

            // 1. Cộng dồn cột Thành Tiền trong DataGridView
            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                if (row.Cells["colThanhTien"].Value != null)
                {
                    tongTienHang += Convert.ToDecimal(row.Cells["colThanhTien"].Value);
                }
            }

            // 2. Tính Giảm giá từ Khuyến Mãi (lblVND2)
            decimal phanTramGiam = 0;
            if (cbKhuyenMai.SelectedValue != null && cbKhuyenMai.SelectedValue.ToString() != "")
            {
                string maKM = cbKhuyenMai.SelectedValue.ToString();
                var km = db.KhuyenMais.FirstOrDefault(x => x.MaKhuyenMai == maKM);
                if (km != null && km.PhanTramGiam.HasValue)
                {
                    phanTramGiam = (decimal)km.PhanTramGiam.Value;
                }
            }

            decimal tienGiam = tongTienHang * (phanTramGiam / 100m);

            // 3. Khách cần trả (lblVND3)
            decimal thanhTien = tongTienHang - tienGiam;

            // Hiển thị lên Label
            lblVND1.Text = "- " + tienGiam.ToString("N0") + " đ";
            lblVND2.Text = thanhTien.ToString("N0") + " đ";
            lblVND3.Text = thanhTien.ToString("N0") + " đ";
        }

        private void btnXoaHoaDon_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem người dùng có đang bôi đen dòng nào không
            if (dgvChiTiet.SelectedRows.Count > 0)
            {
                // Phải dùng vòng lặp ngược hoặc xóa từ danh sách đã chọn
                foreach (DataGridViewRow row in dgvChiTiet.SelectedRows)
                {
                    if (!row.IsNewRow) // Bỏ qua dòng trống cuối cùng
                    {
                        dgvChiTiet.Rows.Remove(row);
                    }
                }

                // Xóa xong phải tính lại tiền!
                TinhTongTien();
            }
            else
            {
                MessageBox.Show("Vui lòng click chọn ít nhất 1 dòng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem giỏ hàng có sản phẩm nào chưa
            if (dgvChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất 1 sản phẩm vào hóa đơn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. HIỆN MESSAGEBOX HỎI XÁC NHẬN THANH TOÁN
            var xacNhan = MessageBox.Show("Bạn có chắc chắn muốn thanh toán hóa đơn này không?", "Xác nhận thanh toán", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (xacNhan == DialogResult.No) return;

            try
            {
                // 3. XỬ LÝ LƯU VÀO DATABASE
                // 3.1 Tính lại tổng tiền cho chắc chắn (tránh parse string từ Label bị lỗi định dạng)
                decimal tongTienHang = 0;
                foreach (DataGridViewRow row in dgvChiTiet.Rows)
                {
                    tongTienHang += Convert.ToDecimal(row.Cells["colThanhTien"].Value);
                }
                decimal phanTramGiam = 0;
                if (cbKhuyenMai.SelectedValue != null && cbKhuyenMai.SelectedValue.ToString() != "")
                {
                    var km = db.KhuyenMais.FirstOrDefault(x => x.MaKhuyenMai == cbKhuyenMai.SelectedValue.ToString());
                    if (km != null) phanTramGiam = km.PhanTramGiam ?? 0;
                }
                decimal tongTienThanhToan = tongTienHang - (tongTienHang * (phanTramGiam / 100m));

                // 3.2 Tạo mới Hóa Đơn Master
                HoaDonBan hd = new HoaDonBan()
                {
                    MaNhanVien = Convert.ToInt32(cbNhanVien.SelectedValue),
                    MaKhachHang = cbKhachHang.SelectedValue != null ? Convert.ToInt32(cbKhachHang.SelectedValue) : (int?)null,
                    MaHttt = cbHTTT.SelectedValue != null ? Convert.ToInt32(cbHTTT.SelectedValue) : (int?)null,
                    MaKhuyenMai = cbKhuyenMai.SelectedValue != null && cbKhuyenMai.SelectedIndex > 0 ? cbKhuyenMai.SelectedValue.ToString() : null,
                    NgayBan = dpNgayBan.Value,
                    TongTien = tongTienThanhToan
                };
                db.HoaDonBans.Add(hd);
                db.SaveChanges(); // Lưu để EF Core tự sinh ra MaHoaDon mới

                // --- CHÈN THÊM ĐOẠN NÀY ĐỂ ĐỒNG BỘ MÃ PDF ---
                // Biến số 1 thành "HD00001"
                string maHoaDonThat = "HD" + hd.MaHoaDon.ToString("D5");
                txtSoHoaDon.Text = maHoaDonThat;
                // 3.3 Lưu Chi Tiết Hóa Đơn và Trừ Số Lượng Tồn Kho
                foreach (DataGridViewRow row in dgvChiTiet.Rows)
                {
                    int maSP = Convert.ToInt32(row.Cells["colMaSP"].Value);
                    int soLuong = Convert.ToInt32(row.Cells["colSoLuong"].Value);

                    ChiTietHoaDonBan ct = new ChiTietHoaDonBan()
                    {
                        MaHoaDon = hd.MaHoaDon,
                        MaSanPham = maSP,
                        SoLuong = soLuong,
                        DonGiaBan = Convert.ToDecimal(row.Cells["colDonGia"].Value)
                    };
                    db.ChiTietHoaDonBans.Add(ct);

                    // Trừ tồn kho
                    var sp = db.SanPhams.FirstOrDefault(x => x.MaSanPham == maSP);
                    if (sp != null) sp.SoLuongTon -= soLuong;
                }

                // 3.4 Cộng điểm tích lũy cho khách hàng (ví dụ: 100.000đ = 1 điểm)
                if (hd.MaKhachHang.HasValue)
                {
                    var kh = db.KhachHangs.FirstOrDefault(x => x.MaKhachHang == hd.MaKhachHang);
                    if (kh != null) kh.DiemTichLuy = (kh.DiemTichLuy ?? 0) + (int)(tongTienThanhToan / 100000);
                }

                db.SaveChanges(); // Lưu toàn bộ chi tiết và tồn kho

                // 4. HIỂN THỊ MESSAGEBOX HỎI IN HÓA ĐƠN
                var hoiIn = MessageBox.Show("Thanh toán thành công!\nBạn có muốn in/xuất hóa đơn này ra file không?", "In hóa đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (hoiIn == DialogResult.Yes)
                {
                    SaveFileDialog sfd = new SaveFileDialog();
                    sfd.Filter = "PDF Files (*.pdf)|*.pdf"; // Chỉ cho phép lưu PDF
                    sfd.FileName = txtSoHoaDon.Text + ".pdf";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        // Gọi hàm xuất PDF xịn sò
                        XuatHoaDonRaFilePDF(sfd.FileName, hd, tongTienHang, tongTienThanhToan);

                        MessageBox.Show("Đã lưu hóa đơn PDF thành công tại:\n" + sfd.FileName, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Mở file PDF lên xem luôn cho nóng
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                        {
                            FileName = sfd.FileName,
                            UseShellExecute = true
                        });
                    }
                }

                // 5. Đóng form. (Bên form UC_DonHang bạn đã viết lệnh LoadHoaDon() ngay dưới dòng ShowDialog nên nó sẽ tự động lấy dữ liệu mới lên dgvHoaDon luôn)
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thanh toán: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void XuatHoaDonRaFilePDF(string filePath, HoaDonBan hd, decimal tongTienHang, decimal thanhTien)
        {
            // 1. Cấu hình Font chữ Tiếng Việt (Bắt buộc phải có để không bị mất chữ)
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
            BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
            // Thay vì chỉ viết chữ Font, ta thêm tiền tố iTextSharp.text vào trước:
            iTextSharp.text.Font fontTitle = new iTextSharp.text.Font(bf, 18, iTextSharp.text.Font.BOLD);
            iTextSharp.text.Font fontBold = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.BOLD);
            iTextSharp.text.Font fontNormal = new iTextSharp.text.Font(bf, 12, iTextSharp.text.Font.NORMAL);

            // 2. Tạo Document PDF với khổ giấy A4
            Document pdfDoc = new Document(PageSize.A4, 30f, 30f, 30f, 30f);
            PdfWriter.GetInstance(pdfDoc, new FileStream(filePath, FileMode.Create));
            pdfDoc.Open();

            // 3. Tiêu đề hóa đơn
            Paragraph title = new Paragraph("HÓA ĐƠN BÁN HÀNG\n\n", fontTitle);
            title.Alignment = Element.ALIGN_CENTER;
            pdfDoc.Add(title);

            // 4. Thông tin chung
            pdfDoc.Add(new Paragraph("Số hóa đơn: " + txtSoHoaDon.Text, fontNormal));
            pdfDoc.Add(new Paragraph("Ngày bán: " + hd.NgayBan?.ToString("dd/MM/yyyy HH:mm"), fontNormal));
            pdfDoc.Add(new Paragraph("Nhân viên: " + cbNhanVien.Text, fontNormal));
            pdfDoc.Add(new Paragraph("Khách hàng: " + cbKhachHang.Text, fontNormal));
            pdfDoc.Add(new Paragraph("Thanh toán: " + cbHTTT.Text, fontNormal));
            pdfDoc.Add(new Chunk("\n")); // Xuống dòng

            // 5. Tạo bảng danh sách sản phẩm (3 cột)
            PdfPTable table = new PdfPTable(3);
            table.WidthPercentage = 100;
            table.SetWidths(new float[] { 50f, 20f, 30f }); // Tỷ lệ độ rộng các cột

            // Header của bảng
            PdfPCell cell1 = new PdfPCell(new Phrase("TÊN SẢN PHẨM", fontBold)) { HorizontalAlignment = Element.ALIGN_CENTER, Padding = 5 };
            PdfPCell cell2 = new PdfPCell(new Phrase("SỐ LƯỢNG", fontBold)) { HorizontalAlignment = Element.ALIGN_CENTER, Padding = 5 };
            PdfPCell cell3 = new PdfPCell(new Phrase("THÀNH TIỀN", fontBold)) { HorizontalAlignment = Element.ALIGN_CENTER, Padding = 5 };
            table.AddCell(cell1);
            table.AddCell(cell2);
            table.AddCell(cell3);

            // Đổ dữ liệu từ DataGridView vào bảng PDF
            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                string tenSP = row.Cells["colTenSP"].Value?.ToString() ?? "";
                string sl = row.Cells["colSoLuong"].Value?.ToString() ?? "0";
                string tien = Convert.ToDecimal(row.Cells["colThanhTien"].Value ?? 0).ToString("N0") + " đ";

                table.AddCell(new PdfPCell(new Phrase(tenSP, fontNormal)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(sl, fontNormal)) { HorizontalAlignment = Element.ALIGN_CENTER, Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(tien, fontNormal)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 5 });
            }
            pdfDoc.Add(table);
            pdfDoc.Add(new Chunk("\n"));

            // 6. Phần tổng tiền bên dưới
            Paragraph pTongTienHang = new Paragraph("TỔNG TIỀN HÀNG:   " + tongTienHang.ToString("N0") + " đ", fontNormal);
            pTongTienHang.Alignment = Element.ALIGN_RIGHT;
            pdfDoc.Add(pTongTienHang);

            Paragraph pKM = new Paragraph("KHUYẾN MÃI:   " + cbKhuyenMai.Text, fontNormal);
            pKM.Alignment = Element.ALIGN_RIGHT;
            pdfDoc.Add(pKM);

            Paragraph pThanhTien = new Paragraph("CẦN THANH TOÁN:   " + thanhTien.ToString("N0") + " đ", fontBold);
            pThanhTien.Alignment = Element.ALIGN_RIGHT;
            pdfDoc.Add(pThanhTien);

            // Lời cảm ơn
            pdfDoc.Add(new Chunk("\n\n"));
            Paragraph thanks = new Paragraph("CẢM ƠN QUÝ KHÁCH VÀ HẸN GẶP LẠI!", fontBold);
            thanks.Alignment = Element.ALIGN_CENTER;
            pdfDoc.Add(thanks);

            // 7. Đóng file
            pdfDoc.Close();
        }
    }
}