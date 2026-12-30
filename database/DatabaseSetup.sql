/*
=========================================================
 Project     : Product Management API
 Database    : ProductManagementDb
 Purpose     : Database creation and initial setup
=========================================================
*/

-- 1. Create Database
IF DB_ID('ProductManagementDb') IS NULL
BEGIN
    CREATE DATABASE ProductManagementDb;
END;
GO

-- 2. Select Database
USE ProductManagementDb;
GO

-- 3. Create Products Table
IF OBJECT_ID('dbo.Products', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        ProductId INT IDENTITY(1,1) PRIMARY KEY,

        ProductName NVARCHAR(100) NOT NULL,

        Description NVARCHAR(500) NULL,

        Price DECIMAL(18,2) NOT NULL,

        StockQuantity INT NOT NULL,

        CreatedDate DATETIMEOFFSET(0) NOT NULL
            CONSTRAINT DF_Products_CreatedDate
            DEFAULT
            (
                SYSUTCDATETIME()
                AT TIME ZONE 'UTC'
                AT TIME ZONE 'India Standard Time'
            ),

        CONSTRAINT CK_Products_Price
            CHECK (Price >= 0),

        CONSTRAINT CK_Products_StockQuantity
            CHECK (StockQuantity >= 0)
    );
END;
GO

-- 4. Insert Sample Products
IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    INSERT INTO dbo.Products
        (ProductName, Description, Price, StockQuantity)
    VALUES
        ('Laptop', 'Dell Laptop with 16GB RAM', 55000.00, 10),
        ('Keyboard', 'Mechanical Keyboard', 1500.50, 25),
        ('Mouse', 'Wireless Mouse', 799.99, 50);
END;
GO

-- 5. Verify Database Records
SELECT
    ProductId,
    ProductName,
    Description,
    Price,
    StockQuantity,
    CreatedDate
FROM dbo.Products
ORDER BY ProductId;
GO