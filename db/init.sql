IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'banhang')
BEGIN
    CREATE DATABASE banhang;
END
GO

USE banhang;
GO

IF OBJECT_ID('danhmuc', 'U') IS NULL
BEGIN
    CREATE TABLE danhmuc (
        ma   VARCHAR(20)  NOT NULL PRIMARY KEY,
        ten  NVARCHAR(100) NOT NULL
    );

    INSERT INTO danhmuc (ma, ten) VALUES
    ('DM01', N'Điện thoại'),
    ('DM02', N'Laptop'),
    ('DM03', N'Phụ kiện');
END
GO

IF OBJECT_ID('sanpham', 'U') IS NULL
BEGIN
    CREATE TABLE sanpham (
        ma          VARCHAR(20)   NOT NULL PRIMARY KEY,
        ten         NVARCHAR(100) NOT NULL,
        gia         DECIMAL(18,2) NULL,
        danhmuc_ma  VARCHAR(20)   NULL,
        CONSTRAINT FK_sanpham_danhmuc
            FOREIGN KEY (danhmuc_ma) REFERENCES danhmuc(ma)
            ON DELETE SET NULL
            ON UPDATE CASCADE
    );

    INSERT INTO sanpham (ma, ten, gia, danhmuc_ma) VALUES
    ('SP01', N'iPhone 15 Pro Max',     34990000, 'DM01'),
    ('SP02', N'Samsung Galaxy S24',    22990000, 'DM01'),
    ('SP03', N'Xiaomi 14 Ultra',       19990000, 'DM01'),
    ('SP04', N'MacBook Pro M3',        49990000, 'DM02'),
    ('SP05', N'Dell XPS 15',           35990000, 'DM02'),
    ('SP06', N'Asus ROG Strix G16',    28990000, 'DM02'),
    ('SP07', N'Tai nghe AirPods Pro 2', 5990000, 'DM03'),
    ('SP08', N'Chuột Logitech MX3',     2490000, 'DM03'),
    ('SP09', N'Bàn phím cơ Keychron',   3290000, 'DM03'),
    ('SP10', N'Sạc dự phòng Anker',      890000, 'DM03');
END
GO