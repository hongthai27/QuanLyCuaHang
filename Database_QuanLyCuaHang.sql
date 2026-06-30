USE master;
GO

-- Xóa database cũ nếu tồn tại để làm lại từ đầu
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'QuanLyCuaHang')
BEGIN
    ALTER DATABASE QuanLyCuaHang SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyCuaHang;
END
GO

CREATE DATABASE QuanLyCuaHang;
GO

USE QuanLyCuaHang;
GO

-- Bảng NguoiDung
CREATE TABLE NguoiDung (
    MaND INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(100) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    VaiTro NVARCHAR(20) NOT NULL CHECK (VaiTro IN ('Admin', 'NhanVien'))
);
GO

-- Bảng DanhMuc
CREATE TABLE DanhMuc (
    MaDM INT IDENTITY(1,1) PRIMARY KEY,
    TenDM NVARCHAR(100) NOT NULL
);
GO

-- Bảng SanPham
CREATE TABLE SanPham (
    MaSP INT IDENTITY(1,1) PRIMARY KEY,
    TenSP NVARCHAR(200) NOT NULL,
    GiaBan DECIMAL(18, 0) NOT NULL DEFAULT 0,
    SoLuong INT NOT NULL DEFAULT 0 CHECK (SoLuong >= 0),
    MaDM INT NOT NULL,
    CONSTRAINT FK_SanPham_DanhMuc FOREIGN KEY (MaDM) REFERENCES DanhMuc(MaDM)
);
GO

-- Bảng HoaDon
CREATE TABLE HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    NgayLap DATETIME NOT NULL DEFAULT GETDATE(),
    TongTien DECIMAL(18, 0) NOT NULL DEFAULT 0,
    MaND INT NOT NULL,
    CONSTRAINT FK_HoaDon_NguoiDung FOREIGN KEY (MaND) REFERENCES NguoiDung(MaND)
);
GO

-- Bảng ChiTietHoaDon
CREATE TABLE ChiTietHoaDon (
    MaCT INT IDENTITY(1,1) PRIMARY KEY,
    MaHD INT NOT NULL,
    MaSP INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18, 0) NOT NULL,
    CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    CONSTRAINT FK_CTHD_SanPham FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);
GO

-- Dữ liệu mẫu: NguoiDung
INSERT INTO NguoiDung (TenDangNhap, MatKhau, HoTen, VaiTro) VALUES
('admin', '123456', N'Trần Văn Quản Lý', 'Admin'),
('nhanvien1', '123456', N'Nguyễn Thị Thu Ngân', 'NhanVien'),
('nhanvien2', '123456', N'Lê Minh Bán Hàng', 'NhanVien');

-- Dữ liệu mẫu: DanhMuc
INSERT INTO DanhMuc (TenDM) VALUES
(N'Áo Thun'), (N'Áo Sơ Mi'), (N'Áo Khoác'), (N'Áo Len'), (N'Áo Polo'),
(N'Quần Jeans'), (N'Quần Tây'), (N'Quần Kaki'), (N'Quần Short'), (N'Quần Thể Thao'),
(N'Váy Chữ A'), (N'Đầm Dạ Hội'), (N'Chân Váy Xếp Ly'), (N'Đầm Body'),
(N'Giày Sneaker'), (N'Giày Tây'), (N'Giày Cao Gót'), (N'Sandal'),
(N'Túi Xách Da'), (N'Balo Thời Trang'), (N'Ví Nam'), (N'Ví Nữ'),
(N'Thắt Lưng Da'), (N'Kính Mát'), (N'Đồng Hồ Nam'), (N'Đồng Hồ Nữ'),
(N'Mũ Lưỡi Trai'), (N'Khăn Choàng'), (N'Tất / Vớ'), (N'Đồ Lót');

-- Dữ liệu mẫu: SanPham
INSERT INTO SanPham (TenSP, GiaBan, SoLuong, MaDM) VALUES
(N'Áo thun cotton cổ tròn basic trắng', 150000, 100, 1),
(N'Áo thun in hình Graphic đen', 180000, 80, 1),
(N'Áo sơ mi Oxford tay dài xanh nhạt', 350000, 50, 2),
(N'Áo sơ mi lụa công sở nữ trắng', 420000, 40, 2),
(N'Áo khoác Bomber nỉ xám', 550000, 30, 3),
(N'Áo khoác dạ dáng dài nâu', 1200000, 15, 3),
(N'Quần Jeans nam dáng Slimfit xanh đậm', 450000, 60, 6),
(N'Quần Jeans nữ ống rộng Retro', 480000, 45, 6),
(N'Quần Tây nam công sở cạp cao đen', 500000, 70, 7),
(N'Váy chữ A kẻ caro Vintage', 280000, 25, 11),
(N'Đầm trễ vai dự tiệc đỏ đô', 850000, 10, 12),
(N'Giày Sneaker nam da PU trắng', 650000, 40, 15),
(N'Giày cao gót 7p mũi nhọn đen', 550000, 35, 17),
(N'Túi xách nữ mini đeo chéo xám', 320000, 50, 19),
(N'Balo laptop chống nước đen', 400000, 60, 20),
(N'Thắt lưng nam da bò khóa tự động', 250000, 100, 23),
(N'Kính mát nam phân cực UV400', 300000, 40, 24);

-- Dữ liệu mẫu: HoaDon & ChiTietHoaDon
DECLARE @Ngay DATETIME;
DECLARE @MaHD INT;

-- ================= NĂM 2025 (ĐỦ 12 THÁNG) =================

-- Tháng 1/2025
SET @Ngay = '2025-01-10 10:00:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 48000000, 2);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 1, 2, 15000000), (@MaHD, 2, 1, 1800000);

-- Tháng 2/2025
SET @Ngay = '2025-02-14 15:30:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 120000000, 3);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 6, 1, 120000000);

-- Tháng 3/2025
SET @Ngay = '2025-03-20 11:15:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 70000000, 2);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 3, 2, 35000000);

-- Tháng 4/2025
SET @Ngay = '2025-04-18 16:45:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 133000000, 2);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 4, 2, 4200000), (@MaHD, 7, 1, 4500000);

-- Tháng 5/2025
SET @Ngay = '2025-05-05 09:00:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 5500000, 3);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 5, 1, 5500000);

-- Tháng 6/2025
SET @Ngay = '2025-06-22 14:20:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 9600000, 2);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 8, 2, 4800000);

-- Tháng 7/2025
SET @Ngay = '2025-07-19 10:30:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 10000000, 3);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 9, 2, 5000000);

-- Tháng 8/2025
SET @Ngay = '2025-08-12 17:00:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 84000000, 2);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 10, 3, 28000000);

-- Tháng 9/2025
SET @Ngay = '2025-09-09 13:10:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 8500000, 3);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 11, 1, 8500000);

-- Tháng 10/2025
SET @Ngay = '2025-10-31 19:40:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 130000000, 2);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 12, 2, 6500000);

-- Tháng 11/2025
SET @Ngay = '2025-11-15 11:25:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 110000000, 3);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 13, 2, 5500000);

-- Tháng 12/2025
SET @Ngay = '2025-12-24 21:00:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 16400000, 2);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 14, 2, 3020000), (@MaHD, 15, 1, 40000000), (@MaHD, 3, 1, 350000), (@MaHD, 17, 1, 300000);


-- ================= NĂM 2026 (TỪ THÁNG 1 ĐẾN THÁNG 5) =================

-- Tháng 1/2026
SET @Ngay = '2026-01-05 10:15:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 75000000, 3);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 16, 3, 25000000);

-- Tháng 2/2026
SET @Ngay = '2026-02-14 14:20:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 120000000, 2);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 17, 4, 300000);

-- Tháng 3/2026
SET @Ngay = '2026-03-18 16:30:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 93000000, 3);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 1, 1, 15000000), (@MaHD, 8, 1, 4800000), (@MaHD, 2, 1, 18000000);

-- Tháng 4/2026
SET @Ngay = '2026-04-25 09:45:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 140000000, 2);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 15, 2, 40000000), (@MaHD, 9, 1, 50000000), (@MaHD, 14, 1, 3200000);

-- Tháng 5/2026
SET @Ngay = '2026-05-12 11:00:00';
INSERT INTO HoaDon (NgayLap, TongTien, MaND) VALUES (@Ngay, 1900000, 2);
SET @MaHD = SCOPE_IDENTITY();
INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, 6, 1, 1200000), (@MaHD, 3, 2, 350000);
GO