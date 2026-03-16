-- =============================================
-- 仓储管理系统数据库创建脚本
-- 数据库名: WarehouseDB
-- 服务器: 127.0.0.1
-- 用户: sa / sql2019
-- =============================================

USE master;
GO

-- 创建数据库
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'WarehouseDB')
    DROP DATABASE [WarehouseDB];
GO

CREATE DATABASE [WarehouseDB]
ON PRIMARY 
(
    NAME = N'WarehouseDB',
    FILENAME = N'D:\Data\WarehouseDB.mdf',
    SIZE = 10MB,
    MAXSIZE = UNLIMITED,
    FILEGROWTH = 10%
)
LOG ON 
(
    NAME = N'WarehouseDB_log',
    FILENAME = N'D:\Data\WarehouseDB_log.ldf',
    SIZE = 5MB,
    MAXSIZE = UNLIMITED,
    FILEGROWTH = 10%
);
GO

USE [WarehouseDB];
GO

-- =============================================
-- 1. 用户与权限相关表
-- =============================================

-- 商品分类表
CREATE TABLE [dbo].[ProductCategories] (
    [CategoryId]      INT            IDENTITY(1,1) NOT NULL,
    [CategoryCode]    NVARCHAR(50)   NOT NULL,
    [CategoryName]    NVARCHAR(100)  NOT NULL,
    [ParentId]        INT            NULL,
    [Description]     NVARCHAR(200)  NULL,
    [SortOrder]       INT            NOT NULL DEFAULT 0,
    [IsActive]        BIT            NOT NULL DEFAULT 1,
    CONSTRAINT [PK_ProductCategories] PRIMARY KEY CLUSTERED ([CategoryId] ASC)
);
GO

-- 角色表
CREATE TABLE [dbo].[Roles] (
    [RoleId]           INT           IDENTITY(1,1) NOT NULL,
    [RoleName]         NVARCHAR(50)  NOT NULL,
    [Description]      NVARCHAR(200) NULL,
    [PermissionLevel]  INT           NOT NULL DEFAULT 0,
    [IsActive]         BIT           NOT NULL DEFAULT 1,
    [CreateTime]       DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_Roles] PRIMARY KEY CLUSTERED ([RoleId] ASC)
);
GO

-- 权限表
CREATE TABLE [dbo].[Permissions] (
    [PermissionId]     INT           IDENTITY(1,1) NOT NULL,
    [PermissionName]   NVARCHAR(50)  NOT NULL,
    [PermissionCode]   NVARCHAR(100) NULL,
    [Description]      NVARCHAR(200) NULL,
    [ModuleName]       NVARCHAR(50)  NULL,
    CONSTRAINT [PK_Permissions] PRIMARY KEY CLUSTERED ([PermissionId] ASC)
);
GO

-- 用户表
CREATE TABLE [dbo].[Users] (
    [UserId]           INT           IDENTITY(1,1) NOT NULL,
    [Username]         NVARCHAR(50)  NOT NULL,
    [Password]         NVARCHAR(100) NOT NULL,
    [RealName]         NVARCHAR(50)  NOT NULL,
    [Phone]            NVARCHAR(20)  NULL,
    [Email]            NVARCHAR(100) NULL,
    [RoleId]           INT           NOT NULL,
    [IsActive]         BIT           NOT NULL DEFAULT 1,
    [CreateTime]       DATETIME      NOT NULL DEFAULT GETDATE(),
    [LastLoginTime]    DATETIME      NULL,
    [RowVersion]       ROWVERSION    NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED ([UserId] ASC),
    CONSTRAINT [FK_Users_Roles] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([RoleId])
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_Users_Username] ON [dbo].[Users] ([Username] ASC);
GO

-- 角色权限关联表
CREATE TABLE [dbo].[RolePermissions] (
    [Id]           INT           IDENTITY(1,1) NOT NULL,
    [RoleId]       INT           NOT NULL,
    [PermissionId] INT           NOT NULL,
    CONSTRAINT [PK_RolePermissions] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_RolePermissions_Roles] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([RoleId]),
    CONSTRAINT [FK_RolePermissions_Permissions] FOREIGN KEY ([PermissionId]) REFERENCES [dbo].[Permissions] ([PermissionId])
);
GO

-- 用户特殊权限表
CREATE TABLE [dbo].[UserPermissions] (
    [Id]           INT   IDENTITY(1,1) NOT NULL,
    [UserId]       INT   NOT NULL,
    [PermissionId] INT   NOT NULL,
    [IsGranted]    BIT   NOT NULL DEFAULT 0,
    CONSTRAINT [PK_UserPermissions] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_UserPermissions_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId])
);
GO

-- =============================================
-- 2. 基础数据表
-- =============================================

-- 仓库表
CREATE TABLE [dbo].[Warehouses] (
    [WarehouseId]     INT           IDENTITY(1,1) NOT NULL,
    [WarehouseCode]   NVARCHAR(50)  NOT NULL,
    [WarehouseName]   NVARCHAR(100) NOT NULL,
    [Address]         NVARCHAR(200) NULL,
    [ContactPerson]   NVARCHAR(20)  NULL,
    [ContactPhone]    NVARCHAR(20)  NULL,
    [Area]            DECIMAL(18,2) NOT NULL DEFAULT 0,
    [ZoneRows]        INT           NOT NULL DEFAULT 0,
    [ZoneColumns]     INT           NOT NULL DEFAULT 0,
    [ZoneLevels]      INT           NOT NULL DEFAULT 0,
    [IsActive]        BIT           NOT NULL DEFAULT 1,
    [CreateTime]      DATETIME      NOT NULL DEFAULT GETDATE(),
    [RowVersion]      ROWVERSION    NOT NULL,
    CONSTRAINT [PK_Warehouses] PRIMARY KEY CLUSTERED ([WarehouseId] ASC)
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_Warehouses_WarehouseCode] ON [dbo].[Warehouses] ([WarehouseCode] ASC);
GO

-- 区域表
CREATE TABLE [dbo].[Zones] (
    [ZoneId]      INT           IDENTITY(1,1) NOT NULL,
    [ZoneCode]    NVARCHAR(50)  NOT NULL,
    [ZoneName]    NVARCHAR(100) NOT NULL,
    [WarehouseId] INT           NOT NULL,
    [ZoneType]    NVARCHAR(20)  NOT NULL,
    [Area]        DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Rows]        INT           NOT NULL DEFAULT 0,
    [Columns]     INT           NOT NULL DEFAULT 0,
    [Levels]      INT           NOT NULL DEFAULT 0,
    [IsActive]    BIT           NOT NULL DEFAULT 1,
    CONSTRAINT [PK_Zones] PRIMARY KEY CLUSTERED ([ZoneId] ASC),
    CONSTRAINT [FK_Zones_Warehouses] FOREIGN KEY ([WarehouseId]) REFERENCES [dbo].[Warehouses] ([WarehouseId])
);
GO

-- 库位表
CREATE TABLE [dbo].[Locations] (
    [LocationId]     INT           IDENTITY(1,1) NOT NULL,
    [LocationCode]   NVARCHAR(50)  NOT NULL,
    [ZoneId]         INT           NOT NULL,
    [Row]            NVARCHAR(10)  NULL,
    [Column]         NVARCHAR(10)  NULL,
    [Level]          NVARCHAR(10)  NULL,
    [MaxVolume]      DECIMAL(18,2) NOT NULL DEFAULT 0,
    [MaxWeight]      DECIMAL(18,2) NOT NULL DEFAULT 0,
    [LocationType]   NVARCHAR(50)  NULL,
    [CurrentVolume]  DECIMAL(18,2) NOT NULL DEFAULT 0,
    [CurrentWeight]  DECIMAL(18,2) NOT NULL DEFAULT 0,
    [IsEmpty]        BIT           NOT NULL DEFAULT 1,
    [IsLocked]       BIT           NOT NULL DEFAULT 0,
    CONSTRAINT [PK_Locations] PRIMARY KEY CLUSTERED ([LocationId] ASC),
    CONSTRAINT [FK_Locations_Zones] FOREIGN KEY ([ZoneId]) REFERENCES [dbo].[Zones] ([ZoneId])
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_Locations_LocationCode] ON [dbo].[Locations] ([LocationCode] ASC);
GO

-- 商品表
CREATE TABLE [dbo].[Products] (
    [ProductId]           INT           IDENTITY(1,1) NOT NULL,
    [ProductCode]         NVARCHAR(50)  NOT NULL,
    [ProductName]         NVARCHAR(100) NOT NULL,
    [BarCode]             NVARCHAR(50)  NOT NULL,
    [CategoryId]          INT           NOT NULL,
    [Unit]                NVARCHAR(50)  NULL,
    [Specification]       NVARCHAR(200) NULL,
    [Length]              DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Width]               DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Height]              DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Weight]              DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Volume]              DECIMAL(18,2) NOT NULL DEFAULT 0,
    [MinStockLevel]       INT           NOT NULL DEFAULT 0,
    [WarningStockLevel]   INT           NOT NULL DEFAULT 0,
    [MaxStockLevel]       INT           NOT NULL DEFAULT 0,
    [PurchasePrice]       DECIMAL(18,2) NOT NULL DEFAULT 0,
    [SalePrice]           DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Remark]              NVARCHAR(500) NULL,
    [IsActive]            BIT           NOT NULL DEFAULT 1,
    [CreateTime]          DATETIME      NOT NULL DEFAULT GETDATE(),
    [RowVersion]          ROWVERSION    NOT NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED ([ProductId] ASC),
    CONSTRAINT [FK_Products_ProductCategories] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[ProductCategories] ([CategoryId])
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_Products_ProductCode] ON [dbo].[Products] ([ProductCode] ASC);
CREATE UNIQUE NONCLUSTERED INDEX [IX_Products_BarCode] ON [dbo].[Products] ([BarCode] ASC);
GO

-- =============================================
-- 3. 库存管理表
-- =============================================

-- 库存表
CREATE TABLE [dbo].[Inventories] (
    [InventoryId]    INT           IDENTITY(1,1) NOT NULL,
    [ProductId]      INT           NOT NULL,
    [LocationId]     INT           NOT NULL,
    [Quantity]       INT           NOT NULL DEFAULT 0,
    [Volume]         DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Weight]         DECIMAL(18,2) NOT NULL DEFAULT 0,
    [InboundDate]    DATETIME      NOT NULL DEFAULT GETDATE(),
    [ExpiryDate]     DATETIME      NULL,
    [BatchNumber]    NVARCHAR(50)  NULL,
    [RowVersion]     ROWVERSION    NOT NULL,
    CONSTRAINT [PK_Inventories] PRIMARY KEY CLUSTERED ([InventoryId] ASC),
    CONSTRAINT [FK_Inventories_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId]),
    CONSTRAINT [FK_Inventories_Locations] FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations] ([LocationId])
);
GO

-- 入库单表
CREATE TABLE [dbo].[InboundOrders] (
    [InboundOrderId]  INT           IDENTITY(1,1) NOT NULL,
    [OrderNo]         NVARCHAR(50)  NOT NULL,
    [OrderType]       NVARCHAR(20)  NOT NULL,
    [OrderDate]       DATETIME      NOT NULL DEFAULT GETDATE(),
    [SupplierCode]    NVARCHAR(50)  NULL,
    [SupplierName]    NVARCHAR(100) NULL,
    [Remark]          NVARCHAR(200) NULL,
    [Status]          NVARCHAR(20)  NULL,
    [CreatedBy]       INT           NOT NULL,
    [CreateTime]      DATETIME      NOT NULL DEFAULT GETDATE(),
    [AuditTime]       DATETIME      NULL,
    [AuditorId]       INT           NULL,
    [RowVersion]      ROWVERSION    NOT NULL,
    CONSTRAINT [PK_InboundOrders] PRIMARY KEY CLUSTERED ([InboundOrderId] ASC)
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_InboundOrders_OrderNo] ON [dbo].[InboundOrders] ([OrderNo] ASC);
GO

-- 入库单明细表
CREATE TABLE [dbo].[InboundDetails] (
    [DetailId]        INT           IDENTITY(1,1) NOT NULL,
    [InboundOrderId]  INT           NOT NULL,
    [ProductId]       INT           NOT NULL,
    [Quantity]        INT           NOT NULL DEFAULT 0,
    [UnitPrice]       DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Amount]          DECIMAL(18,2) NOT NULL DEFAULT 0,
    [LocationId]      INT           NOT NULL,
    [BatchNumber]     NVARCHAR(50)  NULL,
    [ExpiryDate]      DATETIME      NULL,
    [BarCode]         NVARCHAR(50)  NULL,
    [ScanQuantity]    INT           NOT NULL DEFAULT 0,
    [ScanTime]        DATETIME      NOT NULL DEFAULT GETDATE(),
    [InventoryId]     INT           NULL,
    CONSTRAINT [PK_InboundDetails] PRIMARY KEY CLUSTERED ([DetailId] ASC),
    CONSTRAINT [FK_InboundDetails_InboundOrders] FOREIGN KEY ([InboundOrderId]) REFERENCES [dbo].[InboundOrders] ([InboundOrderId]),
    CONSTRAINT [FK_InboundDetails_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId]),
    CONSTRAINT [FK_InboundDetails_Locations] FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations] ([LocationId]),
    CONSTRAINT [FK_InboundDetails_Inventories] FOREIGN KEY ([InventoryId]) REFERENCES [dbo].[Inventories] ([InventoryId])
);
GO

-- 出库单表
CREATE TABLE [dbo].[OutboundOrders] (
    [OutboundOrderId] INT           IDENTITY(1,1) NOT NULL,
    [OrderNo]         NVARCHAR(50)  NOT NULL,
    [OrderType]       NVARCHAR(20)  NOT NULL,
    [OrderDate]       DATETIME      NOT NULL DEFAULT GETDATE(),
    [CustomerCode]    NVARCHAR(50)  NULL,
    [CustomerName]    NVARCHAR(100) NULL,
    [Remark]          NVARCHAR(200) NULL,
    [Status]          NVARCHAR(20)  NULL,
    [CreatedBy]       INT           NOT NULL,
    [CreateTime]      DATETIME      NOT NULL DEFAULT GETDATE(),
    [AuditTime]       DATETIME      NULL,
    [AuditorId]       INT           NULL,
    [RowVersion]      ROWVERSION    NOT NULL,
    CONSTRAINT [PK_OutboundOrders] PRIMARY KEY CLUSTERED ([OutboundOrderId] ASC)
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_OutboundOrders_OrderNo] ON [dbo].[OutboundOrders] ([OrderNo] ASC);
GO

-- 出库单明细表
CREATE TABLE [dbo].[OutboundDetails] (
    [DetailId]         INT           IDENTITY(1,1) NOT NULL,
    [OutboundOrderId]  INT           NOT NULL,
    [ProductId]        INT           NOT NULL,
    [Quantity]         INT           NOT NULL DEFAULT 0,
    [UnitPrice]        DECIMAL(18,2) NOT NULL DEFAULT 0,
    [Amount]           DECIMAL(18,2) NOT NULL DEFAULT 0,
    [BatchNumber]      NVARCHAR(50)  NULL,
    [LocationId]       INT           NULL,
    [InventoryId]      INT           NOT NULL,
    [OutboundQuantity] INT           NOT NULL DEFAULT 0,
    [BarCode]          NVARCHAR(50)  NULL,
    [ScanQuantity]     INT           NOT NULL DEFAULT 0,
    [ScanTime]         DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_OutboundDetails] PRIMARY KEY CLUSTERED ([DetailId] ASC),
    CONSTRAINT [FK_OutboundDetails_OutboundOrders] FOREIGN KEY ([OutboundOrderId]) REFERENCES [dbo].[OutboundOrders] ([OutboundOrderId]),
    CONSTRAINT [FK_OutboundDetails_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId]),
    CONSTRAINT [FK_OutboundDetails_Locations] FOREIGN KEY ([LocationId]) REFERENCES [dbo].[Locations] ([LocationId]),
    CONSTRAINT [FK_OutboundDetails_Inventories] FOREIGN KEY ([InventoryId]) REFERENCES [dbo].[Inventories] ([InventoryId])
);
GO

-- =============================================
-- 4. 预警与日志表
-- =============================================

-- 库存预警表
CREATE TABLE [dbo].[StockAlerts] (
    [AlertId]        INT           IDENTITY(1,1) NOT NULL,
    [ProductId]      INT           NOT NULL,
    [AlertType]      NVARCHAR(20)  NOT NULL,
    [CurrentQuantity] INT          NOT NULL,
    [AlertThreshold]  INT           NOT NULL,
    [AlertMessage]   NVARCHAR(200) NULL,
    [IsProcessed]    BIT           NOT NULL DEFAULT 0,
    [CreateTime]     DATETIME      NOT NULL DEFAULT GETDATE(),
    [ProcessTime]    DATETIME      NULL,
    [ProcessBy]      INT           NULL,
    CONSTRAINT [PK_StockAlerts] PRIMARY KEY CLUSTERED ([AlertId] ASC),
    CONSTRAINT [FK_StockAlerts_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId])
);
GO

-- 操作日志表
CREATE TABLE [dbo].[OperationLogs] (
    [LogId]            INT           IDENTITY(1,1) NOT NULL,
    [UserId]           INT           NOT NULL,
    [ModuleName]       NVARCHAR(50)  NOT NULL,
    [OperationType]    NVARCHAR(50)  NOT NULL,
    [OperationContent] NVARCHAR(100) NULL,
    [OperationTime]    DATETIME      NOT NULL DEFAULT GETDATE(),
    [IP]               NVARCHAR(50)  NULL,
    [IsSuccess]        BIT           NOT NULL DEFAULT 1,
    [Remark]           NVARCHAR(500) NULL,
    CONSTRAINT [PK_OperationLogs] PRIMARY KEY CLUSTERED ([LogId] ASC)
);
GO

-- 系统配置表
CREATE TABLE [dbo].[SystemConfigs] (
    [ConfigId]     INT           IDENTITY(1,1) NOT NULL,
    [ConfigKey]    NVARCHAR(50)  NOT NULL,
    [ConfigValue]  NVARCHAR(200) NOT NULL,
    [Description]  NVARCHAR(100) NULL,
    [ConfigType]   NVARCHAR(20)  NULL,
    [IsActive]     BIT           NOT NULL DEFAULT 1,
    CONSTRAINT [PK_SystemConfigs] PRIMARY KEY CLUSTERED ([ConfigId] ASC)
);
GO

CREATE UNIQUE NONCLUSTERED INDEX [IX_SystemConfigs_ConfigKey] ON [dbo].[SystemConfigs] ([ConfigKey] ASC);
GO

-- =============================================
-- 5. 报表与备份表
-- =============================================

-- 报表模板表
CREATE TABLE [dbo].[ReportTemplates] (
    [TemplateId]      INT           IDENTITY(1,1) NOT NULL,
    [TemplateCode]    NVARCHAR(50)  NOT NULL,
    [TemplateName]    NVARCHAR(100) NOT NULL,
    [ReportType]      NVARCHAR(20)  NULL,
    [Description]     NVARCHAR(200) NULL,
    [TemplateContent] NTEXT         NULL,
    [IsActive]        BIT           NOT NULL DEFAULT 1,
    [CreateTime]      DATETIME      NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_ReportTemplates] PRIMARY KEY CLUSTERED ([TemplateId] ASC)
);
GO

-- 数据备份表
CREATE TABLE [dbo].[DataBackups] (
    [BackupId]    INT           IDENTITY(1,1) NOT NULL,
    [BackupName]  NVARCHAR(100) NOT NULL,
    [BackupPath]  NVARCHAR(200) NOT NULL,
    [BackupSize]  DECIMAL(18,2) NOT NULL DEFAULT 0,
    [BackupType]  NVARCHAR(20)  NULL,
    [BackupTime]  DATETIME      NOT NULL DEFAULT GETDATE(),
    [CreatedBy]   INT           NOT NULL,
    [Remark]      NVARCHAR(200) NULL,
    CONSTRAINT [PK_DataBackups] PRIMARY KEY CLUSTERED ([BackupId] ASC)
);
GO

-- =============================================
-- 初始化基础数据
-- =============================================

-- 插入角色数据
INSERT INTO [dbo].[Roles] ([RoleName], [Description], [PermissionLevel], [IsActive], [CreateTime])
VALUES 
(N'系统管理员', N'系统管理员，拥有所有权限', 100, 1, GETDATE()),
(N'仓库管理员', N'仓库管理员，负责日常仓储管理', 80, 1, GETDATE()),
(N'操作员', N'普通操作员，负责入库出库操作', 50, 1, GETDATE()),
(N'查询员', N'查询员，只能查看数据', 10, 1, GETDATE());
GO

-- 插入权限数据
INSERT INTO [dbo].[Permissions] ([PermissionName], [PermissionCode], [Description], [ModuleName])
VALUES 
(N'入库管理', N'INBOUND_MANAGE', N'入库单的创建、审核、查询', N'入库管理'),
(N'出库管理', N'OUTBOUND_MANAGE', N'出库单的创建、审核、查询', N'出库管理'),
(N'库存查询', N'INVENTORY_QUERY', N'库存信息的查询', N'库存管理'),
(N'库存调整', N'INVENTORY_ADJUST', N'库存数量的调整', N'库存管理'),
(N'用户管理', N'USER_MANAGE', N'用户的增删改查', N'系统管理'),
(N'角色管理', N'ROLE_MANAGE', N'角色的增删改查', N'系统管理'),
(N'权限管理', N'PERMISSION_MANAGE', N'权限的分配', N'系统管理'),
(N'报表查看', N'REPORT_VIEW', N'各类报表的查看', N'报表管理'),
(N'数据备份', N'DATA_BACKUP', N'数据库备份恢复', N'系统管理'),
(N'系统配置', N'SYSTEM_CONFIG', N'系统参数配置', N'系统管理');
GO

-- 为系统管理员角色分配所有权限
INSERT INTO [dbo].[RolePermissions] ([RoleId], [PermissionId])
SELECT 1, [PermissionId] FROM [dbo].[Permissions];
GO

-- 插入默认管理员用户 (密码: admin123, 需要在实际使用时进行加密处理)
INSERT INTO [dbo].[Users] ([Username], [Password], [RealName], [Phone], [Email], [RoleId], [IsActive], [CreateTime], [LastLoginTime])
VALUES (N'admin', N'admin123', N'系统管理员', N'13800138000', N'admin@warehouse.com', 1, 1, GETDATE(), NULL);
GO

-- 插入商品分类
INSERT INTO [dbo].[ProductCategories] ([CategoryCode], [CategoryName], [ParentId], [Description], [SortOrder], [IsActive])
VALUES 
(N'C001', N'电子产品', NULL, N'电子类商品', 1, 1),
(N'C002', N'食品饮料', NULL, N'食品饮料类商品', 2, 1),
(N'C003', N'服装鞋帽', NULL, N'服装鞋帽类商品', 3, 1),
(N'C004', N'日用百货', NULL, N'日用百货类商品', 4, 1),
(N'C005', N'办公用品', NULL, N'办公用品类商品', 5, 1);
GO

-- 插入系统配置
INSERT INTO [dbo].[SystemConfigs] ([ConfigKey], [ConfigValue], [Description], [ConfigType], [IsActive])
VALUES 
(N'AutoWarnInterval', N'3600', N'自动预警检查间隔（秒）', N'number', 1),
(N'BackupTime', N'02:00', N'自动备份时间', N'time', 1),
(N'BackupRetentionDays', N'30', N'备份保留天数', N'number', 1),
(N'BackupPath', N'C:\WarehouseBackups', N'备份路径', N'path', 1),
(N'MaxOrderQuantity', N'10000', N'单据最大数量', N'number', 1),
(N'WarningStockLevelPercent', N'20', N'库存预警百分比', N'number', 1);
GO

PRINT '========================================';
PRINT '数据库 [WarehouseDB] 创建成功!';
PRINT '数据库包含以下表:';
PRINT '  1. ProductCategories - 商品分类表';
PRINT '  2. Roles - 角色表';
PRINT '  3. Permissions - 权限表';
PRINT '  4. Users - 用户表';
PRINT '  5. RolePermissions - 角色权限关联表';
PRINT '  6. UserPermissions - 用户特殊权限表';
PRINT '  7. Warehouses - 仓库表';
PRINT '  8. Zones - 区域表';
PRINT '  9. Locations - 库位表';
PRINT '  10. Products - 商品表';
PRINT '  11. Inventories - 库存表';
PRINT '  12. InboundOrders - 入库单表';
PRINT '  13. InboundDetails - 入库单明细表';
PRINT '  14. OutboundOrders - 出库单表';
PRINT '  15. OutboundDetails - 出库单明细表';
PRINT '  16. StockAlerts - 库存预警表';
PRINT '  17. OperationLogs - 操作日志表';
PRINT '  18. SystemConfigs - 系统配置表';
PRINT '  19. ReportTemplates - 报表模板表';
PRINT '  20. DataBackups - 数据备份表';
PRINT '========================================';
PRINT '默认管理员账号: admin / admin123';
PRINT '========================================';
GO
