CREATE DATABASE KT0720_65133141;
GO
USE KT0720_65133141;
GO

-- Bảng LỚP
CREATE TABLE Lop
(
    MaLop NVARCHAR(10) PRIMARY KEY,
    TenLop NVARCHAR(50) NOT NULL
);
GO

-- Bảng SINH VIÊN
CREATE TABLE SinhVien
(
    MaSV NVARCHAR(10) PRIMARY KEY,
    HoSV NVARCHAR(50) NOT NULL,
    TenSV NVARCHAR(10) NOT NULL,
    NgaySinh DATE,
    GioiTinh BIT DEFAULT(1), -- 1: Nam, 0: Nữ
    AnhSV NVARCHAR(100), -- tên file ảnh
    DiaChi NVARCHAR(100) NOT NULL,
    MaLop NVARCHAR(10) NOT NULL
        FOREIGN KEY REFERENCES Lop(MaLop)
        ON UPDATE CASCADE
        ON DELETE CASCADE
);
GO
-- Thêm dữ liệu mẫu cho bảng Lớp
INSERT INTO Lop VALUES
('KTPM1', N'Lớp Kỹ Thuật Phần Mềm 1'),
('KTPM2', N'Lớp Kỹ Thuật Phần Mềm 2'),
('CNTT1', N'Lớp Công Nghệ Thông Tin 1');
GO

-- Thêm dữ liệu mẫu cho bảng Sinh viên
INSERT INTO SinhVien VALUES
('SV001', N'Lê Văn', N'Hoàng', CAST(N'2003-03-15' AS Date), 1, N'student.png', N'Nha Trang, Khánh Hòa', 'KTPM1'),
('SV002', N'Nguyễn Thị Hương', N'Ly', CAST(N'2002-08-20' AS Date), 0, N'student.png', N'Ninh Hoà, Khánh Hòa', 'CNTT1'),
('SV003', N'Nguyễn Quốc Minh', N'Huy', CAST(N'2003-12-10' AS Date), 1, N'student.png', N'Cam Lâm, Khánh Hòa', 'KTPM2');
GO
CREATE OR ALTER PROCEDURE SinhVien_TimKiem
    @MaSV NVARCHAR(10) = NULL,
    @HoTen NVARCHAR(50) = NULL,
    @GioiTinh BIT = NULL,
    @DiaChi NVARCHAR(100) = NULL,
    @MaLop NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SqlStr NVARCHAR(MAX);
    DECLARE @ParamDef NVARCHAR(2000);

    SET @SqlStr = N'
        SELECT 
            SV.MaSV,
            SV.HoSV,
            SV.TenSV,
            SV.GioiTinh,
            SV.NgaySinh,
            SV.DiaChi,
            SV.AnhSV,
            SV.MaLop,
            L.TenLop
        FROM SinhVien SV
        LEFT JOIN Lop L ON SV.MaLop = L.MaLop
        WHERE 1=1
    ';

    -- Tìm theo mã sinh viên
    IF @MaSV IS NOT NULL AND @MaSV <> N''
        SET @SqlStr += N' AND SV.MaSV COLLATE Vietnamese_CI_AI LIKE N''%'' + @MaSV + N''%''';

    -- Tìm theo họ tên
    IF @HoTen IS NOT NULL AND @HoTen <> N''
        SET @SqlStr += N' AND (SV.HoSV + N'' '' + SV.TenSV) COLLATE Vietnamese_CI_AI LIKE N''%'' + @HoTen + N''%''';

    -- Tìm theo giới tính
    IF @GioiTinh IS NOT NULL
        SET @SqlStr += N' AND SV.GioiTinh = @GioiTinh';

    -- Tìm theo địa chỉ
    IF @DiaChi IS NOT NULL AND @DiaChi <> N''
        SET @SqlStr += N' AND SV.DiaChi COLLATE Vietnamese_CI_AI LIKE N''%'' + @DiaChi + N''%''';

    -- Tìm theo mã lớp
    IF @MaLop IS NOT NULL AND @MaLop <> N''
        SET @SqlStr += N' AND SV.MaLop COLLATE Vietnamese_CI_AI LIKE N''%'' + @MaLop + N''%''';

    -- Định nghĩa tham số
    SET @ParamDef = N'@MaSV NVARCHAR(10),
                     @HoTen NVARCHAR(50),
                     @GioiTinh BIT,
                     @DiaChi NVARCHAR(100),
                     @MaLop NVARCHAR(10)';

    -- Thực thi truy vấn động
    EXEC sp_executesql 
        @SqlStr, 
        @ParamDef,
        @MaSV = @MaSV,
        @HoTen = @HoTen,
        @GioiTinh = @GioiTinh,
        @DiaChi = @DiaChi,
        @MaLop = @MaLop;
END;
GO

SELECT 
    SV.MaSV AS [Mã SV],
    (SV.HoSV + N' ' + SV.TenSV) AS [Họ tên],
    CASE SV.GioiTinh WHEN 1 THEN N'Nam' ELSE N'Nữ' END AS [Giới tính],
    FORMAT(SV.NgaySinh, 'dd/MM/yyyy') AS [Ngày sinh],
    SV.AnhSV AS [Ảnh sinh viên],
    SV.DiaChi AS [Địa chỉ],
    SV.MaLop AS [Mã lớp],
    L.TenLop AS [Tên lớp]
FROM SinhVien SV
LEFT JOIN Lop L ON SV.MaLop = L.MaLop;
GO

