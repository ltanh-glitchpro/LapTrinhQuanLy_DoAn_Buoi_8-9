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

namespace QLBanHang.Forms
{
    public partial class frmThemSanPham : UIForm
    {
        // kết nối đến database
        QLBHDbContext db = new QLBHDbContext();

        public frmThemSanPham()
        {
            InitializeComponent();
        }

        private void picHinhAnh_Click(object sender, EventArgs e)
        {
            // Tạo hộp thoại chọn file
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                // Chỉ lọc và hiển thị các đuôi file hình ảnh thông dụng
                ofd.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Chọn hình ảnh sản phẩm";

                // Nếu người dùng chọn ảnh và bấm OK
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // Gắn hình ảnh vừa chọn lên PictureBox
                    picHinhAnh.Image = Image.FromFile(ofd.FileName);
                }
            }
        }

        private void frmThemSanPham_Load(object sender, EventArgs e)
        {
            // 1. Đổ danh sách CHẤT LIỆU
            cboChatLieu.DataSource = db.ChatLieus.ToList();
            cboChatLieu.DisplayMember = "TenChatLieu";
            cboChatLieu.ValueMember = "MaChatLieu";
            cboChatLieu.SelectedIndex = -1; // Lệnh này giúp ComboBox trống trơn ban đầu để hiện Watermark

            // 2. Đổ gợi ý ĐƠN VỊ TÍNH (Lấy các đơn vị tính không trùng lặp từ CSDL)
            var lstDonViTinh = db.SanPhams
                                 .Where(sp => sp.DonViTinh != null)
                                 .Select(sp => sp.DonViTinh)
                                 .Distinct() // Lọc bỏ các giá trị trùng nhau
                                 .ToList();
            cboDonViTinh.DataSource = lstDonViTinh;
            cboDonViTinh.SelectedIndex = -1; // Hiện Watermark

            // 3. Đổ gợi ý GIÁ NHẬP (Lấy các giá nhập không trùng lặp)
            var lstGiaNhap = db.SanPhams
                               .Where(sp => sp.GiaNhap != null)
                               .Select(sp => sp.GiaNhap)
                               .Distinct()
                               .ToList();
            cboGiaNhap.DataSource = lstGiaNhap;
            cboGiaNhap.SelectedIndex = -1; // Hiện Watermark

            // 4. Đổ gợi ý GIÁ BÁN (Lấy các giá bán không trùng lặp)
            var lstGiaBan = db.SanPhams
                              .Where(sp => sp.GiaBan != null)
                              .Select(sp => sp.GiaBan)
                              .Distinct()
                              .ToList();
            cboGiaBan.DataSource = lstGiaBan;
            cboGiaBan.SelectedIndex = -1; // Hiện Watermark

        }
        // 3. HÀM HỖ TRỢ: Chuyển Hình ảnh thành mảng Byte[] để SQL Server hiểu được
        private byte[] ConvertImageToBytes(Image img)
        {
            if (img == null) return null;
            using (MemoryStream ms = new MemoryStream())
            {
                // Lưu ảnh vào luồng bộ nhớ dưới dạng PNG
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private void btnLuuSanPham_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra người dùng đã nhập tên chưa
                if (string.IsNullOrWhiteSpace(txtTenSP.Text))
                {
                    MessageBox.Show("Vui lòng nhập Tên sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenSP.Focus();
                    return;
                }

                // Tạo một đối tượng Sản Phẩm mới và nhét dữ liệu vào
                SanPham spMoi = new SanPham();
                spMoi.TenSanPham = txtTenSP.Text.Trim();
                spMoi.MaChatLieu = (int)cboChatLieu.SelectedValue;
                spMoi.DonViTinh = cboDonViTinh.Text.Trim();
                spMoi.DangKinhDoanh = chkDangKinhDoanh.Checked;

                // Ép kiểu các ô giá tiền và số lượng từ Chữ (Text) sang Số (int/decimal)
                // Nếu người dùng để trống thì mặc định là số 0
                spMoi.SoLuongTon = int.Parse(txtSoLuong.Text.Trim() == "" ? "0" : txtSoLuong.Text.Trim());
                spMoi.GiaNhap = decimal.Parse(cboGiaNhap.Text.Trim() == "" ? "0" : cboGiaNhap.Text.Trim());
                spMoi.GiaBan = decimal.Parse(cboGiaBan.Text.Trim() == "" ? "0" : cboGiaBan.Text.Trim());

                // Lấy ảnh đang hiển thị trên PictureBox chuyển thành mảng Byte[]
                spMoi.HinhAnh = ConvertImageToBytes(picHinhAnh.Image);

                // Gọi Entity Framework lưu xuống Database
                db.SanPhams.Add(spMoi);
                db.SaveChanges(); // Lệnh này tương đương INSERT INTO

                // Báo thành công và đóng form
                MessageBox.Show("Đã thêm sản phẩm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Các ô Số lượng, Giá nhập, Giá bán chỉ được phép nhập số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống khi lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void uiSymbolButtonThuNho_Click(object sender, EventArgs e)
        {
            // Thu nhỏ form về thanh Taskbar
            this.WindowState = FormWindowState.Minimized;
        }

        private void uiSymbolButtonThoat_Click(object sender, EventArgs e)
        {
            // Hoi người dùng có chắc muốn đóng form hay không
            var res = MessageBox.Show("Bạn có chắc muốn hủy thêm sản phẩm?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
