CREATE DATABASE ThiGK2025_64130660;
GO

USE ThiGK2025_64130660;
GO

CREATE TABLE Tinh (
    MaTinh NVARCHAR(10) PRIMARY KEY,
    TenTinh NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE ThanhVien (
    MaTV NVARCHAR(10) PRIMARY KEY,
    HoTV NVARCHAR(50) NOT NULL,
    TenTV NVARCHAR(50) NOT NULL,
    AnhDaiDien NVARCHAR(255),
    NgaySinh DATE,
    GioiTinh BIT DEFAULT(1),  -- 1: Nam, 0: Nữ
    Email NVARCHAR(100),
    DiaChi NVARCHAR(200),
    MaTinh NVARCHAR(10) NOT NULL,
    FOREIGN KEY (MaTinh) REFERENCES Tinh(MaTinh)
        ON UPDATE CASCADE
        ON DELETE CASCADE
);
GO



INSERT INTO Tinh (MaTinh, TenTinh)
VALUES
('T01', N'Hà Nội'),
('T02', N'Đà Nẵng'),
('T03', N'Hồ Chí Minh'),
('T04', N'Khánh Hòa'),
('T05', N'Bắc Ninh'),
('T06', N'Cần Thơ'),
('T07', N'Gia Lai');
GO

-- Bảng THÀNH VIÊN
INSERT INTO ThanhVien (MaTV, HoTV, TenTV, AnhDaiDien, NgaySinh, GioiTinh, Email, DiaChi, MaTinh)
VALUES
('TV01', N'Nguyễn Văn Nam', N'Minh', N'anh1.png', '2000-01-15', 1, N'minhnvn@gmail.com', N'Ba Đình, Hà Nội', 'T01'),
('TV02', N'Trần Thị Bích', N'Ngọc', N'anh2.png', '2001-05-22', 0, N'ngocthb@gmail.com', N'Hải Châu, Đà Nẵng', 'T02'),
('TV03', N'Lê Văn Nguyên', N'Vũ', N'anh3.png', '1999-12-09', 1, N'vulvn@gmail.com', N'Quận 1, TP.HCM', 'T03');
GO

-- ===============================================
-- Thủ tục tìm kiếm THÀNH VIÊN (tùy chọn nâng cao)
-- ===============================================
CREATE OR ALTER PROCEDURE ThanhVien_TimKiem
    @MaTV NVARCHAR(10) = NULL,
    @HoTen NVARCHAR(100) = NULL,
    @GioiTinh BIT = NULL,
    @DiaChi NVARCHAR(200) = NULL,
    @MaTinh NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Sql NVARCHAR(MAX);
    DECLARE @Params NVARCHAR(500);

    SET @Sql = N'
        SELECT 
            TV.MaTV,
            TV.HoTV,
            TV.TenTV,
            TV.NgaySinh,
            CASE TV.GioiTinh WHEN 1 THEN N''Nam'' ELSE N''Nữ'' END AS GioiTinh,
            TV.Email,
            TV.DiaChi,
            TV.AnhDaiDien,
            TV.MaTinh,
            T.TenTinh
        FROM ThanhVien TV
        JOIN Tinh T ON TV.MaTinh = T.MaTinh
        WHERE 1=1';

    IF @MaTV IS NOT NULL AND @MaTV <> N''
        SET @Sql += N' AND TV.MaTV LIKE N''%'' + @MaTV + N''%''';

    IF @HoTen IS NOT NULL AND @HoTen <> N''
        SET @Sql += N' AND (TV.HoTV + N'' '' + TV.TenTV) LIKE N''%'' + @HoTen + N''%''';

    IF @GioiTinh IS NOT NULL
        SET @Sql += N' AND TV.GioiTinh = @GioiTinh';

    IF @DiaChi IS NOT NULL AND @DiaChi <> N''
        SET @Sql += N' AND TV.DiaChi LIKE N''%'' + @DiaChi + N''%''';

    IF @MaTinh IS NOT NULL AND @MaTinh <> N''
        SET @Sql += N' AND TV.MaTinh LIKE N''%'' + @MaTinh + N''%''';

    SET @Params = N'@MaTV NVARCHAR(10), @HoTen NVARCHAR(100), @GioiTinh BIT, @DiaChi NVARCHAR(200), @MaTinh NVARCHAR(10)';

    EXEC sp_executesql @Sql, @Params,
        @MaTV = @MaTV, 
        @HoTen = @HoTen, 
        @GioiTinh = @GioiTinh, 
        @DiaChi = @DiaChi, 
        @MaTinh = @MaTinh;
END;
GO

-- ===============================================
-- Kiểm tra dữ liệu
-- ===============================================
SELECT 
    TV.MaTV AS [Mã TV],
    (TV.HoTV + N' ' + TV.TenTV) AS [Họ tên],
    CASE TV.GioiTinh WHEN 1 THEN N'Nam' ELSE N'Nữ' END AS [Giới tính],
    FORMAT(TV.NgaySinh, 'dd/MM/yyyy') AS [Ngày sinh],
    TV.Email AS [Email],
    TV.DiaChi AS [Địa chỉ],
    TV.MaTinh AS [Mã tỉnh],
    T.TenTinh AS [Tên tỉnh]
FROM ThanhVien TV
JOIN Tinh T ON TV.MaTinh = T.MaTinh;
GO
