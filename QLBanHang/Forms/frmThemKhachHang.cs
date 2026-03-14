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
    public partial class frmThemKhachHang : UIForm
    {
        // 1. Khởi tạo kết nối DB
        QLBHDbContext db = new QLBHDbContext();

        // 2. Biến cờ: 0 = Thêm Mới, Lớn hơn 0 = Mã khách hàng cần Sửa
        private int _maKH = 0;

        // =========================================================
        // ĐÂY CHÍNH LÀ CHỖ SỬA LỖI: Thêm (int maKH = 0) vào hàm tạo
        // =========================================================
        public frmThemKhachHang(int maKH = 0)
        {
            InitializeComponent();
            _maKH = maKH; // Nhận mã KH từ UC_KhachHang truyền sang
        }

        private void frmThemKhachHang_Load(object sender, EventArgs e)
        {
            // NẾU LÀ CHẾ ĐỘ SỬA
            if (_maKH > 0)
            {
                lblTitle.Text = "CẬP NHẬT KHÁCH HÀNG";
                btnLuu.Text = "LƯU CẬP NHẬT";

                var kh = db.KhachHangs.Find(_maKH);
                if (kh != null)
                {
                    txtMaKH.Text = kh.MaKhachHang.ToString();
                    txtHoTen.Text = kh.HoTen;
                    txtDienThoai.Text = kh.DienThoai;

                    // Nếu bạn có làm ô Địa chỉ thì gán vào, không thì xóa dòng này
                    if (txtDiaChi != null) txtDiaChi.Text = kh.DiaChi;

                    txtDiemTichLuy.Text = kh.DiemTichLuy?.ToString() ?? "0";
                    txtDiemTichLuy.Enabled = true; // Cho phép admin sửa điểm nếu cần
                }
            }
            // NẾU LÀ CHẾ ĐỘ THÊM MỚI
            else
            {
                lblTitle.Text = "THÊM KHÁCH HÀNG MỚI";
                btnLuu.Text = "THÊM KHÁCH HÀNG";
                txtMaKH.Text = "";
                txtDiemTichLuy.Text = "0"; // Khách mới mặc định điểm = 0
                txtDiemTichLuy.Enabled = false; // Khóa lại, không cho gõ điểm khống
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra không được để trống Tên và SĐT
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên khách hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtDienThoai.Text))
            {
                MessageBox.Show("Vui lòng nhập Số điện thoại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDienThoai.Focus();
                return;
            }

            try
            {
                KhachHang kh;
                if (_maKH == 0) // THÊM
                {
                    kh = new KhachHang();
                    db.KhachHangs.Add(kh);
                }
                else // SỬA
                {
                    kh = db.KhachHangs.Find(_maKH);
                }

                // 2. Gán dữ liệu từ giao diện xuống CSDL
                kh.HoTen = txtHoTen.Text.Trim();
                kh.DienThoai = txtDienThoai.Text.Trim();

                // Nếu form có ô nhập địa chỉ
                if (txtDiaChi != null) kh.DiaChi = txtDiaChi.Text.Trim();

                kh.DiemTichLuy = int.TryParse(txtDiemTichLuy.Text, out int diem) ? diem : 0;

                db.SaveChanges(); // Lưu vào SQL Server

                MessageBox.Show(_maKH == 0 ? "Thêm khách hàng thành công!" : "Cập nhật thành công!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 3. Truyền cờ OK ra ngoài UC_KhachHang để nó tự động F5 lại lưới
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void uiSymbolButtonThoat_Click(object sender, EventArgs e)
        {
            // Đóng form
            this.Close();
        }

        private void uiSymbolButtonThuNho_Click(object sender, EventArgs e)
        {
            // Thu nhỏ form
            this.WindowState = FormWindowState.Minimized;
        }
    }
}
