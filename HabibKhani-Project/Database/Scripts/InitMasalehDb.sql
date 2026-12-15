-- =====================================================================
-- سامانه فروش، مدیریت و برآورد مصالح ساختمانی حبیب‌خانی (MasalehDb)
-- اسکریپت معادل مدل EF Core 9 برای SQL Server (اختیاری - جهت اجرا در SSMS)
-- توجه: هنگام اجرای پروژه Api، دیتابیس و داده‌های اولیه به صورت خودکار
-- توسط DbInitializer.InitializeAsync ساخته می‌شوند.
-- =====================================================================

IF DB_ID(N'MasalehDb') IS NULL
BEGIN
    CREATE DATABASE [MasalehDb];
END
GO

USE [MasalehDb];
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id]             INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [FullName]       NVARCHAR(150)     NOT NULL,
        [Email]          NVARCHAR(150)     NOT NULL,
        [PhoneNumber]    NVARCHAR(20)      NOT NULL,
        [PasswordHash]   NVARCHAR(256)     NOT NULL,
        [Role]           NVARCHAR(20)      NOT NULL,
        [DefaultAddress] NVARCHAR(500)     NULL,
        [IsActive]       BIT               NOT NULL CONSTRAINT [DF_Users_IsActive] DEFAULT (1),
        [CreatedAt]      DATETIME2(7)      NOT NULL
    );
    CREATE UNIQUE INDEX [IX_Users_Email] ON [dbo].[Users] ([Email]);
END
GO

IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Categories] (
        [Id]           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Name]         NVARCHAR(100)     NOT NULL,
        [Slug]         NVARCHAR(120)     NOT NULL,
        [Description]  NVARCHAR(500)     NULL,
        [IconName]     NVARCHAR(50)      NOT NULL CONSTRAINT [DF_Categories_IconName] DEFAULT (N'box'),
        [DisplayOrder] INT               NOT NULL CONSTRAINT [DF_Categories_DisplayOrder] DEFAULT (0),
        [IsActive]     BIT               NOT NULL CONSTRAINT [DF_Categories_IsActive] DEFAULT (1)
    );
    CREATE UNIQUE INDEX [IX_Categories_Name] ON [dbo].[Categories] ([Name]);
    CREATE UNIQUE INDEX [IX_Categories_Slug] ON [dbo].[Categories] ([Slug]);
END
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Products] (
        [Id]               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [CategoryId]       INT               NOT NULL,
        [Sku]              NVARCHAR(50)      NOT NULL,
        [Name]             NVARCHAR(200)     NOT NULL,
        [Brand]            NVARCHAR(100)     NOT NULL,
        [Unit]             NVARCHAR(60)      NOT NULL,
        [Price]            DECIMAL(18, 2)    NOT NULL,
        [StockQuantity]    INT               NOT NULL,
        [MinStockAlert]    INT               NOT NULL CONSTRAINT [DF_Products_MinStockAlert] DEFAULT (10),
        [WeightKg]         DECIMAL(10, 2)    NULL,
        [ShortDescription] NVARCHAR(400)     NOT NULL,
        [Description]      NVARCHAR(MAX)     NULL,
        [ImageUrl]         NVARCHAR(300)     NULL,
        [IsFeatured]       BIT               NOT NULL CONSTRAINT [DF_Products_IsFeatured] DEFAULT (0),
        [IsActive]         BIT               NOT NULL CONSTRAINT [DF_Products_IsActive] DEFAULT (1),
        [CreatedAt]        DATETIME2(7)      NOT NULL,
        [UpdatedAt]        DATETIME2(7)      NOT NULL,
        CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[Categories]([Id]) ON DELETE NO ACTION
    );
    CREATE UNIQUE INDEX [IX_Products_Sku] ON [dbo].[Products] ([Sku]);
    CREATE INDEX [IX_Products_CategoryId_IsActive] ON [dbo].[Products] ([CategoryId], [IsActive]);
END
GO

IF OBJECT_ID(N'dbo.ProductSpecifications', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ProductSpecifications] (
        [Id]           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [ProductId]    INT               NOT NULL,
        [Name]         NVARCHAR(100)     NOT NULL,
        [Value]        NVARCHAR(200)     NOT NULL,
        [Unit]         NVARCHAR(40)      NULL,
        [DisplayOrder] INT               NOT NULL CONSTRAINT [DF_ProductSpecifications_DisplayOrder] DEFAULT (0),
        CONSTRAINT [FK_ProductSpecifications_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_ProductSpecifications_ProductId] ON [dbo].[ProductSpecifications] ([ProductId]);
END
GO

IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Orders] (
        [Id]              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [OrderNumber]     NVARCHAR(30)      NOT NULL,
        [UserId]          INT               NOT NULL,
        [Status]          NVARCHAR(30)      NOT NULL,
        [PaymentMethod]   NVARCHAR(30)      NOT NULL,
        [SubTotal]        DECIMAL(18, 2)    NOT NULL,
        [ShippingCost]    DECIMAL(18, 2)    NOT NULL,
        [TotalAmount]     DECIMAL(18, 2)    NOT NULL,
        [ReceiverName]    NVARCHAR(150)     NOT NULL,
        [ReceiverPhone]   NVARCHAR(20)      NOT NULL,
        [Province]        NVARCHAR(80)      NOT NULL,
        [City]            NVARCHAR(80)      NOT NULL,
        [ShippingAddress] NVARCHAR(500)     NOT NULL,
        [PostalCode]      NVARCHAR(20)      NULL,
        [CustomerNote]    NVARCHAR(500)     NULL,
        [AdminNote]       NVARCHAR(500)     NULL,
        [CreatedAt]       DATETIME2(7)      NOT NULL,
        [UpdatedAt]       DATETIME2(7)      NOT NULL,
        CONSTRAINT [FK_Orders_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id]) ON DELETE NO ACTION
    );
    CREATE UNIQUE INDEX [IX_Orders_OrderNumber] ON [dbo].[Orders] ([OrderNumber]);
    CREATE INDEX [IX_Orders_UserId_CreatedAt] ON [dbo].[Orders] ([UserId], [CreatedAt]);
END
GO

IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[OrderItems] (
        [Id]          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [OrderId]     INT               NOT NULL,
        [ProductId]   INT               NOT NULL,
        [ProductName] NVARCHAR(200)     NOT NULL,
        [ProductSku]  NVARCHAR(50)      NOT NULL,
        [Unit]        NVARCHAR(60)      NOT NULL,
        [UnitPrice]   DECIMAL(18, 2)    NOT NULL,
        [Quantity]    INT               NOT NULL,
        [LineTotal]   DECIMAL(18, 2)    NOT NULL,
        CONSTRAINT [FK_OrderItems_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders]([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_OrderItems_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([Id]) ON DELETE NO ACTION
    );
    CREATE INDEX [IX_OrderItems_OrderId] ON [dbo].[OrderItems] ([OrderId]);
    CREATE INDEX [IX_OrderItems_ProductId] ON [dbo].[OrderItems] ([ProductId]);
END
GO

IF OBJECT_ID(N'dbo.EstimationFormulas', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[EstimationFormulas] (
        [Id]                  INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [OperationCode]       NVARCHAR(50)      NOT NULL,
        [OperationTitle]      NVARCHAR(150)     NOT NULL,
        [VariantKey]          NVARCHAR(50)      NOT NULL,
        [VariantLabel]        NVARCHAR(100)     NOT NULL,
        [MaterialName]        NVARCHAR(150)     NOT NULL,
        [Unit]                NVARCHAR(60)      NOT NULL,
        [QuantityPerUnit]     DECIMAL(14, 4)    NOT NULL,
        [BaseInputUnit]       NVARCHAR(40)      NOT NULL,
        [ScalesWithThickness] BIT               NOT NULL,
        [DefaultWastePercent] DECIMAL(5, 2)     NOT NULL,
        [ProductId]           INT               NULL,
        [Notes]               NVARCHAR(300)     NULL,
        [IsActive]            BIT               NOT NULL CONSTRAINT [DF_EstimationFormulas_IsActive] DEFAULT (1),
        CONSTRAINT [FK_EstimationFormulas_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products]([Id]) ON DELETE SET NULL
    );
    CREATE INDEX [IX_EstimationFormulas_OperationCode_VariantKey] ON [dbo].[EstimationFormulas] ([OperationCode], [VariantKey]);
END
GO

IF OBJECT_ID(N'dbo.EstimationRecords', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[EstimationRecords] (
        [Id]                 INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [UserId]             INT               NOT NULL,
        [ProjectTitle]       NVARCHAR(200)     NOT NULL,
        [OperationCode]      NVARCHAR(50)      NOT NULL,
        [OperationTitle]     NVARCHAR(150)     NOT NULL,
        [VariantLabel]       NVARCHAR(100)     NOT NULL,
        [AreaOrVolume]       DECIMAL(12, 2)    NOT NULL,
        [InputUnit]          NVARCHAR(40)      NOT NULL,
        [ThicknessCm]        DECIMAL(8, 2)     NULL,
        [WastePercent]       DECIMAL(5, 2)     NOT NULL,
        [EstimatedTotalCost] DECIMAL(18, 2)    NOT NULL,
        [ResultJson]         NVARCHAR(MAX)     NOT NULL,
        [CreatedAt]          DATETIME2(7)      NOT NULL,
        CONSTRAINT [FK_EstimationRecords_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users]([Id]) ON DELETE CASCADE
    );
    CREATE INDEX [IX_EstimationRecords_UserId_CreatedAt] ON [dbo].[EstimationRecords] ([UserId], [CreatedAt]);
END
GO
