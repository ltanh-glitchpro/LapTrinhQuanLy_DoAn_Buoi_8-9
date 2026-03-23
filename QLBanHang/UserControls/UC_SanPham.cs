using QLBanHang.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace QLBanHang.UserControls
{
    public partial class UC_SanPham : UserControl
    {
        private bool isSearching = false;
        private UC_ProductCard selectedCard = null; // Biến nhớ thẻ Card đang được bôi màu
                                                    // Thay vì nhớ 1 thẻ, giờ chúng ta nhớ 1 danh sách các thẻ đang được chọn
        private List<UC_ProductCard> selectedCards = new List<UC_ProductCard>();

        // KHAI BÁO TIMER ĐỂ CHỐNG GIẬT KHI GÕ TÌM KIẾM (DEBOUNCE)
        private System.Windows.Forms.Timer searchTimer = new System.Windows.Forms.Timer();

        public UC_SanPham()
        {
            InitializeComponent();
            cboSapXep.SelectedIndexChanged += TựĐộngTìmKiếm_Trigger;

            // Giảm giật lag khi cuộn màn hình nhiều thẻ
            this.DoubleBuffered = true;
            typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                           .SetValue(flpDanhSachSP, true, null);
        }

        private async void UC_SanPham_Load(object sender, EventArgs e)
        {
            if (!this.DesignMode)
            {
                ApplyRoundedCorners(); // Bo góc giao diện

                // 1. SETUP COMBOBOX TÌM KIẾM
                cboTimKiemTheo.Items.Clear();
                cboTimKiemTheo.Items.Add("Tất cả");
                cboTimKiemTheo.Items.Add("Tên sản phẩm");
                cboTimKiemTheo.Items.Add("Mã sản phẩm");
                cboTimKiemTheo.Items.Add("Chất liệu");
                cboTimKiemTheo.Items.Add("Giá bán");
                cboTimKiemTheo.SelectedIndex = 0;

                // 2. SETUP COMBOBOX BỘ LỌC TỒN KHO
                cboBoLoc.Items.Clear();
                cboBoLoc.Items.Add("Tất cả trạng thái");
                cboBoLoc.Items.Add("Còn hàng (Tồn > 0)");
                cboBoLoc.Items.Add("Sắp hết (Tồn < 10)");
                cboBoLoc.Items.Add("Hết hàng (Tồn = 0)");
                cboBoLoc.SelectedIndex = 0;

                // 3. CẤU HÌNH TIMER TÌM KIẾM
                searchTimer.Interval = 400; // Chờ 0.4s sau khi ngừng gõ mới tìm
                searchTimer.Tick += SearchTimer_Tick;

                // 4. GẮN SỰ KIỆN TỰ ĐỘNG TÌM/LỌC 
                txtTimKiem.TextChanged += TựĐộngTìmKiếm_Trigger;
                cboTimKiemTheo.SelectedIndexChanged += TựĐộngTìmKiếm_Trigger;
                cboBoLoc.SelectedIndexChanged += TựĐộngTìmKiếm_Trigger;

                // Load dữ liệu lần đầu
                await LoadDanhSachSanPhamAsync();
                flpDanhSachSP.MouseWheel += (s, e) =>
                {
                    // Nhân tốc độ cuộn lên 3 lần
                    int scrollMultiplier = 3;
                    flpDanhSachSP.VerticalScroll.Value = Math.Max(0, Math.Min(flpDanhSachSP.VerticalScroll.Maximum, flpDanhSachSP.VerticalScroll.Value - (e.Delta * scrollMultiplier / 120) * flpDanhSachSP.VerticalScroll.SmallChange));
                };
            }
        }

        // ========================================================
        // SỰ KIỆN TRIGGER KHI GÕ HOẶC ĐỔI COMBOBOX
        // ========================================================
        private void TựĐộngTìmKiếm_Trigger(object sender, EventArgs e)
        {
            searchTimer.Stop();
            searchTimer.Start();
        }

        private async void SearchTimer_Tick(object sender, EventArgs e)
        {
            searchTimer.Stop();
            await LoadDanhSachSanPhamAsync();
        }

        // ========================================================
        // HÀM TẢI DANH SÁCH SẢN PHẨM TỪ DATABASE VÀ TẠO CARD
        // ========================================================
        private async Task LoadDanhSachSanPhamAsync()
        {
            if (isSearching) return;
            isSearching = true;

            try
            {
                // Tạm dừng vẽ giao diện để chống giật
                flpDanhSachSP.SuspendLayout();
                flpDanhSachSP.Controls.Clear();

                using (var db = new QLBHDbContext())
                {
                    string keyword = txtTimKiem.Text.Trim().ToLower();
                    string tieuChiTimKiem = cboTimKiemTheo.SelectedItem?.ToString() ?? "Tất cả";
                    string boLocTonKho = cboBoLoc.SelectedItem?.ToString() ?? "Tất cả trạng thái";

                    // 1. LẤY DỮ LIỆU TỪ SQL LÊN RAM TRƯỚC (Dùng ToListAsync)
                    // (Điều này giúp C# tự do thiên biến vạn hóa, ép kiểu chuỗi mà không bị SQL báo lỗi)
                    var rawData = await db.SanPhams
                                          .Include(sp => sp.MaChatLieuNavigation)
                                          .Where(sp => sp.DangKinhDoanh == true)
                                          .ToListAsync();

                    // 2. THỰC HIỆN LỌC DỮ LIỆU
                    var danhSachSP = rawData.Where(sp =>
                    {
                        // --- A. LỌC THEO TỒN KHO ---
                        bool matchTonKho = true;
                        if (boLocTonKho == "Còn hàng (Tồn > 0)") matchTonKho = sp.SoLuongTon > 0;
                        else if (boLocTonKho == "Sắp hết (Tồn < 10)") matchTonKho = sp.SoLuongTon > 0 && sp.SoLuongTon < 10;
                        else if (boLocTonKho == "Hết hàng (Tồn = 0)") matchTonKho = sp.SoLuongTon <= 0;

                        if (!matchTonKho) return false; // Không thỏa mãn tồn kho thì loại luôn

                        // --- B. LỌC THEO TỪ KHÓA ---
                        if (string.IsNullOrEmpty(keyword)) return true; // Không gõ gì thì lấy hết

                        // "Trang điểm" lại mã sản phẩm có thêm chữ "sp" và 5 số không (VD: sp00001)
                        // Khắc phục triệt để lỗi tìm mã không ra!
                        string maSP = "sp" + sp.MaSanPham.ToString("D5");
                        string tenSP = sp.TenSanPham?.ToLower() ?? "";
                        string chatLieu = sp.MaChatLieuNavigation?.TenChatLieu?.ToLower() ?? "";
                        string giaBanFormat = sp.GiaBan?.ToString("N0") ?? ""; // Dùng để tìm khi khách gõ có phẩy "150,000"
                        string giaBanRaw = sp.GiaBan?.ToString("0") ?? "";     // Dùng để tìm khi khách gõ liền "150000"

                        switch (tieuChiTimKiem)
                        {
                            case "Tên sản phẩm": return tenSP.Contains(keyword);
                            case "Mã sản phẩm": return maSP.Contains(keyword);
                            case "Chất liệu": return chatLieu.Contains(keyword);

                            // SỬA DÒNG NÀY: Tìm trên cả 2 biến
                            case "Giá bán": return giaBanRaw.Contains(keyword) || giaBanFormat.Contains(keyword);

                            case "Tất cả":
                            default:
                                // SỬA DÒNG NÀY: Bổ sung giaBanRaw và giaBanFormat
                                return maSP.Contains(keyword) ||
                                       tenSP.Contains(keyword) ||
                                       chatLieu.Contains(keyword) ||
                                       giaBanRaw.Contains(keyword) ||
                                       giaBanFormat.Contains(keyword);
                        }
                    }).ToList();
                    // ================= SẮP XẾP =================
                    string tieuChiSapXep = cboSapXep.SelectedItem?.ToString() ?? "Mới nhất";

                    if (tieuChiSapXep == "Giá tăng dần")
                        danhSachSP = danhSachSP.OrderBy(sp => sp.GiaBan ?? 0).ToList();
                    else if (tieuChiSapXep == "Giá giảm dần")
                        danhSachSP = danhSachSP.OrderByDescending(sp => sp.GiaBan ?? 0).ToList();
                    else if (tieuChiSapXep == "Tên A-Z")
                        danhSachSP = danhSachSP.OrderBy(sp => sp.TenSanPham).ToList();
                    else if (tieuChiSapXep == "Cũ nhất")
                        danhSachSP = danhSachSP.OrderBy(sp => sp.MaSanPham).ToList();
                    else // "Mới nhất" (Mặc định)
                        danhSachSP = danhSachSP.OrderByDescending(sp => sp.MaSanPham).ToList();

                    // 3. HIỂN THỊ KẾT QUẢ
                    if (danhSachSP.Count == 0)
                    {
                        // Nếu không tìm thấy, hiện dòng thông báo thân thiện
                        Sunny.UI.UILabel lblEmpty = new Sunny.UI.UILabel()
                        {
                            Text = "Không tìm thấy sản phẩm nào phù hợp!",
                            Font = new Font("Segoe UI", 16, FontStyle.Italic),
                            ForeColor = Color.Gray,
                            AutoSize = true,
                            Margin = new Padding(50, 50, 0, 0)
                        };
                        flpDanhSachSP.Controls.Add(lblEmpty);
                    }
                    else
                    {
                        // Đổ dữ liệu ra Card
                        foreach (var sp in danhSachSP)
                        {
                            UC_ProductCard card = new UC_ProductCard(
                                sp.MaSanPham,
                                sp.TenSanPham,
                                sp.GiaBan ?? 0,
                                sp.HinhAnh
                            );
                            card.Margin = new Padding(15, 15, 15, 15);

                            // Gắn sự kiện chuột
                            AttachMouseEventToCard(card, Card_MouseClick);

                            // CHÈN THÊM DÒNG NÀY ĐỂ BẬT TÍNH NĂNG DOUBLE CLICK:
                            AttachDoubleClickEventToCard(card, Card_MouseDoubleClick);

                            flpDanhSachSP.Controls.Add(card);
                        }
                    }
                }
                // Xóa danh sách đã chọn mỗi khi load lại dữ liệu để tránh lỗi bộ nhớ
                selectedCards.Clear();
            }
            
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sản phẩm: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Luôn nhớ mở lại việc vẽ giao diện dù code chạy lỗi hay thành công
                flpDanhSachSP.ResumeLayout();
                isSearching = false;
            }
        }

        // =========================================================================
        // HÀM GẮN SỰ KIỆN CHUỘT (QUÉT SÂU VÀO TỪNG THÀNH PHẦN TRONG CARD)
        // =========================================================================
        private void AttachMouseEventToCard(Control ctrl, MouseEventHandler ev)
        {
            ctrl.MouseClick += ev;
            ctrl.Cursor = Cursors.Hand; // Đổi con trỏ chuột thành bàn tay cho đẹp
            foreach (Control child in ctrl.Controls)
            {
                AttachMouseEventToCard(child, ev);
            }
        }

        // =========================================================================
        // XỬ LÝ LOGIC KHI NGƯỜI DÙNG CLICK VÀO CARD (TRÁI/PHẢI)
        // =========================================================================
        private async void Card_MouseClick(object sender, MouseEventArgs e)
        {
            Control clickedCtrl = sender as Control;
            UC_ProductCard card = null;

            // Truy ngược lên để tìm thẻ Card gốc
            Control tempCtrl = clickedCtrl;
            while (tempCtrl != null)
            {
                if (tempCtrl is UC_ProductCard) { card = (UC_ProductCard)tempCtrl; break; }
                tempCtrl = tempCtrl.Parent;
            }

            if (card != null && card.Tag != null)
            {
                int maSPClick = (int)card.Tag;
                bool isCtrlPressed = ModifierKeys.HasFlag(Keys.Control); // Bắt sự kiện giữ phím Ctrl

                // --- TÍNH NĂNG 1: LOGIC CHỌN NHIỀU (MULTI-SELECT) ---
                if (isCtrlPressed)
                {
                    // Giữ Ctrl: Nếu đã chọn rồi thì bỏ chọn, nếu chưa chọn thì thêm vào
                    if (selectedCards.Contains(card))
                    {
                        card.SetSelection(false);
                        selectedCards.Remove(card);
                    }
                    else
                    {
                        card.SetSelection(true);
                        selectedCards.Add(card);
                    }
                }
                else
                {
                    // Không giữ Ctrl: 
                    // - Nếu bấm chuột trái -> Xóa hết các lựa chọn cũ, chỉ chọn cái hiện tại
                    // - Nếu bấm chuột phải -> Nếu cái hiện tại chưa được chọn thì mới xóa chọn lại, còn chọn rồi thì giữ nguyên nhóm
                    if (e.Button == MouseButtons.Left || !selectedCards.Contains(card))
                    {
                        foreach (var c in selectedCards) c.SetSelection(false);
                        selectedCards.Clear();
                        card.SetSelection(true);
                        selectedCards.Add(card);
                    }
                }

                // --- TÍNH NĂNG 2: XỬ LÝ CHUỘT PHẢI (CONTEXT MENU) ---
                if (e.Button == MouseButtons.Right)
                {
                    // Hiện menu, và menu sẽ tự lấy danh sách selectedCards để xử lý
                    Sunny.UI.UIContextMenuStrip menu = taoMenuChuotPhai();
                    menu.Show(Cursor.Position);
                }
                // --- TÍNH NĂNG 3: XỬ LÝ CHUỘT TRÁI VÀO NÚT "XEM CHI TIẾT" ---
                else if (e.Button == MouseButtons.Left && clickedCtrl.Name == "uiLinklblXemchitiet")
                {
                    Forms.frmThemSanPham frm = new Forms.frmThemSanPham(maSPClick, true);
                    if (frm.ShowDialog() == DialogResult.OK) await LoadDanhSachSanPhamAsync();
                }
            }
        }
        // =========================================================================
        // HÀM GẮN SỰ KIỆN DOUBLE CLICK (QUÉT SÂU VÀO TỪNG THÀNH PHẦN TRONG CARD)
        // =========================================================================
        private void AttachDoubleClickEventToCard(Control ctrl, MouseEventHandler ev)
        {
            ctrl.MouseDoubleClick += ev;
            foreach (Control child in ctrl.Controls)
            {
                AttachDoubleClickEventToCard(child, ev);
            }
        }

        // =========================================================================
        // XỬ LÝ LOGIC KHI NGƯỜI DÙNG DOUBLE CLICK VÀO CARD (MỞ FORM SỬA)
        // =========================================================================
        private async void Card_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Control clickedCtrl = sender as Control;
                UC_ProductCard card = null;

                // Truy ngược lên để tìm thẻ Card gốc
                Control tempCtrl = clickedCtrl;
                while (tempCtrl != null)
                {
                    if (tempCtrl is UC_ProductCard) { card = (UC_ProductCard)tempCtrl; break; }
                    tempCtrl = tempCtrl.Parent;
                }

                if (card != null && card.Tag != null)
                {
                    int maSP = (int)card.Tag;

                    // Gọi thẳng Form Sửa (Giống y hệt code của btnSua_Click)
                    Forms.frmThemSanPham frm = new Forms.frmThemSanPham(maSP, false);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        await LoadDanhSachSanPhamAsync(); // F5 lại giao diện nếu có sửa đổi
                    }
                }
            }
        }
        // =========================================================================
        // TẠO MENU CHUỘT PHẢI
        // =========================================================================
        private Sunny.UI.UIContextMenuStrip taoMenuChuotPhai()
        {
            Sunny.UI.UIContextMenuStrip menu = new Sunny.UI.UIContextMenuStrip();
            menu.Font = new Font("Segoe UI", 11F);

            ToolStripMenuItem itemSua = new ToolStripMenuItem("Cập nhật sản phẩm");
            itemSua.Click += btnSua_Click; // Dùng chung logic với nút Sửa bên trên
            menu.Items.Add(itemSua);

            menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem itemXoa = new ToolStripMenuItem(selectedCards.Count > 1 ? $"Xóa {selectedCards.Count} sản phẩm" : "Xóa sản phẩm");
            itemXoa.ForeColor = Color.Red;
            itemXoa.Click += btnXoa_Click; // Dùng chung logic với nút Xóa bên trên
            menu.Items.Add(itemXoa);

            return menu;
        }

        // =========================================================================
        // NÚT THÊM SẢN PHẨM MỚI
        // =========================================================================
        private async void btnThem_Click(object sender, EventArgs e)
        {
            Forms.frmThemSanPham frm = new Forms.frmThemSanPham(0);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                await LoadDanhSachSanPhamAsync();
            }
        }

        // =========================================================================
        // NÚT SỬA SẢN PHẨM
        // =========================================================================
        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedCards.Count == 0)
            {
                MessageBox.Show("Vui lòng click chọn 1 sản phẩm bên dưới trước khi Sửa!", "Nhắc nhở", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (selectedCards.Count > 1)
            {
                MessageBox.Show("Chỉ có thể sửa 1 sản phẩm mỗi lần. Vui lòng bỏ chọn bớt!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maSP = (int)selectedCards[0].Tag; // Lấy thẻ duy nhất đang được chọn
            Forms.frmThemSanPham frm = new Forms.frmThemSanPham(maSP, false);
            if (frm.ShowDialog() == DialogResult.OK) await LoadDanhSachSanPhamAsync();
        }

        // =========================================================================
        // NÚT XÓA SẢN PHẨM (XÓA MULTI-SELECT CÓ TRANSACTION)
        // =========================================================================
        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedCards.Count == 0)
            {
                MessageBox.Show("Vui lòng click chọn ít nhất 1 sản phẩm bên dưới trước khi Xóa!", "Nhắc nhở", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string thongBao = selectedCards.Count == 1
                ? "Bạn có chắc chắn muốn XÓA sản phẩm này?"
                : $"Bạn có chắc chắn muốn XÓA {selectedCards.Count} sản phẩm đã chọn?";

            var res = MessageBox.Show(thongBao, "Xác nhận Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (res == DialogResult.Yes)
            {
                using (var db = new QLBHDbContext())
                {
                    // Dùng Transaction để xóa nhiều dòng an toàn (Sai 1 cái là hoàn tác hết)
                    using (var transaction = await db.Database.BeginTransactionAsync())
                    {
                        try
                        {
                            foreach (var card in selectedCards)
                            {
                                int maSP = (int)card.Tag;
                                var spXoa = await db.SanPhams.FindAsync(maSP);
                                if (spXoa != null)
                                {
                                    spXoa.DangKinhDoanh = false; // Xóa mềm
                                    db.SanPhams.Update(spXoa);
                                }
                            }

                            await db.SaveChangesAsync();
                            await transaction.CommitAsync();

                            selectedCards.Clear(); // Dọn dẹp danh sách
                            await LoadDanhSachSanPhamAsync(); // F5 lại giao diện
                        }
                        catch (Exception ex)
                        {
                            await transaction.RollbackAsync();
                            MessageBox.Show("Có lỗi xảy ra trong quá trình xóa: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        // =========================================================================
        // TRANG TRÍ GIAO DIỆN (BO GÓC)
        // =========================================================================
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

        private void UC_SanPham_Resize(object sender, EventArgs e)
        {
            ApplyRoundedCorners();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                // Nhấn Delete: Xóa sản phẩm (nếu có chọn)
                case Keys.Delete:
                    btnXoa_Click(null, null);
                    return true;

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
                    _ = LoadDanhSachSanPhamAsync(); // Gọi hàm async
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}