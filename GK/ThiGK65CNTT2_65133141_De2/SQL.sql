
CREATE DATABASE Thi_65133141_De2;
GO

USE Thi_65133141_De2;
GO

CREATE TABLE LoaiTinTuc (
    MaLTT NVARCHAR(10) PRIMARY KEY,
    TenLTT NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE TinTuc (
    MaTT NVARCHAR(10) PRIMARY KEY,
    TieuDe NVARCHAR(200) NOT NULL,
    NgonNgu BIT NOT NULL,                -- True: Tiếng Việt, False: Tiếng Anh
    NguoiDang NVARCHAR(100) NOT NULL,
    NgayDang DATE NOT NULL,
    AnhDaiDien NVARCHAR(255),
    MaLTT NVARCHAR(10) NOT NULL,
    GhiChu NVARCHAR(255),
    FOREIGN KEY (MaLTT) REFERENCES LoaiTinTuc(MaLTT)
        ON UPDATE CASCADE
        ON DELETE CASCADE
);
GO


INSERT INTO LoaiTinTuc (MaLTT, TenLTT)
VALUES
('LTT01', N'Tin Công Nghệ'),
('LTT02', N'Tin Đời Sống - Chính Trị'),
('LTT03', N'Tin Thể Thao - Giải Trí');
GO

-- Bảng TIN TỨC
INSERT INTO TinTuc (MaTT, TieuDe, NgonNgu, NguoiDang, NgayDang, AnhDaiDien, MaLTT, GhiChu)
VALUES
('TT01', N'Ra mắt AI mới của OpenAI', 1, N'Nguyễn Đình Hưng', '2025-10-30', N'ai.jpg', 'LTT01', N'Tin tức nổi bật về công nghệ'),
('TT02', N'Bộ GD công bố kỳ thi THPT 2025', 1, N'Trần Thị Nhi', '2025-10-25', N'gd.jpg', 'LTT02', N'Thông tin mới nhất về giáo dục'),
('TT03', N'Phim Marvel mới ra mắt', 0, N'Lê Văn Thịnh', '2025-10-20', N'marvel.jpg', 'LTT03', N'Tin quốc tế bằng tiếng Anh');
GO

-- ===============================================
-- Thủ tục tìm kiếm Tin tức (nâng cao)
-- ===============================================
CREATE OR ALTER PROCEDURE TinTuc_TimKiem
    @MaTT NVARCHAR(10) = NULL,
    @TieuDe NVARCHAR(200) = NULL,
    @NgonNgu BIT = NULL,
    @NguoiDang NVARCHAR(100) = NULL,
    @MaLTT NVARCHAR(10) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Sql NVARCHAR(MAX);
    DECLARE @Params NVARCHAR(500);

    SET @Sql = N'
        SELECT 
            TT.MaTT,
            TT.TieuDe,
            CASE TT.NgonNgu WHEN 1 THEN N''Tiếng Việt'' ELSE N''Tiếng Anh'' END AS NgonNgu,
            TT.NguoiDang,
            FORMAT(TT.NgayDang, ''dd/MM/yyyy'') AS NgayDang,
            TT.AnhDaiDien,
            LTT.TenLTT,
            TT.GhiChu
        FROM TinTuc TT
        JOIN LoaiTinTuc LTT ON TT.MaLTT = LTT.MaLTT
        WHERE 1=1';

    IF @MaTT IS NOT NULL AND @MaTT <> N''
        SET @Sql += N' AND TT.MaTT LIKE N''%'' + @MaTT + N''%''';

    IF @TieuDe IS NOT NULL AND @TieuDe <> N''
        SET @Sql += N' AND TT.TieuDe LIKE N''%'' + @TieuDe + N''%''';

    IF @NgonNgu IS NOT NULL
        SET @Sql += N' AND TT.NgonNgu = @NgonNgu';

    IF @NguoiDang IS NOT NULL AND @NguoiDang <> N''
        SET @Sql += N' AND TT.NguoiDang LIKE N''%'' + @NguoiDang + N''%''';

    IF @MaLTT IS NOT NULL AND @MaLTT <> N''
        SET @Sql += N' AND TT.MaLTT = @MaLTT';

    SET @Params = N'@MaTT NVARCHAR(10), @TieuDe NVARCHAR(200), @NgonNgu BIT, @NguoiDang NVARCHAR(100), @MaLTT NVARCHAR(10)';

    EXEC sp_executesql @Sql, @Params,
        @MaTT = @MaTT,
        @TieuDe = @TieuDe,
        @NgonNgu = @NgonNgu,
        @NguoiDang = @NguoiDang,
        @MaLTT = @MaLTT;
END;
GO


SELECT 
    TT.MaTT AS [Mã TT],
    TT.TieuDe AS [Tiêu đề],
    CASE TT.NgonNgu WHEN 1 THEN N'Tiếng Việt' ELSE N'Tiếng Anh' END AS [Ngôn ngữ],
    TT.NguoiDang AS [Người đăng],
    FORMAT(TT.NgayDang, 'dd/MM/yyyy') AS [Ngày đăng],
    TT.AnhDaiDien AS [Ảnh đại diện],
    LTT.TenLTT AS [Loại tin tức],
    TT.GhiChu AS [Ghi chú]
FROM TinTuc TT
JOIN LoaiTinTuc LTT ON TT.MaLTT = LTT.MaLTT;
GO
