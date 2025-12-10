CREATE DATABASE QLNV;
GO
USE QLNV;
GO

-- BẢNG PHÒNG BAN
CREATE TABLE PhongBan
(
	MaPB NVARCHAR(10) PRIMARY KEY,
	TenPB NVARCHAR(50) NOT NULL
);
GO

-- BẢNG NHÂN VIÊN
CREATE TABLE NhanVien
(
	MaNV NVARCHAR(10) PRIMARY KEY,
	HoNV NVARCHAR(50) NOT NULL,
	TenNV NVARCHAR(10) NOT NULL,
	GioiTinh BIT DEFAULT(1),
	NgaySinh DATE,
	Luong INT,
	AnhNV NVARCHAR(100), -- tên file hoặc đường dẫn ảnh
	DiaChi NVARCHAR(100) NOT NULL,
	MaPB NVARCHAR(10) NOT NULL 
		FOREIGN KEY REFERENCES PhongBan(MaPB)
		ON UPDATE CASCADE
		ON DELETE CASCADE
);
GO

-- BẢNG QUẢN TRỊ
CREATE TABLE QuanTri
(
	Email VARCHAR(50) PRIMARY KEY,
	Admin BIT,
	HoTen NVARCHAR(50),
	[Password] NVARCHAR(50)
);
GO

-- DỮ LIỆU MẪU
INSERT INTO PhongBan VALUES 
('KD', N'Phòng Kinh Doanh'),
('KT', N'Phòng Kế Toán');
GO

INSERT INTO QuanTri VALUES
('thanhbc@ntu.edu.vn', 1, N'Bùi Chí Thành', '123');
GO

INSERT INTO NhanVien VALUES 
('KD001', N'Vũ Tiến', N'Dương', 1, '1995-11-23', 6100000, N'employee.png', N'Nha Trang, Khánh Hòa', N'KD'),
('KD012', N'Bùi Chí', N'Thành', 1, '1990-01-01', 5500000, N'employee.png', N'Nha Trang - Khánh Hòa', N'KD'),
('KD002', N'Phạm Thành', N'Ân', 1, '1993-12-08', 3000000, N'employee.png', N'Nha Trang, Khánh Hòa', N'KD'),
('KD003', N'Nguyễn Hồng', N'Chương', 1, '1990-02-02', 3500000, N'employee.png', N'Nha Trang, Khánh Hòa', N'KD'),
('KD004', N'Dương Hồng', N'Đức', 1, '1994-04-06', 4000000, N'employee.png', N'Nha Trang, Khánh Hòa', N'KD'),
('KD005', N'Nguyễn Minh Phương', N'Thảo', 0, '1995-03-16', 4500000, N'employee.png', N'Nha Trang, Khánh Hòa', N'KD'),
('KD006', N'Nguyễn Hồng', N'Liên', 0, '1997-08-12', 5000000, N'employee.png', N'Nha Trang, Khánh Hòa', N'KD'),
('KT001', N'Lê Thị Thùy', N'Duyên', 0, '1970-01-01', 6000000, N'employee.png', N'Nha Trang, Khánh Hòa', N'KT'),
('KT002', N'Nguyễn Thị Mỹ', N'Linh', 0, '2000-04-30', 5500000, N'employee.png', N'Nha Trang, Khánh Hòa', N'KT'),
('KT003', N'Nguyễn Hữu Vinh', N'Quang', 1, '2000-03-19', 6000000, N'employee.png', N'Nha Trang, Khánh Hòa', N'KT'),
('KT004', N'Nguyễn Công', N'Phương', 1, '1990-12-19', 6000000, N'employee.png', N'Nha Trang, Khánh Hòa', N'KT');
GO
CREATE OR ALTER PROCEDURE NhanVien_TimKiem
    @MaNV NVARCHAR(10) = NULL,
    @HoTen NVARCHAR(50) = NULL,
    @GioiTinh BIT = NULL,
    @LuongMin INT = NULL,
    @LuongMax INT = NULL,
    @DiaChi NVARCHAR(100) = NULL,
    @MaPB NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SqlStr NVARCHAR(MAX);
    DECLARE @ParamDef NVARCHAR(2000);

    SET @SqlStr = N'
        SELECT 
            NV.MaNV,
            NV.HoNV,
            NV.TenNV,
            NV.GioiTinh,
            NV.NgaySinh,
            NV.Luong,
            NV.DiaChi,
            NV.MaPB,
            NV.AnhNV,
            PB.TenPB
        FROM NhanVien NV
        LEFT JOIN PhongBan PB ON NV.MaPB = PB.MaPB
        WHERE 1=1
    ';

    IF @MaNV IS NOT NULL AND @MaNV <> N''
        SET @SqlStr += N' AND NV.MaNV COLLATE Vietnamese_CI_AI LIKE N''%'' + @MaNV + N''%''';

    IF @HoTen IS NOT NULL AND @HoTen <> N''
        SET @SqlStr += N' AND (NV.HoNV + N'' '' + NV.TenNV) COLLATE Vietnamese_CI_AI LIKE N''%'' + @HoTen + N''%''';

    IF @GioiTinh IS NOT NULL
        SET @SqlStr += N' AND NV.GioiTinh = @GioiTinh';

    IF @LuongMin IS NOT NULL AND @LuongMax IS NOT NULL
        SET @SqlStr += N' AND NV.Luong BETWEEN @LuongMin AND @LuongMax';
    ELSE IF @LuongMin IS NOT NULL
        SET @SqlStr += N' AND NV.Luong >= @LuongMin';
    ELSE IF @LuongMax IS NOT NULL
        SET @SqlStr += N' AND NV.Luong <= @LuongMax';

    IF @DiaChi IS NOT NULL AND @DiaChi <> N''
        SET @SqlStr += N' AND NV.DiaChi COLLATE Vietnamese_CI_AI LIKE N''%'' + @DiaChi + N''%''';

    IF @MaPB IS NOT NULL AND @MaPB <> N''
        SET @SqlStr += N' AND NV.MaPB COLLATE Vietnamese_CI_AI LIKE N''%'' + @MaPB + N''%''';

    SET @ParamDef = N'@MaNV NVARCHAR(10),
                     @HoTen NVARCHAR(50),
                     @GioiTinh BIT,
                     @LuongMin INT,
                     @LuongMax INT,
                     @DiaChi NVARCHAR(100),
                     @MaPB NVARCHAR(10)';

    EXEC sp_executesql 
        @SqlStr, 
        @ParamDef,
        @MaNV = @MaNV,
        @HoTen = @HoTen,
        @GioiTinh = @GioiTinh,
        @LuongMin = @LuongMin,
        @LuongMax = @LuongMax,
        @DiaChi = @DiaChi,
        @MaPB = @MaPB;
END;
GO


-- XEM DỮ LIỆU NHÂN VIÊN (CÓ ẢNH)
SELECT 
	MaNV AS [Mã NV],
	(HoNV + N' ' + TenNV) AS [Họ tên],
	CASE GioiTinh WHEN 1 THEN N'Nam' ELSE N'Nữ' END AS [Giới tính],
	FORMAT(NgaySinh, 'dd/MM/yyyy') AS [Ngày sinh],
	Luong AS [Lương],
	AnhNV AS [Ảnh nhân viên],
	DiaChi AS [Địa chỉ],
	MaPB AS [Phòng ban]

FROM NhanVien;
GO
