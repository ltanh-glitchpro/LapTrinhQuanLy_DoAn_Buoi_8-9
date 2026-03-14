using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sunny.UI;
using QLBanHang.Data;
using System.IO;

namespace QLBanHang.Forms
{
    public partial class frmThemSanPham : UIForm
    {
        // Khởi tạo kết nối đến database
        QLBHDbContext db = new QLBHDbContext();

        // 1. Biến cờ: Xác định chế độ Thêm/Sửa và chế độ Chỉ Xem
        private int _maSP = 0;
        private bool _isViewOnly = false;

        public frmThemSanPham(int maSP = 0, bool isViewOnly = false)
        {
            InitializeComponent();
            _maSP = maSP;
            _isViewOnly = isViewOnly;
        }

        private void frmThemSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                // =========================================================================
                // BƯỚC 1: LẤY TOÀN BỘ DỮ LIỆU TỪ DATABASE TRƯỚC (QUAN TRỌNG ĐỂ FIX LỖI)
                // =========================================================================
                var lstChatLieu = db.ChatLieus.ToList();

                var lstDonViTinh = db.SanPhams
                                     .Where(sp => sp.DonViTinh != null)
                                     .Select(sp => sp.DonViTinh)
                                     .Distinct() // Lọc bỏ các giá trị trùng nhau
                                     .ToList();

                // =========================================================================
                // BƯỚC 2: GÁN VÀO GIAO DIỆN COMBOBOX (Gán sau khi đã truy vấn DB xong)
                // =========================================================================
                cboChatLieu.DataSource = lstChatLieu;
                cboChatLieu.DisplayMember = "TenChatLieu";
                cboChatLieu.ValueMember = "MaChatLieu";
                cboChatLieu.SelectedIndex = -1; // Trống trơn ban đầu để hiện Watermark

                cboDonViTinh.DataSource = lstDonViTinh;
                cboDonViTinh.SelectedIndex = -1;

                // =========================================================================
                // BƯỚC 3: XỬ LÝ CHẾ ĐỘ SỬA / XEM CHI TIẾT
                // =========================================================================
                if (_maSP > 0)
                {
                    var spEdit = db.SanPhams.Find(_maSP);
                    if (spEdit != null)
                    {
                        // Đổ dữ liệu từ Database lên giao diện
                        txtMaSP.Text = spEdit.MaSanPham.ToString();
                        txtTenSP.Text = spEdit.TenSanPham;
                        cboChatLieu.SelectedValue = spEdit.MaChatLieu;
                        cboDonViTinh.Text = spEdit.DonViTinh;
                        txtSoLuong.Text = spEdit.SoLuongTon.ToString();
                        txtGiaNhap.Text = spEdit.GiaNhap?.ToString("0");
                        txtGiaBan.Text = spEdit.GiaBan?.ToString("0");
                        chkDangKinhDoanh.Checked = spEdit.DangKinhDoanh ?? true;

                        if (txtMoTa != null) txtMoTa.Text = spEdit.MoTa;

                        // Hiển thị lại Hình ảnh nếu có
                        if (spEdit.HinhAnh != null && spEdit.HinhAnh.Length > 0)
                        {
                            using (var ms = new System.IO.MemoryStream(spEdit.HinhAnh))
                            {
                                picHinhAnh.Image = Image.FromStream(ms);
                            }
                        }

                        // KIỂM TRA CHẾ ĐỘ "CHỈ XEM CHI TIẾT" HAY LÀ "CẬP NHẬT"
                        if (_isViewOnly)
                        {
                            lblSanPham.Text = "CHI TIẾT SẢN PHẨM";
                            btnLuuSanPham.Visible = false; // Giấu nút Lưu
                            btnXoaSanPham.Visible = false; // Giấu nút Xóa

                            // Khóa (ReadOnly / Disable) toàn bộ các ô nhập liệu
                            txtTenSP.ReadOnly = true;
                            txtSoLuong.ReadOnly = true;
                            txtGiaNhap.ReadOnly = true;
                            txtGiaBan.ReadOnly = true;
                            cboChatLieu.Enabled = false;
                            cboDonViTinh.Enabled = false;
                            chkDangKinhDoanh.Enabled = false;
                            if (txtMoTa != null) txtMoTa.ReadOnly = true;

                            // Khóa luôn nút bấm chọn ảnh
                            picHinhAnh.Cursor = Cursors.Default;
                        }
                        else
                        {
                            // CHẾ ĐỘ SỬA SẢN PHẨM BÌNH THƯỜNG
                            lblSanPham.Text = "CẬP NHẬT SẢN PHẨM";
                            btnLuuSanPham.Text = "LƯU CẬP NHẬT";
                            btnXoaSanPham.Visible = true; // Hiện nút Xóa
                        }
                    }
                }
                // =========================================================================
                // BƯỚC 4: XỬ LÝ CHẾ ĐỘ THÊM MỚI
                // =========================================================================
                else
                {
                    lblSanPham.Text = "SẢN PHẨM MỚI";
                    btnLuuSanPham.Text = "THÊM SẢN PHẨM";
                    btnXoaSanPham.Visible = false; // Ẩn nút Xóa

                    // Dời nút Thêm ra giữa khi nút Xóa bị giấu đi cho đẹp
                    btnLuuSanPham.Location = new Point(524, 530);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải form: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void picHinhAnh_Click(object sender, EventArgs e)
        {
            if (_isViewOnly) return;

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Chọn hình ảnh sản phẩm";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picHinhAnh.Image = Image.FromFile(ofd.FileName);
                }
            }
        }

        private byte[] ConvertImageToBytes(Image img)
        {
            if (img == null) return null;
            using (MemoryStream ms = new MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private void btnLuuSanPham_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTenSP.Text))
                {
                    MessageBox.Show("Vui lòng nhập Tên sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenSP.Focus();
                    return;
                }

                SanPham sp;
                if (_maSP == 0)
                {
                    sp = new SanPham(); // Thêm mới tạo object rỗng
                }
                else
                {
                    sp = db.SanPhams.Find(_maSP); // Cập nhật thì lôi object cũ ra sửa
                }

                sp.TenSanPham = txtTenSP.Text.Trim();
                if (txtMoTa != null) sp.MoTa = txtMoTa.Text.Trim();

                if (cboChatLieu.SelectedValue != null)
                    sp.MaChatLieu = Convert.ToInt32(cboChatLieu.SelectedValue);

                sp.DonViTinh = cboDonViTinh.Text.Trim();
                sp.DangKinhDoanh = chkDangKinhDoanh.Checked;
                sp.SoLuongTon = int.Parse(txtSoLuong.Text.Trim() == "" ? "0" : txtSoLuong.Text.Trim());
                sp.GiaNhap = decimal.Parse(txtGiaNhap.Text.Trim() == "" ? "0" : txtGiaNhap.Text.Trim());
                sp.GiaBan = decimal.Parse(txtGiaBan.Text.Trim() == "" ? "0" : txtGiaBan.Text.Trim());

                if (picHinhAnh.Image != null && picHinhAnh.Image != Properties.Resources.ThemSanPham)
                {
                    sp.HinhAnh = ConvertImageToBytes(picHinhAnh.Image);
                }

                if (_maSP == 0)
                    db.SanPhams.Add(sp);
                else
                    db.SanPhams.Update(sp);

                db.SaveChanges();

                MessageBox.Show(_maSP == 0 ? "Thêm mới thành công!" : "Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Các ô Số lượng, Giá nhập, Giá bán chỉ được phép nhập số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống khi lưu: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void uiSymbolButtonThuNho_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void uiSymbolButtonThoat_Click(object sender, EventArgs e)
        {
            // Khi nhấn nút thoát, chỉ gọi Close() — quyết định hỏi xác nhận được xử lý
            // trong OnFormClosing tùy vào chế độ _isViewOnly
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
        }

        private void btnXoaSanPham_Click(object sender, EventArgs e)
        {
            if (_maSP == 0)
            {
                MessageBox.Show("Sản phẩm chưa được lưu, không thể xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = MessageBox.Show("Bạn có chắc chắn muốn XÓA sản phẩm này không?\n(Sản phẩm sẽ được ẩn đi và chuyển sang trạng thái Ngừng kinh doanh để bảo toàn lịch sử hóa đơn)",
                                      "Xác nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (res == DialogResult.Yes)
            {
                try
                {
                    var spXoa = db.SanPhams.Find(_maSP);
                    if (spXoa != null)
                    {
                        spXoa.DangKinhDoanh = false;
                        db.SanPhams.Update(spXoa);
                        db.SaveChanges();

                        MessageBox.Show("Đã xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}