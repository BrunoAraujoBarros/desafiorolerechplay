SET NOCOUNT ON;

IF DB_ID(N'IncidentChallenge') IS NULL
BEGIN
    CREATE DATABASE IncidentChallenge;
END;
GO

USE IncidentChallenge;
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customers
    (
        Id int NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
        Name nvarchar(150) NOT NULL,
        Email nvarchar(200) NOT NULL,
        CreatedAt datetime2 NOT NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        Id bigint NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
        CustomerId int NOT NULL,
        Status int NOT NULL,
        Total decimal(18,2) NOT NULL,
        CreatedAt datetime2 NOT NULL,
        CONSTRAINT FK_Orders_Customers
            FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(Id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Customers)
BEGIN
    ;WITH Numbers AS
    (
        SELECT TOP (10000)
            ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS Number
        FROM sys.all_objects AS a
        CROSS JOIN sys.all_objects AS b
    )
    INSERT dbo.Customers (Id, Name, Email, CreatedAt)
    SELECT
        Number,
        CONCAT(N'Cliente ', FORMAT(Number, '00000')),
        CONCAT(N'cliente', Number, N'@challenge.local'),
        DATEADD(day, -(Number % 1500), SYSUTCDATETIME())
    FROM Numbers;
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Orders)
BEGIN
    ;WITH Numbers AS
    (
        SELECT TOP (500000)
            ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS Number
        FROM sys.all_objects AS a
        CROSS JOIN sys.all_objects AS b
    )
    INSERT dbo.Orders (Id, CustomerId, Status, Total, CreatedAt)
    SELECT
        Number,
        ((Number - 1) % 10000) + 1,
        Number % 5,
        CAST(25 + ((Number * 37) % 45000) / 100.0 AS decimal(18,2)),
        DATEADD(second, -Number, SYSUTCDATETIME())
    FROM Numbers;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.Orders')
      AND name = N'IX_Orders_CustomerId_Search'
)
BEGIN
    CREATE INDEX IX_Orders_CustomerId_Search
        ON dbo.Orders(CustomerId, CreatedAt DESC)
        INCLUDE (Status, Total);
END;
GO

SELECT
    (SELECT COUNT_BIG(*) FROM dbo.Customers) AS Customers,
    (SELECT COUNT_BIG(*) FROM dbo.Orders) AS Orders;
GO

