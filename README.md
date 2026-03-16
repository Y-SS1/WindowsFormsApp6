# 仓储管理系统 (Warehouse Management System)

## 系统概述

基于 C# 与 .NET Framework 4.7，使用 DevExpress 控件构建的 WinForms 仓储管理系统。采用四层架构（UI/BLL/DAL/DB），结合 Entity Framework 6.4 Code First 与 SQL Server 2019。

## 技术架构

### 四层架构
- **UI层 (UI)**: 窗体界面，使用 DevExpress XtraForm 控件
- **业务逻辑层 (BLL)**: 业务逻辑处理
- **数据访问层 (DAL)**: 数据库操作，Repository模式
- **数据层 (DB)**: Entity Framework Code First，SQL Server 2019

### 技术栈
- .NET Framework 4.7.2
- Entity Framework 6.4.4
- DevExpress 23.2
- EPPlus 7.0.5 (Excel导出)
- SQL Server 2019

## 系统模块

### 1. 入库管理
- 入库单创建、编辑、审核
- 扫码枪录入支持
- 自动生成库存记录
- 入库单状态管理（待审核/已审核/已完成/已取消）

### 2. 出库管理
- 出库单创建、编辑、审核
- **FIFO先进先出出库策略**
- 扫码枪录入支持
- 自动扣减库存
- 出库单状态管理（待审核/已审核/已分配/已完成/已取消）

### 3. 库存查询
- 实时库存查询
- 库存汇总统计
- 库存流水记录
- **三维可视化库位**
- 库存盘点功能

### 4. 预警管理
- **三级库存阈值自动预警**:
  - 最低库存预警（严重）
  - 预警库存（警告）
  - 最高库存预警（超储）
  - 近效期预警
- 自动预警检查
- 预警处理和统计

### 5. 权限管理
- **多级权限控制**
- 用户管理
- 角色管理
- 权限分配
- 登录认证
- 操作日志记录

### 6. 报表管理
- **8类标准报表**:
  1. 入库报表
  2. 出库报表
  3. 库存报表
  4. 预警报表
  5. 库位报表
  6. 销售报表
  7. 日志报表
  8. 综合报表
- **EPPlus导出Excel**支持

## 核心功能

### MDI界面与高DPI适配
- 多文档界面(MDI)设计
- 支持多窗口同时打开
- 高DPI自动适配
- PerMonitorV2 DPI感知模式

### FIFO出库策略
- 按入库时间先进先出
- 自动分配出库商品
- 批次号追踪
- 有效期优先

### 扫码枪录入
- 支持条码扫描
- 自动识别商品
- 实时更新数量
- 防止重复扫码

### 三维可视化库位
- 行、列、层三维定位
- 库位占用状态显示
- 库位锁定功能
- 库位容量管理

### 三级库存阈值预警
- **低库存**: 低于最低库存阈值
- **预警库存**: 低于预警阈值
- **高库存**: 超过最高库存阈值
- **近效期**: 30天内到期

### 多级权限控制
- 基于角色的权限管理(RBAC)
- 用户特殊权限
- 模块级权限控制
- 操作权限验证

### 数据并发控制
- **乐观锁并发控制**
- RowVersion字段
- 自动冲突检测
- 冲突处理机制

### 定时数据备份
- 定时自动备份
- 备份文件管理
- 过期备份清理
- 备份记录追踪

## 后台功能

### CDC数据捕获
- SQL Server Change Data Capture
- 数据变更追踪
- 增量数据同步
- 数据审计

### 后台服务
- 自动预警检查
- 定时数据备份
- 系统监控
- 日志记录

## 集成接口

### WCF服务预留
- 为未来ERP系统集成预留
- IoT设备接入接口
- 第三方系统集成
- 数据同步接口

**服务接口**:
- `IWarehouseInventoryService`: 库存服务
- `IWarehouseIoTService`: IoT设备服务
- `IWarehouseReportService`: 报表服务

## 数据库设计

### 主要实体
- Users/Roles/Permissions: 用户权限
- Warehouses/Zones/Locations: 仓库结构
- ProductCategories/Products: 商品管理
- Inventories: 库存记录
- InboundOrders/InboundDetails: 入库单
- OutboundOrders/OutboundDetails: 出库单
- StockAlerts: 库存预警
- OperationLogs: 操作日志
- SystemConfigs: 系统配置
- ReportTemplates: 报表模板
- DataBackups: 数据备份

## 配置文件

### App.config
```xml
<appSettings>
  <!-- 启用高DPI支持 -->
  <add key="EnableHighDpiSupport" value="true" />
  <!-- DPI感知模式 -->
  <add key="DpiAwarenessMode" value="PerMonitorV2" />
  <!-- DevExpress皮肤 -->
  <add key="DevExpressSkin" value="Office 2019 Colorful" />
  <!-- 自动预警检查间隔（秒） -->
  <add key="AutoWarnInterval" value="3600" />
  <!-- 自动备份时间 -->
  <add key="BackupTime" value="02:00" />
  <!-- 备份保留天数 -->
  <add key="BackupRetentionDays" value="30" />
</appSettings>
```

## 项目结构

```
WindowsFormsApp6/
├── Models/                 # 数据模型
│   ├── Entities.cs         # 实体定义
│   ├── WarehouseDbContext.cs  # 数据库上下文
│   └── Migrations/         # 数据库迁移
├── DAL/                    # 数据访问层
│   ├── Repository.cs       # 仓储基类
│   └── UnitOfWork.cs       # 工作单元
├── BLL/                    # 业务逻辑层
│   ├── BaseService.cs      # 服务基类
│   ├── InboundService.cs   # 入库服务
│   ├── OutboundService.cs  # 出库服务
│   ├── InventoryService.cs # 库存服务
│   ├── AlertService.cs     # 预警服务
│   ├── ReportService.cs    # 报表服务
│   ├── PermissionService.cs # 权限服务
│   └── BackgroundService.cs # 后台服务
├── Services/               # 服务接口
│   └── WcfServiceInterfaces.cs # WCF服务接口
├── Interfaces/             # 接口定义
│   ├── IRepository.cs
│   ├── IUnitOfWork.cs
│   └── IBaseService.cs
├── UI/                     # 用户界面
│   ├── LoginForm.cs        # 登录窗体
│   ├── MainForm.cs         # 主窗体(MDI容器)
│   ├── InboundForm.cs     # 入库单管理
│   ├── OutboundForm.cs    # 出库单管理
│   ├── InventoryQueryForm.cs # 库存查询
│   ├── AlertListForm.cs    # 预警列表
│   ├── UserManageForm.cs   # 用户管理
│   ├── LocationVisualForm.cs # 库位可视化
│   └── ReportForm.cs      # 报表
├── Program.cs              # 程序入口
└── App.config             # 配置文件
```

## 使用说明

### 数据库初始化
1. 配置 SQL Server 2019 连接字符串
2. 运行程序，自动执行数据库迁移
3. 系统自动创建数据库表结构

### 首次登录
1. 启动系统
2. 使用默认管理员账号登录（需在数据库中创建）
3. 配置基础数据：仓库、区域、库位、商品分类、商品

### 常规操作流程
1. **入库流程**: 创建入库单 → 审核 → 扫码录入 → 确认入库
2. **出库流程**: 创建出库单 → 审核 → 系统分配(FIFO) → 扫码出库 → 确认出库
3. **库存管理**: 实时查询 → 定期盘点 → 处理预警
4. **报表导出**: 选择报表类型 → 设置条件 → 生成报表 → 导出Excel

## 扩展开发

### 添加新功能
1. 在Models中定义实体
2. 在DbContext中添加DbSet
3. 创建Repository方法
4. 创建Service业务逻辑
5. 创建UI窗体
6. 在MainForm中添加菜单项

### 集成WCF服务
1. 实现`IWarehouseInventoryService`等服务接口
2. 配置WCF服务端点
3. 部署WCF服务
4. 客户端调用服务

## 性能优化

- 使用Entity Framework的延迟加载和急切加载
- 索引优化：关键字段建立索引
- 缓存机制：常用数据缓存
- 分页查询：大数据量分页加载
- 批量操作：使用批量插入/更新

## 安全性

- 密码MD5加密存储
- 乐观锁并发控制
- 操作日志记录
- 权限验证
- SQL注入防护（EF参数化查询）

## 注意事项

1. **CDC功能**: 需要在SQL Server中启用CDC
2. **备份功能**: 需要实现SQL Server备份脚本
3. **WCF服务**: 需要单独部署WCF服务端
4. **高DPI**: 确保Windows 10或更高版本
5. **扫码枪**: 确保扫码枪配置正确

## 系统要求

- 操作系统: Windows 10 或更高版本
- .NET Framework: 4.7.2 或更高版本
- 数据库: SQL Server 2019
- 内存: 4GB 以上推荐
- 处理器: Intel Core i5 或同等

## 开发环境

- Visual Studio 2019 或 2022
- DevExpress WinForms 23.2
- SQL Server Management Studio
- Entity Framework 6.4.4 Tools

## 许可证

本项目仅供学习和参考使用。
