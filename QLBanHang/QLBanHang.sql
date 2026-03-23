-- ========================================================
-- ĐỒ ÁN: QUẢN LÝ BÁN HÀNG
-- Database: QLBanHang
-- ========================================================

CREATE DATABASE QLBanHang;
GO
USE QLBanHang;
GO

-----------------------------------------------------------
-- 1. NHÓM DANH MỤC (MASTER DATA)
-----------------------------------------------------------

CREATE TABLE ChatLieu (
    MaChatLieu INT IDENTITY(1,1) PRIMARY KEY,
    TenChatLieu NVARCHAR(100) NOT NULL
);

CREATE TABLE NhaCungCap (
    MaNCC INT IDENTITY(1,1) PRIMARY KEY,
    TenNCC NVARCHAR(200) NOT NULL,
    DiaChi NVARCHAR(300),
    DienThoai NVARCHAR(50)
);

CREATE TABLE HinhThucThanhToan (
    MaHTTT INT IDENTITY(1,1) PRIMARY KEY,
    TenHTTT NVARCHAR(100) NOT NULL
);

CREATE TABLE SanPham (
    MaSanPham INT IDENTITY(1,1) PRIMARY KEY,
    TenSanPham NVARCHAR(200) NOT NULL,
    MaChatLieu INT NULL,
    SoLuongTon INT NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0),
    GiaBan DECIMAL(18,2) DEFAULT 0 CHECK (GiaBan >= 0),
    DonViTinh NVARCHAR(50),
    HinhAnh VARBINARY(MAX),
    DangKinhDoanh BIT DEFAULT 1,
    MoTa NVARCHAR(70),
    CONSTRAINT FK_SanPham_ChatLieu FOREIGN KEY (MaChatLieu) REFERENCES ChatLieu(MaChatLieu)
);

-- CHUYỂN BẢNG ChucVu LÊN TRÊN BẢNG NhanVien
CREATE TABLE ChucVu (
    MaChucVu INT PRIMARY KEY,
    TenChucVu NVARCHAR(100)
);

CREATE TABLE NhanVien (
    MaNhanVien INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(150) NOT NULL,
    GioiTinh BIT,
    DienThoai NVARCHAR(12) UNIQUE,
    MaChucVu INT,
    CONSTRAINT FK_NhanVien_ChucVu FOREIGN KEY (MaChucVu) REFERENCES ChucVu(MaChucVu)
);

CREATE TABLE KhachHang (
    MaKhachHang INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(200) NOT NULL,
    DienThoai NVARCHAR(50),
    DiemTichLuy INT DEFAULT 0,
    DiaChi NVARCHAR(50)
);

CREATE TABLE KhuyenMai (
    MaKhuyenMai VARCHAR(20) PRIMARY KEY,
    TenChuongTrinh NVARCHAR(100),
    PhanTramGiam INT DEFAULT 0 CHECK (PhanTramGiam BETWEEN 0 AND 100),
    NgayBatDau DATE,
    NgayKetThuc DATE,
    CONSTRAINT CHK_NgayKhuyenMai CHECK (NgayKetThuc >= NgayBatDau) 
);

-----------------------------------------------------------
-- 2. NHÓM GIAO DỊCH (TRANSACTIONS)
-----------------------------------------------------------

CREATE TABLE HoaDonBan (
    MaHoaDon INT IDENTITY(1,1) PRIMARY KEY,
    MaNhanVien INT NOT NULL,
    MaKhachHang INT NULL,
    MaKhuyenMai VARCHAR(20) NULL,
    MaHTTT INT NULL,
    NgayBan DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18,2) DEFAULT 0,
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
    CONSTRAINT FK_HoaDon_KhuyenMai FOREIGN KEY (MaKhuyenMai) REFERENCES KhuyenMai(MaKhuyenMai),
    CONSTRAINT FK_HoaDon_HTTT FOREIGN KEY (MaHTTT) REFERENCES HinhThucThanhToan(MaHTTT)
);

CREATE TABLE ChiTietHoaDonBan (
    MaHoaDon INT NOT NULL,
    MaSanPham INT NOT NULL,
    SoLuong INT NOT NULL DEFAULT 1 CHECK (SoLuong > 0),
    DonGiaBan DECIMAL(18,2) NOT NULL,
    ThanhTien AS (SoLuong * DonGiaBan) PERSISTED,
    PRIMARY KEY (MaHoaDon, MaSanPham),
    CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDonBan(MaHoaDon) ON DELETE CASCADE,
    CONSTRAINT FK_CTHD_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham)
);

CREATE TABLE DoiTraHang (
    MaDoiTra INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon INT NOT NULL,
    NgayDoiTra DATETIME DEFAULT GETDATE(),
    LyDoDoiTra NVARCHAR(255),
    TongTienHoanTra DECIMAL(18,2) DEFAULT 0,
    CONSTRAINT FK_DoiTra_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDonBan(MaHoaDon)
);

CREATE TABLE PhieuNhapKho (
    MaPhieuNhap INT IDENTITY(1,1) PRIMARY KEY,
    MaNCC INT NOT NULL,
    MaNhanVien INT NOT NULL,
    NgayNhap DATETIME DEFAULT GETDATE(),
    TongTienNhap DECIMAL(18,2) DEFAULT 0,
    CONSTRAINT FK_PhieuNhap_NCC FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
    CONSTRAINT FK_PhieuNhap_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);

CREATE TABLE ChiTietPhieuNhap (
    MaPhieuNhap INT NOT NULL,
    MaSanPham INT NOT NULL,
    SoLuongNhap INT NOT NULL CHECK (SoLuongNhap > 0),
    DonGiaNhap DECIMAL(18,2) NOT NULL,
    PRIMARY KEY (MaPhieuNhap, MaSanPham),
    CONSTRAINT FK_CTPN_PhieuNhap FOREIGN KEY (MaPhieuNhap) REFERENCES PhieuNhapKho(MaPhieuNhap) ON DELETE CASCADE
);

CREATE TABLE TaiKhoan (
    MaNhanVien INT PRIMARY KEY,
    TenDangNhap VARCHAR(50) UNIQUE NOT NULL, -- Thêm cột này (UNIQUE để không ai được tạo trùng tên)
    MatKhau NVARCHAR(100) NOT NULL,
    PhanQuyen INT NOT NULL DEFAULT 0,
    TrangThai BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
    ON UPDATE CASCADE
    ON DELETE CASCADE
);
GO

-----------------------------------------------------------
-- 3. DỮ LIỆU MẪU (DEMO CHUYÊN NGHIỆP)
-----------------------------------------------------------

INSERT INTO ChatLieu (TenChatLieu) VALUES
(N'Cotton'), (N'Jean'), (N'Lụa'), (N'Polyester'), (N'Da'),
(N'Vải thô'), (N'Nỉ'), (N'Kaki'), (N'Denim'), (N'Len'),
(N'Voan'), (N'Canvas'), (N'Kate'), (N'Bamboo'), (N'Spandex');

INSERT INTO NhaCungCap (TenNCC, DiaChi, DienThoai) VALUES
(N'Công ty May Việt Tiến',        N'TP.HCM',     '0903124578'),
(N'Công ty May Nhà Bè',           N'TP.HCM',     '0912456789'),
(N'Công ty Dệt Phong Phú',        N'Bình Dương', '0987654321'),
(N'Công ty Thời Trang 360',       N'Hà Nội',     '0973124568'),
(N'Công ty Vinatex',              N'Hà Nội',     '0945678123'),
(N'Công ty May Sài Gòn',          N'TP.HCM',     '0934567891'),
(N'Công ty Dệt Đông Xuân',        N'Hải Phòng',  '0963457812'),
(N'Công ty Thời Trang Trẻ',       N'Đà Nẵng',    '0704567893'),
(N'Công ty Thời Trang Xanh',      N'Cần Thơ',    '0835678912'),
(N'Công ty Vải Việt',             N'Long An',    '0823456789'),
(N'Công ty Vải Á Đông',           N'Bình Dương', '0394567810'),
(N'Công ty May Hòa Thọ',          N'Đà Nẵng',    '0356789123'),
(N'Công ty Dệt Kim Đông',         N'Hà Nội',     '0923456781'),
(N'Công ty Thời Trang ABC',       N'TP.HCM',     '0812345679'),
(N'Công ty Thời Trang XYZ',       N'Hà Nội',     '0887654321');

INSERT INTO HinhThucThanhToan (TenHTTT) VALUES
(N'Tiền mặt'), (N'Chuyển khoản'), (N'Ví MoMo'), (N'Ví ZaloPay'), (N'Thẻ tín dụng'),
(N'Thẻ ghi nợ'), (N'VNPay'), (N'ShopeePay'), (N'PayPal'), (N'Apple Pay'),
(N'Google Pay'), (N'Thanh toán QR'), (N'Internet Banking'), (N'Tiền mặt + Chuyển khoản'), (N'Khác');

INSERT INTO ChucVu (MaChucVu, TenChucVu) VALUES
(1, N'Quản lý'),
(2, N'Nhân viên'),
(3, N'Thu ngân'),
(4, N'Bán hàng'),
(5, N'Kho');

INSERT INTO NhanVien (HoTen, GioiTinh, DienThoai, MaChucVu) VALUES
(N'Nguyễn Văn An',   1, '0912345680', 1),
(N'Trần Thị Bình',   0, '0987654310', 2),
(N'Lê Văn Cường',    1, '0374567801', 2),
(N'Phạm Thị Dung',   0, '0903123499', 2),
(N'Hoàng Văn Em',    1, '0812345699', 3),
(N'Vũ Thị Hoa',      0, '0703456712', 4),
(N'Ngô Văn Khánh',   1, '0934567808', 5),
(N'Bùi Thị Lan',     0, '0832345691', 4),
(N'Đặng Văn Minh',   1, '0961234588', 5),
(N'Phan Thị Nga',    0, '0398765402', 4),
(N'Tống Văn Phúc',   1, '0945678134', 2),
(N'Đỗ Thị Quỳnh',    0, '0823456790', 3),
(N'Hà Văn Sơn',      1, '0976543208', 4),
(N'Tạ Thị Trang',    0, '0356789133', 2),
(N'Lý Văn Tuấn',     1, '0923456709', 2);

INSERT INTO KhachHang (HoTen, DienThoai, DiemTichLuy) VALUES
(N'Nguyễn Thị Thu Hằng', '0912345678', 10),
(N'Trần Văn Minh',       '0987654321', 20),
(N'Lê Thị Thanh Tuyền',  '0374567890', 30),
(N'Phạm Văn Hoàng',      '0903123456', 15),
(N'Hoàng Thị Ngọc Mai',  '0812345679', 40),
(N'Vũ Văn Tuấn',         '0703456789', 5),
(N'Bùi Thị Kim Ngân',    '0934567890', 25),
(N'Đặng Văn Long',       '0832345678', 18),
(N'Phan Thị Mỹ Linh',    '0961234567', 50),
(N'Tống Văn Huy',        '0398765432', 60),
(N'Đỗ Thị Thanh Trúc',   '0945678123', 35),
(N'Hà Văn Phúc',         '0823456789', 12),
(N'Tạ Thị Bích Ngọc',    '0976543210', 45),
(N'Lý Văn Thành',        '0356789123', 8),
(N'Nguyễn Văn Khải',     '0923456781', 22);

INSERT INTO KhuyenMai (MaKhuyenMai, TenChuongTrinh, PhanTramGiam, NgayBatDau, NgayKetThuc) VALUES
('KM01', N'Giảm giá khai trương', 10, '2025-01-01', '2030-01-31'),
('KM02', N'Khách hàng thân thiết', 15, '2025-02-01', '2030-02-28'),
('KM03', N'Tết nguyên đán', 20, '2025-01-20', '2030-02-10'),
('KM04', N'Black Friday', 30, '2025-11-20', '2027-11-30'),
('KM05', N'Giảm cuối năm', 25, '2025-12-01', '2030-12-31'),
('KM06', N'Sinh nhật khách hàng', 10, '2025-01-01', '2030-12-31'),
('KM07', N'Flash Sale', 40, '2025-03-01', '2030-03-05'),
('KM08', N'Khuyến mãi hè', 15, '2025-06-01', '2025-06-30'),
('KM09', N'Back to School', 20, '2025-08-01', '2025-08-31'),
('KM10', N'Noel Sale', 30, '2025-12-20', '2025-12-25'),
('KM11', N'Sale Online', 10, '2025-04-01', '2025-04-30'),
('KM12', N'Giảm giá combo', 12, '2025-05-01', '2025-05-15'),
('KM13', N'Ưu đãi thành viên VIP', 35, '2025-01-01', '2030-12-31'),
('KM14', N'Sale giữa tháng', 8, '2025-06-15', '2025-06-20'),
('KM15', N'Khuyến mãi cuối tuần', 5, '2025-01-01', '2025-12-31');

INSERT INTO SanPham (TenSanPham, MaChatLieu, SoLuongTon, GiaBan, DonViTinh) VALUES
(N'Áo thun nam basic', 1, 100, 150000, N'Cái'),
(N'Áo sơ mi nữ', 3, 80, 220000, N'Cái'),
(N'Quần jean nam', 2, 60, 380000, N'Cái'),
(N'Váy công sở', 4, 40, 450000, N'Cái'),
(N'Áo khoác nỉ', 7, 30, 550000, N'Cái'),
(N'Quần kaki', 8, 70, 350000, N'Cái'),
(N'Áo hoodie', 7, 50, 520000, N'Cái'),
(N'Áo len nữ', 10, 45, 480000, N'Cái'),
(N'Áo thun nữ', 1, 90, 170000, N'Cái'),
(N'Quần short', 5, 65, 290000, N'Cái'),
(N'Áo polo', 14, 75, 260000, N'Cái'),
(N'Áo khoác jean', 9, 25, 650000, N'Cái'),
(N'Đầm dự tiệc', 11, 20, 780000, N'Cái'),
(N'Áo vest nam', 6, 15, 1200000, N'Cái'),
(N'Quần tây nữ', 8, 55, 420000, N'Cái');

INSERT INTO HoaDonBan (MaNhanVien, MaKhachHang, MaKhuyenMai, MaHTTT, NgayBan, TongTien) VALUES
(2, 1, 'KM13', 1, '2025-01-05', 270000),
(3, 2, 'KM02', 2, '2025-02-10', 380000),
(4, 3, NULL, 3, '2025-03-02', 450000),
(5, 4, 'KM03', 1, '2025-01-25', 520000),
(6, 5, NULL, 4, '2025-04-12', 290000),
(7, 6, 'KM07', 5, '2025-03-03', 780000),
(8, 7, NULL, 6, '2025-05-18', 350000),
(9, 8, 'KM06', 7, '2025-06-10', 420000),
(10, 9, NULL, 8, '2025-07-20', 170000),
(11, 10, 'KM08', 9, '2025-06-15', 650000),
(12, 11, NULL, 10, '2025-08-02', 480000),
(13, 12, 'KM09', 11, '2025-08-15', 550000),
(14, 13, NULL, 12, '2025-09-01', 260000),
(15, 14, 'KM15', 13, '2025-09-05', 300000),
(2, 15, NULL, 1, '2025-09-10', 1200000);

INSERT INTO ChiTietHoaDonBan (MaHoaDon, MaSanPham, SoLuong, DonGiaBan) VALUES
(1, 1, 1, 150000),
(1, 9, 1, 170000),
(2, 3, 1, 380000),
(3, 4, 1, 450000),
(4, 7, 1, 520000),
(5, 10, 1, 290000),
(6, 13, 1, 780000),
(7, 6, 1, 350000),
(8, 15, 1, 420000),
(9, 9, 1, 170000),
(10, 12, 1, 650000),
(11, 8, 1, 480000),
(12, 5, 1, 550000),
(13, 11, 1, 260000),
(14, 1, 2, 150000),
(15, 14, 1, 1200000);

INSERT INTO PhieuNhapKho (MaNCC, MaNhanVien, NgayNhap, TongTienNhap) VALUES
(1, 7, '2025-01-01', 8000000),
(2, 9, '2025-01-10', 6000000),
(3, 7, '2025-02-01', 9000000),
(4, 9, '2025-02-15', 5000000),
(5, 7, '2025-03-01', 7500000),
(6, 9, '2025-03-20', 8200000),
(7, 7, '2025-04-01', 4000000),
(8, 9, '2025-04-18', 6700000),
(9, 7, '2025-05-01', 7200000),
(10, 9, '2025-05-15', 8300000),
(11, 7, '2025-06-01', 9100000),
(12, 9, '2025-06-20', 6200000),
(13, 7, '2025-07-01', 8800000),
(14, 9, '2025-07-15', 9400000),
(15, 7, '2025-08-01', 7600000);

INSERT INTO ChiTietPhieuNhap (MaPhieuNhap, MaSanPham, SoLuongNhap, DonGiaNhap) VALUES
(1, 1, 50, 80000),
(2, 2, 40, 120000),
(3, 3, 30, 200000),
(4, 4, 20, 250000),
(5, 5, 25, 300000),
(6, 6, 35, 180000),
(7, 7, 20, 280000),
(8, 8, 25, 260000),
(9, 9, 40, 90000),
(10, 10, 30, 150000),
(11, 11, 35, 130000),
(12, 12, 15, 350000),
(13, 13, 10, 400000),
(14, 14, 8, 600000),
(15, 15, 25, 220000);

INSERT INTO DoiTraHang (MaHoaDon, NgayDoiTra, LyDoDoiTra, TongTienHoanTra) VALUES
(3, '2025-03-05', N'Sản phẩm lỗi đường may', 450000),
(6, '2025-03-06', N'Khách đổi size', 780000),
(9, '2025-07-22', N'Không đúng mẫu', 170000),
(12, '2025-08-18', N'Lỗi kỹ thuật', 550000),
(14, '2025-09-07', N'Khách không ưng ý', 300000);

-- Thêm 5 tài khoản đại diện cho 5 chức vụ khác nhau
INSERT INTO TaiKhoan (MaNhanVien, TenDangNhap, MatKhau, PhanQuyen, TrangThai) VALUES
(1, 'admin', 'admin123', 0, 1),      -- Mã NV 1: Nguyễn Văn An (Quản lý - Admin)
(2, 'nhanvien', 'nv123', 1, 1),      -- Mã NV 2: Trần Thị Bình (Nhân viên)
(5, 'thungan', 'tn123', 1, 1),       -- Mã NV 5: Hoàng Văn Em (Thu ngân)
(6, 'banhang', 'bh123', 1, 1),       -- Mã NV 6: Vũ Thị Hoa (Bán hàng)
(7, 'thukho', 'tk123', 1, 1);        -- Mã NV 7: Ngô Văn Khánh (Nhân viên Kho)
-----------------------------------------------------------
-- 4. HIỂN THỊ DỮ LIỆU ĐỂ KIỂM TRA (SELECT ALL TABLES)
-----------------------------------------------------------
SELECT * FROM ChatLieu;
SELECT * FROM NhaCungCap;
SELECT * FROM HinhThucThanhToan;
SELECT * FROM ChucVu;
SELECT * FROM SanPham;
SELECT * FROM NhanVien;
SELECT * FROM KhachHang;
SELECT * FROM KhuyenMai;
SELECT * FROM HoaDonBan;
SELECT * FROM ChiTietHoaDonBan;
SELECT * FROM DoiTraHang;
SELECT * FROM PhieuNhapKho;
SELECT * FROM ChiTietPhieuNhap;
SELECT * FROM TaiKhoan;