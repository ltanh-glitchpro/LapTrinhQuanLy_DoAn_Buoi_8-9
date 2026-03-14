using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace QLBanHang.UserControls
{
    public partial class UC_ProductCard : UserControl
    {
        public int MaSP { get; set; }

        // 1. Giữ lại hàm tạo mặc định cho WinForms Designer
        public UC_ProductCard()
        {
            InitializeComponent();
        }

        // 2. Hàm tạo có tham số của bạn (thêm : this() ở cuối)
        public UC_ProductCard(int maSP, string tenSP, decimal giaBan, byte[] hinhAnhData) : this()
        {
            MaSP = maSP;
            lblTenSP.Text = tenSP;
            lblGiaBan.Text = string.Format("{0:N0} VNĐ", giaBan);

            // [Rất quan trọng] Lưu ngầm Mã SP vào thuộc tính Tag của chính cái Card này
            this.Tag = maSP;

            try
            {
                if (hinhAnhData != null && hinhAnhData.Length > 0)
                {
                    using (MemoryStream ms = new MemoryStream(hinhAnhData))
                    {
                        // Nếu data trong DB không phải là hình thật, dòng này sẽ quăng lỗi
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    pictureBox1.BackColor = Color.LightGray; // Không có ảnh thì tô màu xám
                }
            }
            catch (Exception)
            {
                // Nếu load ảnh lỗi (do data rác), bỏ qua và tô màu đỏ để nhận diện
                pictureBox1.BackColor = Color.LightCoral;
            }
        }
        // =========================================================
        // HÀM ĐỔI MÀU THẺ CARD KHI ĐƯỢC CLICK CHUỘT (SELECTION)
        // =========================================================
        public void SetSelection(bool isSelected)
        {
            if (isSelected)
            {
                // Màu hồng nhạt (Giống màu nút Thêm và tông màu của đồ án)
                uiPanel1.BackColor = Color.FromArgb(255, 170, 190);
                uiPanel1.RectColor = Color.Red; // Đổi màu viền
            }
            else
            {
                // Trả về màu nền đen xám gốc
                uiPanel1.BackColor = Color.FromArgb(45, 45, 60);
                uiPanel1.RectColor = Color.White;
            }
        }
    }
}