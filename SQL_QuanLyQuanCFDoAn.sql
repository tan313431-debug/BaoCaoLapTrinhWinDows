CREATE DATABASE QuanLyQuanCaPhe;
GO
USE QuanLyQuanCaPhe;
GO
CREATE TABLE LoaiMon(
    MaLoai INT IDENTITY PRIMARY KEY,
    TenLoai NVARCHAR(100)
);

-- Bảng SanPham (Phụ thuộc LoaiMon)
CREATE TABLE SanPham(
    MaSP INT IDENTITY PRIMARY KEY,
    TenSP NVARCHAR(100),
    Gia DECIMAL(18,0),
    MaLoai INT,
    FOREIGN KEY (MaLoai) REFERENCES LoaiMon(MaLoai)
);

-- Bảng NhanVien (Không phụ thuộc ai)
CREATE TABLE NhanVien(
    MaNV INT IDENTITY PRIMARY KEY,
    TenNV NVARCHAR(100),
    GioiTinh NVARCHAR(10),
    NgaySinh DATE,
    DienThoai VARCHAR(15),
    DiaChi NVARCHAR(200),
    ChucVu NVARCHAR(50)
);

-- Bảng HoaDon (Phụ thuộc NhanVien)
CREATE TABLE HoaDon(
    MaHD INT IDENTITY PRIMARY KEY,
    NgayLap DATETIME DEFAULT GETDATE(),
    TongTien DECIMAL(18,0),
    MaNV INT,
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

-- Bảng ChiTietHoaDon (Phụ thuộc HoaDon và SanPham)
CREATE TABLE ChiTietHoaDon(
    MaCT INT IDENTITY PRIMARY KEY,
    MaHD INT,
    MaSP INT,
    SoLuong INT,
    DonGia DECIMAL(18,0),
    ThanhTien DECIMAL(18,0),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

-- Bảng TaiKhoan (Phụ thuộc NhanVien)
CREATE TABLE TaiKhoan(
    MaTK INT IDENTITY PRIMARY KEY,
    Username VARCHAR(50) UNIQUE,
    Password VARCHAR(100),
    MaNV INT,
    Role NVARCHAR(20),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

-- Bảng ChamCong (Phụ thuộc NhanVien)
CREATE TABLE ChamCong(
    MaCC INT IDENTITY PRIMARY KEY,
    MaNV INT,
    Ngay DATE,
    GioVao TIME,
    GioRa TIME,
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO



-- Thêm LoaiMon
INSERT INTO LoaiMon (TenLoai) VALUES (N'Trà'),(N'Cà phê'),(N'Sinh tố'),(N'Yogurt'),(N'Bánh'),(N'Nước ép');

-- Thêm SanPham
INSERT INTO SanPham (TenSP, Gia, MaLoai) VALUES
(N'Trà Gừng Mật Ong', 40000, 1),
(N'Trà Đào', 45000, 1),
(N'Trà Vãi', 30000, 1),
(N'Trà Tắc Xí Muội', 35000, 1),
(N'Trà Hoa Nhài', 35000, 1),
(N'Trà ổi Hồng', 30000, 1),

(N'Cà Phê Đen', 30000, 2),
(N'Cà Phê Sữa', 35000, 2),
(N'Cà Phê Chồn', 50000, 2),

(N'Sinh Tố Bơ', 45000, 3),
(N'Sinh Tố Dâu', 37000, 3),
(N'Sinh Tố Xoài', 35000, 3),
(N'Sinh Tố SaPoChe', 45000, 3),
(N'Sting 2 tẩy', 25000, 3),

(N'Yogurt Hạt Đác', 40000, 4),
(N'Yogurt Nếp Cẩm', 40000, 4),
(N'Yogurt Dâu Hạt Đác', 40000, 4),
(N'Yogurt Xoài', 40000, 4),
(N'Yogurt Chanh Dây', 40000, 4),

(N'Bánh Gấu', 40000, 5),
(N'Bánh Cookie', 20000, 5),

(N'Nước Ép Dưa Hấu', 35000, 6),
(N'Nước Ép Ổi', 35000, 6),
(N'Nước Ép Thơm', 35000, 6),
(N'Cam Vắt', 35000, 6),
(N'Nước Ép Táo', 35000, 6),
(N'Nước Cà Rốt', 35000, 6);


-- Thêm NhanVien
INSERT INTO NhanVien (TenNV, GioiTinh, NgaySinh, DienThoai, DiaChi, ChucVu) VALUES
(N'Nguyễn Ngọc Tấn', N'Nam', '2006-11-04', '0909123456', N'Bình Định', N'Quản lý'),
(N'Hoàng Cao Khánh Lâm', N'Nam', '2006-05-10', '0909234567', N'Nha Trang', N'Nhân viên');

-- Thêm TaiKhoan
INSERT INTO TaiKhoan (Username, Password, MaNV, Role) VALUES 
('admin', '123', 1, 'Admin'),
('nhanvien1', '123', 2, 'Staff');


ALTER TABLE NhanVien ADD Email VARCHAR(100);
ALTER TABLE NhanVien ADD NgayVaoLam DATE;

CREATE TABLE BangLuong (
    MaBL INT IDENTITY PRIMARY KEY,
    MaNV INT,
    Thang INT,
    Nam INT,
    LuongCoBan DECIMAL(18,0),
    GioOT0 FLOAT,
    GioOT1 FLOAT,
    GioOT2 FLOAT,
    PhuCap DECIMAL(18,0),
    ThucLanh DECIMAL(18,0),
    NgayTinh DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
ALTER TABLE BangLuong ALTER COLUMN LuongCoBan DECIMAL(18,3);


ALTER TABLE BangLuong ALTER COLUMN PhuCap DECIMAL(18,3);


ALTER TABLE BangLuong ALTER COLUMN ThucLanh DECIMAL(18,3);
SELECT * FROM BangLuong
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME='SanPham' AND COLUMN_NAME='HinhAnh')
    ALTER TABLE SanPham ADD HinhAnh NVARCHAR(500)
    ALTER TABLE SanPham ADD IsActive BIT DEFAULT 1;
    UPDATE SanPham SET IsActive = 1;
    ALTER TABLE ChamCong
ADD Thu NVARCHAR(20);

ALTER TABLE ChamCong
ADD TongGio FLOAT;

ALTER TABLE ChamCong
ADD GioOT0 FLOAT DEFAULT 0;

ALTER TABLE ChamCong
ADD GioOT1 FLOAT DEFAULT 0;

ALTER TABLE ChamCong
ADD GioOT2 FLOAT DEFAULT 0;
SELECT * FROM ChamCong