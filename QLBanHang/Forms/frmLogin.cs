using QLBanHang.Data;
using Sunny.UI;
using System;
using System.Drawing;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore; // [ĐÃ THÊM] Bắt buộc phải có để dùng .Include()
using System.Linq;

namespace QLBanHang.Forms
{
    public partial class frmLogin : UIForm
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void uibtnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = uitxtDangNhap.Text.Trim();
            string matKhau = uitxtPass.Text.Trim();

            // 1. HIỆU ỨNG CẢNH BÁO: Kiểm tra dữ liệu rỗng
            if (string.IsNullOrEmpty(tenDangNhap))
            {
                this.ShowWarningTip("Bạn quên nhập Tên đăng nhập rồi!");
                _ = ShakeControl(uitxtDangNhap); // shake username textbox
                uitxtDangNhap.Focus(); // Đưa chuột về ô này
                return;
            }

            if (string.IsNullOrEmpty(matKhau))
            {
                this.ShowWarningTip("Mật khẩu không được để trống!");
                _ = ShakeControl(uitxtPass); // shake password textbox
                uitxtPass.Focus();
                return;
            }

            // 2. HIỆU ỨNG XỬ LÝ: Biến con chuột thành vòng tròn xoay xoay
            this.Cursor = Cursors.WaitCursor;

            try
            {
                using (var db = new QLBHDbContext())
                {
                    // [ĐÃ SỬA] Bỏ đoạn check (int) đi vì giờ ta dùng chữ 'admin', 'nhanvien'

                    // [ĐÃ SỬA] Tìm tài khoản theo TenDangNhap và nối bảng để lấy Tên thật + Chức vụ
                    var taiKhoan = db.TaiKhoans
                                     .Include(tk => tk.MaNhanVienNavigation)
                                     .ThenInclude(nv => nv.MaChucVuNavigation)
                                     .FirstOrDefault(tk => tk.TenDangNhap == tenDangNhap && tk.MatKhau == matKhau);

                    // Trả con chuột về bình thường sau khi tìm xong
                    this.Cursor = Cursors.Default;

                    // 3. XỬ LÝ KẾT QUẢ
                    if (taiKhoan == null)
                    {
                        // Hiệu ứng Rung textbox và báo lỗi đẹp
                        this.ShowErrorTip("Sai Tên đăng nhập hoặc Mật khẩu!");
                        uitxtPass.Clear(); // Xóa mật khẩu sai đi
                        uitxtPass.Focus();

                        // Shake username + password so user sees feedback
                        _ = ShakeControl(uitxtDangNhap);
                        _ = ShakeControl(uitxtPass);

                        return;
                    }

                    // Kiểm tra bị khóa (Nếu cột TrangThai = false là khóa)
                    if (taiKhoan.TrangThai == false)
                    {
                        this.ShowErrorTip("Tài khoản này đang bị KHÓA!\nVui lòng liên hệ Admin.");
                        return;
                    }

                    // =========================================================
                    // 4. NẠP DỮ LIỆU VÀO FRMMAIN & HIỂN THỊ LỜI CHÀO
                    // =========================================================
                    string tenThat = taiKhoan.MaNhanVienNavigation?.HoTen ?? "Unknown";
                    string chucVu = taiKhoan.MaNhanVienNavigation?.MaChucVuNavigation?.TenChucVu ?? "Nhân viên";

                    // TÁCH RIÊNG 2 BIẾN TRUYỀN VÀO FRMMAIN
                    Forms.frmMain.MaNhanVienDangNhap = taiKhoan.MaNhanVien;
                    Forms.frmMain.TenNhanVienDangNhap = tenThat;    // Chỉ truyền Tên
                    Forms.frmMain.QuyenHanDangNhap = chucVu;        // Chỉ truyền Quyền/Chức vụ

                    // Hiện thông báo trượt màu xanh
                    this.ShowSuccessTip($"Chào mừng {tenThat} quay trở lại!");

                    // Đợi 0.5 giây cho người dùng đọc thông báo rồi mới chuyển trang
                    System.Threading.Thread.Sleep(500);

                    // --- MỞ FORM CHÍNH (DASHBOARD) ---
                    frmMain f = new frmMain();
                    this.Hide(); // Ẩn form đăng nhập
                    f.ShowDialog(); // Hiện form chính

                    // Khi tắt form chính thì hiện lại form đăng nhập
                    this.Show();
                }
            }
            catch (Exception ex)
            {
                this.Cursor = Cursors.Default;
                // Báo lỗi hệ thống (ví dụ mất mạng, sai chuỗi kết nối SQL)
                this.ShowErrorTip("Lỗi kết nối cơ sở dữ liệu!\n" + ex.Message);
            }
        }

        private void uiSymbolButtonThoat_Click(object sender, EventArgs e)
        {
            // Thoát ứng dụng
            Application.Exit();
        }

        private void uiSymbolButtonThuNho_Click(object sender, EventArgs e)
        {
            // Thu nhỏ cửa sổ
            this.WindowState = FormWindowState.Minimized;
        }

        private void uitxtPass_ButtonClick(object sender, EventArgs e)
        {
            if (uitxtPass.PasswordChar == '●')
            {
                // Nếu đang ẩn (*) -> Hiện mật khẩu lên
                uitxtPass.PasswordChar = '\0'; // '\0' nghĩa là không dùng ký tự che
                uitxtPass.ButtonSymbol = 61552; // Đổi icon thành "Mắt gạch chéo" (Eye Slash)
            }
            else
            {
                // Nếu đang hiện -> Ẩn mật khẩu đi
                uitxtPass.PasswordChar = '●';
                uitxtPass.ButtonSymbol = 61550; // Đổi lại icon "Con mắt" (Eye)
            }
        }

        private async Task ShakeControl(Control obj)
        {
            if (obj == null) return;
            if (obj.IsDisposed || obj.Disposing) return;

            // Determine if control exposes a RectColor property (Sunny.UI controls do)
            PropertyInfo rectProp = obj.GetType().GetProperty("RectColor", BindingFlags.Public | BindingFlags.Instance);
            bool hasRect = rectProp != null && rectProp.PropertyType == typeof(Color);

            // Initialize defaults to avoid "use of unassigned local variable"
            Color originalColor = obj.BackColor;
            Point originalLocation = obj.Location;

            // Capture original state on UI thread (override defaults if necessary)
            if (obj.InvokeRequired)
            {
                obj.Invoke(new Action(() =>
                {
                    originalLocation = obj.Location;
                    originalColor = hasRect ? (Color)rectProp.GetValue(obj) : obj.BackColor;
                }));
            }
            else
            {
                originalLocation = obj.Location;
                originalColor = hasRect ? (Color)rectProp.GetValue(obj) : obj.BackColor;
            }

            var rnd = new Random();

            try
            {
                // Set red border or red background
                if (obj.InvokeRequired)
                {
                    obj.Invoke(new Action(() =>
                    {
                        if (hasRect) rectProp.SetValue(obj, Color.Red);
                        else obj.BackColor = Color.LightCoral;
                        obj.Refresh();
                    }));
                }
                else
                {
                    if (hasRect) rectProp.SetValue(obj, Color.Red);
                    else obj.BackColor = Color.LightCoral;
                    obj.Refresh();
                }

                // Shake animation
                for (int i = 0; i < 10; i++)
                {
                    if (obj.IsDisposed || obj.Disposing) break;

                    int offset = rnd.Next(-8, 9);

                    if (obj.InvokeRequired)
                    {
                        obj.Invoke(new Action(() =>
                        {
                            obj.Location = new Point(originalLocation.X + offset, originalLocation.Y);
                        }));
                    }
                    else
                    {
                        obj.Location = new Point(originalLocation.X + offset, originalLocation.Y);
                    }

                    await Task.Delay(20).ConfigureAwait(true);

                    if (obj.InvokeRequired)
                    {
                        obj.Invoke(new Action(() =>
                        {
                            obj.Location = originalLocation;
                        }));
                    }
                    else
                    {
                        obj.Location = originalLocation;
                    }

                    await Task.Delay(20).ConfigureAwait(true);
                }
            }
            finally
            {
                if (!obj.IsDisposed && !obj.Disposing)
                {
                    if (obj.InvokeRequired)
                    {
                        obj.Invoke(new Action(() =>
                        {
                            obj.Location = originalLocation;
                            if (hasRect) rectProp.SetValue(obj, originalColor);
                            else obj.BackColor = originalColor;
                            obj.Refresh();
                        }));
                    }
                    else
                    {
                        obj.Location = originalLocation;
                        if (hasRect) rectProp.SetValue(obj, originalColor);
                        else obj.BackColor = originalColor;
                        obj.Refresh();
                    }
                }
            }
        }

        private void uitxtDangNhap_TextChanged(object sender, EventArgs e)
        {
            // Nếu phát hiện có ký tự lạ (do Paste hoặc bộ gõ tiếng Việt)
            if (System.Text.RegularExpressions.Regex.IsMatch(uitxtDangNhap.Text, @"[^a-zA-Z0-9]"))
            {
                _ = ShakeControl(uitxtDangNhap);
                // Xóa bỏ các ký tự không hợp lệ
                uitxtDangNhap.Text = System.Text.RegularExpressions.Regex.Replace(uitxtDangNhap.Text, @"[^a-zA-Z0-9]", "");
                uitxtDangNhap.SelectionStart = uitxtDangNhap.Text.Length;
            }
        }

        private void uitxtDangNhap_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chặn dấu cách và ký tự đặc biệt
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Ngăn không cho ký tự xuất hiện
                _ = ShakeControl(uitxtDangNhap); // Truyền chính xác tên control vào đây
                this.ShowWarningTip("Tên đăng nhập: Chỉ dùng chữ cái và số!");
            }
        }

        private void uitxtDangNhap_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Nhấn Enter ở ô tài khoản thì nhảy xuống ô mật khẩu cho tiện
                uitxtPass.Focus();
            }
        }

        private void uitxtPass_KeyUp(object sender, KeyEventArgs e)
        {
            // Kiểm tra nếu phím vừa nhấn là Enter
            if (e.KeyCode == Keys.Enter)
            {
                // Kích hoạt sự kiện Click của nút Đăng nhập
                uibtnDangNhap_Click(sender, e);
            }
        }

        private void uiLinklblDangKy_Click(object sender, EventArgs e)
        {
            //frmDangKy f = new frmDangKy();
            // f.ShowDialog();
        }
    }
}