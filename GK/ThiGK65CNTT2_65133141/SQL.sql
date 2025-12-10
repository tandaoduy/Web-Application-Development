
-- Tạo cơ sở dữ liệu
CREATE DATABASE ThiGK65CNTT2_65133141;
GO

USE ThiGK65CNTT2_65133141;
GO

-- ===============================================
-- Bảng TỔ QUẢN LÝ
-- ===============================================
CREATE TABLE ToQuanLy (
    MaTo NVARCHAR(10) PRIMARY KEY,
    TenTo NVARCHAR(100) NOT NULL
);
GO

-- ===============================================
-- Bảng CÔNG NHÂN
-- ===============================================
CREATE TABLE CongNhan (
    MaCN NVARCHAR(10) PRIMARY KEY,
    HoCN NVARCHAR(50) NOT NULL,
    TenCN NVARCHAR(50) NOT NULL,
    AnhDaiDien NVARCHAR(255),
    NgaySinh DATE,
    GioiTinh BIT DEFAULT(1),  -- 1: Nam, 0: Nữ
    SoDT NVARCHAR(15),
    DiaChi NVARCHAR(100),
    MaTo NVARCHAR(10) NOT NULL,
    FOREIGN KEY (MaTo) REFERENCES ToQuanLy(MaTo)
        ON UPDATE CASCADE
        ON DELETE CASCADE
);
GO

-- ===============================================
-- Thêm dữ liệu mẫu
-- ===============================================

-- Bảng TỔ QUẢN LÝ
INSERT INTO ToQuanLy (MaTo, TenTo)
VALUES 
('T01', N'Tổ Cơ Khí'),
('T02', N'Tổ Lắp Ráp'),
('T03', N'Tổ Điện');
GO

-- Bảng CÔNG NHÂN
INSERT INTO CongNhan (MaCN, HoCN, TenCN, AnhDaiDien, NgaySinh, GioiTinh, SoDT, DiaChi, MaTo)
VALUES
('CN01', N'Nguyễn Văn', N'An', N'anh1.png', '1999-05-10', 1, N'0912345678', N'Hà Nội', 'T01'),
('CN02', N'Trần Thị', N'Bích', N'anh2.png', '2000-07-22', 0, N'0988765432', N'Đà Nẵng', 'T02'),
('CN03', N'Lê Văn', N'Chiến', N'anh3.png', '1998-03-17', 1, N'0909090909', N'Hồ Chí Minh', 'T03');
GO

-- ===============================================
-- Thủ tục tìm kiếm Công nhân (tùy chọn nâng cao)
-- ===============================================
CREATE OR ALTER PROCEDURE CongNhan_TimKiem
    @MaCN NVARCHAR(10) = NULL,
    @HoTen NVARCHAR(100) = NULL,
    @GioiTinh BIT = NULL,
    @DiaChi NVARCHAR(100) = NULL,
    @MaTo NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Sql NVARCHAR(MAX);
    DECLARE @Params NVARCHAR(500);

    SET @Sql = N'
        SELECT 
            CN.MaCN,
            CN.HoCN,
            CN.TenCN,
            CN.NgaySinh,
            CASE CN.GioiTinh WHEN 1 THEN N''Nam'' ELSE N''Nữ'' END AS GioiTinh,
            CN.SoDT,
            CN.DiaChi,
            CN.AnhDaiDien,
            CN.MaTo,
            T.TenTo
        FROM CongNhan CN
        JOIN ToQuanLy T ON CN.MaTo = T.MaTo
        WHERE 1=1';

    IF @MaCN IS NOT NULL AND @MaCN <> N''
        SET @Sql += N' AND CN.MaCN LIKE N''%'' + @MaCN + N''%''';

    IF @HoTen IS NOT NULL AND @HoTen <> N''
        SET @Sql += N' AND (CN.HoCN + N'' '' + CN.TenCN) LIKE N''%'' + @HoTen + N''%''';

    IF @GioiTinh IS NOT NULL
        SET @Sql += N' AND CN.GioiTinh = @GioiTinh';

    IF @DiaChi IS NOT NULL AND @DiaChi <> N''
        SET @Sql += N' AND CN.DiaChi LIKE N''%'' + @DiaChi + N''%''';

    IF @MaTo IS NOT NULL AND @MaTo <> N''
        SET @Sql += N' AND CN.MaTo LIKE N''%'' + @MaTo + N''%''';

    SET @Params = N'@MaCN NVARCHAR(10), @HoTen NVARCHAR(100), @GioiTinh BIT, @DiaChi NVARCHAR(100), @MaTo NVARCHAR(10)';

    EXEC sp_executesql @Sql, @Params,
        @MaCN = @MaCN, 
        @HoTen = @HoTen, 
        @GioiTinh = @GioiTinh, 
        @DiaChi = @DiaChi, 
        @MaTo = @MaTo;
END;
GO

-- ===============================================
-- Kiểm tra dữ liệu
-- ===============================================
SELECT 
    CN.MaCN AS [Mã CN],
    (CN.HoCN + N' ' + CN.TenCN) AS [Họ tên],
    CASE CN.GioiTinh WHEN 1 THEN N'Nam' ELSE N'Nữ' END AS [Giới tính],
    FORMAT(CN.NgaySinh, 'dd/MM/yyyy') AS [Ngày sinh],
    CN.SoDT AS [SĐT],
    CN.DiaChi AS [Địa chỉ],
    CN.MaTo AS [Mã tổ],
    T.TenTo AS [Tên tổ]
FROM CongNhan CN
JOIN ToQuanLy T ON CN.MaTo = T.MaTo;
GO
