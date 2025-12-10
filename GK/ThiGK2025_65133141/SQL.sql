
CREATE DATABASE ThiGK2025_65133141;
GO

USE ThiGK2025_65133141;
GO

CREATE TABLE BoMon (
    MaBM NVARCHAR(10) PRIMARY KEY,
    TenBM NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE GiangVien (
    MaGV NVARCHAR(10) PRIMARY KEY,
    HoGV NVARCHAR(50) NOT NULL,
    TenGV NVARCHAR(50) NOT NULL,
    NgaySinh DATE,
    GioiTinh BIT DEFAULT(1),  -- 1: Nam, 0: Nữ
    Email NVARCHAR(100),
    AnhGV NVARCHAR(255),
    MaBM NVARCHAR(10) NOT NULL,
    FOREIGN KEY (MaBM) REFERENCES BoMon(MaBM)
        ON UPDATE CASCADE
        ON DELETE CASCADE
);
GO

-- Bảng BỘ MÔN
INSERT INTO BoMon (MaBM, TenBM)
VALUES 
('BM01', N'Công nghệ phần mềm'),
('BM02', N'Hệ thống thông tin'),
('BM03', N'Truyền Thông và Mạng máy tính'),
('BM04', N'Toán');
GO

-- Bảng GIẢNG VIÊN
INSERT INTO GiangVien (MaGV, HoGV, TenGV, NgaySinh, GioiTinh, Email, AnhGV, MaBM)
VALUES
('GV01', N'Nguyễn Thị Hương', N'Lý', '1986-05-12', 0, N'lynth@ntu.edu.vn', N'anh1.png', 'BM02'),
('GV02', N'Lê Thị Bích', N'Hằng', '1979-07-25', 0, N'hangltb@ntu.edu.vn', N'anh2.png', 'BM01'),
('GV03', N'Phạm Văn', N'Nam', '1976-03-18', 1, N'nampv@ntu.edu.vn', N'anh3.png', 'BM03');
GO

-- ===============================================
-- Thủ tục tìm kiếm GIẢNG VIÊN (tùy chọn nâng cao)
-- ===============================================
CREATE OR ALTER PROCEDURE GiangVien_TimKiem
    @MaGV NVARCHAR(10) = NULL,
    @HoTen NVARCHAR(100) = NULL,
    @GioiTinh BIT = NULL,
    @Email NVARCHAR(100) = NULL,
    @MaBM NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Sql NVARCHAR(MAX);
    DECLARE @Params NVARCHAR(500);

    SET @Sql = N'
        SELECT 
            GV.MaGV,
            GV.HoGV,
            GV.TenGV,
            GV.NgaySinh,
            CASE GV.GioiTinh WHEN 1 THEN N''Nam'' ELSE N''Nữ'' END AS GioiTinh,
            GV.Email,
            GV.AnhGV,
            GV.MaBM,
            BM.TenBM
        FROM GiangVien GV
        JOIN BoMon BM ON GV.MaBM = BM.MaBM
        WHERE 1=1';

    IF @MaGV IS NOT NULL AND @MaGV <> N''
        SET @Sql += N' AND GV.MaGV LIKE N''%'' + @MaGV + N''%''';

    IF @HoTen IS NOT NULL AND @HoTen <> N''
        SET @Sql += N' AND (GV.HoGV + N'' '' + GV.TenGV) LIKE N''%'' + @HoTen + N''%''';

    IF @GioiTinh IS NOT NULL
        SET @Sql += N' AND GV.GioiTinh = @GioiTinh';

    IF @Email IS NOT NULL AND @Email <> N''
        SET @Sql += N' AND GV.Email LIKE N''%'' + @Email + N''%''';

    IF @MaBM IS NOT NULL AND @MaBM <> N''
        SET @Sql += N' AND GV.MaBM LIKE N''%'' + @MaBM + N''%''';

    SET @Params = N'@MaGV NVARCHAR(10), @HoTen NVARCHAR(100), @GioiTinh BIT, @Email NVARCHAR(100), @MaBM NVARCHAR(10)';

    EXEC sp_executesql @Sql, @Params,
        @MaGV = @MaGV, 
        @HoTen = @HoTen, 
        @GioiTinh = @GioiTinh, 
        @Email = @Email, 
        @MaBM = @MaBM;
END;
GO

-- ===============================================
-- Kiểm tra dữ liệu
-- ===============================================
SELECT 
    GV.MaGV AS [Mã GV],
    (GV.HoGV + N' ' + GV.TenGV) AS [Họ tên],
    CASE GV.GioiTinh WHEN 1 THEN N'Nam' ELSE N'Nữ' END AS [Giới tính],
    FORMAT(GV.NgaySinh, 'dd/MM/yyyy') AS [Ngày sinh],
    GV.Email AS [Email],
    GV.AnhGV AS [Ảnh đại diện],
    GV.MaBM AS [Mã bộ môn],
    BM.TenBM AS [Tên bộ môn]
FROM GiangVien GV
JOIN BoMon BM ON GV.MaBM = BM.MaBM;
GO
