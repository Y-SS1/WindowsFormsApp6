using System;
using WindowsFormsApp6.Interfaces;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.Interfaces
{
    /// <summary>
    /// 工作单元接口
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        #region 仓储属性
        IRepository<User> UserRepository { get; }
        IRepository<Role> RoleRepository { get; }
        IRepository<Permission> PermissionRepository { get; }
        IRepository<RolePermission> RolePermissionRepository { get; }
        IRepository<UserPermission> UserPermissionRepository { get; }
        IRepository<Warehouse> WarehouseRepository { get; }
        IRepository<Zone> ZoneRepository { get; }
        IRepository<Location> LocationRepository { get; }
        IRepository<ProductCategory> ProductCategoryRepository { get; }
        IRepository<Product> ProductRepository { get; }
        IRepository<Inventory> InventoryRepository { get; }
        IRepository<InboundOrder> InboundOrderRepository { get; }
        IRepository<InboundDetail> InboundDetailRepository { get; }
        IRepository<OutboundOrder> OutboundOrderRepository { get; }
        IRepository<OutboundDetail> OutboundDetailRepository { get; }
        IRepository<StockAlert> StockAlertRepository { get; }
        IRepository<OperationLog> OperationLogRepository { get; }
        IRepository<SystemConfig> SystemConfigRepository { get; }
        IRepository<ReportTemplate> ReportTemplateRepository { get; }
        IRepository<DataBackup> DataBackupRepository { get; }
        #endregion

        #region 事务操作
        void BeginTransaction();
        void Commit();
        void Rollback();
        int SaveChanges();
        #endregion
    }
}
