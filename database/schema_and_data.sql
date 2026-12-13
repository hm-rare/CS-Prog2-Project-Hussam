/* =====================================================================
   Project  : Store Inventory Management System (نظام إدارة مخزون متجر)
   Course   : Computer Programming 2 (C#.NET) - 803325-3
   Database : ProjectDB  (Microsoft SQL Server)
   ---------------------------------------------------------------------
   This script:
     1) Drops ProjectDB if it already exists (so it can be re-run safely)
     2) Creates ProjectDB and two related tables (Categories 1 ---< Products)
     3) Adds PK / FK / UNIQUE / CHECK / DEFAULT constraints
     4) Inserts sample data
     5) Runs test queries (SELECT + JOIN + GROUP BY)
   Run it in SSMS: open file -> Execute (F5)
   ===================================================================== */

USE master;
GO

-- 1) Drop the database if it exists (makes the script re-runnable)
IF DB_ID(N'ProjectDB') IS NOT NULL
BEGIN
    ALTER DATABASE ProjectDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ProjectDB;
END
GO

-- 2) Create the database
CREATE DATABASE ProjectDB;
GO

USE ProjectDB;
GO

/* ---------------------------------------------------------------------
   Table 1 : Categories  (Parent table)
   PK      : CategoryID
   --------------------------------------------------------------------- */
CREATE TABLE Categories
(
    CategoryID    INT            IDENTITY(1,1) NOT NULL,
    CategoryName  NVARCHAR(100)  NOT NULL,
    Description   NVARCHAR(250)  NULL,

    CONSTRAINT PK_Categories       PRIMARY KEY (CategoryID),
    CONSTRAINT UQ_Categories_Name  UNIQUE (CategoryName)
);
GO

/* ---------------------------------------------------------------------
   Table 2 : Products  (Child table)
   PK      : ProductID
   FK      : CategoryID  -> Categories(CategoryID)
   Relationship: One Category has Many Products (1 : N)
   --------------------------------------------------------------------- */
CREATE TABLE Products
(
    ProductID    INT            IDENTITY(1,1) NOT NULL,
    ProductName  NVARCHAR(150)  NOT NULL,
    Price        DECIMAL(10,2)  NOT NULL,
    Quantity     INT            NOT NULL,
    CategoryID   INT            NOT NULL,
    CreatedAt    DATETIME       NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT (GETDATE()),

    CONSTRAINT PK_Products            PRIMARY KEY (ProductID),
    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryID)
                                      REFERENCES Categories (CategoryID),
    CONSTRAINT CK_Products_Price      CHECK (Price >= 0),
    CONSTRAINT CK_Products_Quantity   CHECK (Quantity >= 0)
);
GO

-- Index on the foreign key to speed up JOIN and filtering by category
CREATE INDEX IX_Products_CategoryID ON Products (CategoryID);
GO

/* ---------------------------------------------------------------------
   3) Sample data
   --------------------------------------------------------------------- */
INSERT INTO Categories (CategoryName, Description) VALUES
    (N'Electronics',     N'Laptops, monitors, tablets and other devices'),
    (N'Accessories',     N'Mice, keyboards, cables and chargers'),
    (N'Networking',      N'Routers, switches and network cables'),
    (N'Office Supplies', N'Printers, paper and office equipment'),
    (N'Storage',         N'Hard drives, SSDs and flash memory');
GO

INSERT INTO Products (ProductName, Price, Quantity, CategoryID) VALUES
    (N'Laptop Dell Inspiron 15',     3500.00, 10, 1),
    (N'Monitor Samsung 27 inch',     1150.00,  7, 1),
    (N'Tablet Samsung Galaxy Tab',   1899.00,  4, 1),
    (N'Wireless Mouse Logitech',       85.00, 25, 2),
    (N'Mechanical Keyboard',          249.00, 12, 2),
    (N'USB-C Charger 65W',            120.00,  3, 2),
    (N'HDMI Cable 2m',                 35.00, 40, 2),
    (N'WiFi 6 Router TP-Link',        399.00,  6, 3),
    (N'Network Switch 8-Port',        189.00,  0, 3),
    (N'Ethernet Cable Cat6 10m',       45.00, 30, 3),
    (N'Laser Printer HP',             899.00,  2, 4),
    (N'A4 Paper Box (5 Reams)',        95.00, 50, 4),
    (N'SSD Samsung 1TB',              429.00, 15, 5),
    (N'External HDD 2TB',             329.00,  8, 5),
    (N'USB Flash Drive 64GB',          39.00, 60, 5);
GO

/* ---------------------------------------------------------------------
   4) Test queries
   --------------------------------------------------------------------- */

-- All products with their category name (INNER JOIN on PK/FK)
SELECT  p.ProductID, p.ProductName, p.Price, p.Quantity,
        c.CategoryName, (p.Price * p.Quantity) AS TotalValue
FROM    Products   AS p
INNER JOIN Categories AS c ON p.CategoryID = c.CategoryID
ORDER BY p.ProductID;

-- Number of products and stock value per category
SELECT  c.CategoryName,
        COUNT(p.ProductID)                  AS ProductCount,
        ISNULL(SUM(p.Price * p.Quantity),0) AS StockValue
FROM    Categories AS c
LEFT JOIN Products AS p ON p.CategoryID = c.CategoryID
GROUP BY c.CategoryName
ORDER BY StockValue DESC;
GO
