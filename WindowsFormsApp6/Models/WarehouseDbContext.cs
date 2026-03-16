using System;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.Models
{
    /// <summary>
    /// 仓储管理系统数据库上下文
    /// </summary>
    public class WarehouseDbContext : DbContext
    {
        public WarehouseDbContext() : base("name=WarehouseDbContext")
        {
            // 不使用数据库初始化器，连接到已创建的数据库
            Database.SetInitializer<WarehouseDbContext>(null);
        }

        #region DbSet 定义
        // 用户与权限
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }

        // 基础数据
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Zone> Zones { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Product> Products { get; set; }

        // 库存管理
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<InboundOrder> InboundOrders { get; set; }
        public DbSet<InboundDetail> InboundDetails { get; set; }
        public DbSet<OutboundOrder> OutboundOrders { get; set; }
        public DbSet<OutboundDetail> OutboundDetails { get; set; }

        // 预警与日志
        public DbSet<StockAlert> StockAlerts { get; set; }
        public DbSet<OperationLog> OperationLogs { get; set; }
        public DbSet<SystemConfig> SystemConfigs { get; set; }

        // 报表与备份
        public DbSet<ReportTemplate> ReportTemplates { get; set; }
        public DbSet<DataBackup> DataBackups { get; set; }
        #endregion

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // 禁用级联删除
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
            
            // 配置表名映射
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Role>().ToTable("Roles");
            modelBuilder.Entity<Permission>().ToTable("Permissions");
            modelBuilder.Entity<Warehouse>().ToTable("Warehouses");
            modelBuilder.Entity<Zone>().ToTable("Zones");
            modelBuilder.Entity<Location>().ToTable("Locations");
            modelBuilder.Entity<ProductCategory>().ToTable("ProductCategories");
            modelBuilder.Entity<Product>().ToTable("Products");
            modelBuilder.Entity<Inventory>().ToTable("Inventories");
            modelBuilder.Entity<InboundOrder>().ToTable("InboundOrders");
            modelBuilder.Entity<InboundDetail>().ToTable("InboundDetails");
            modelBuilder.Entity<OutboundOrder>().ToTable("OutboundOrders");
            modelBuilder.Entity<OutboundDetail>().ToTable("OutboundDetails");
            modelBuilder.Entity<StockAlert>().ToTable("StockAlerts");
            modelBuilder.Entity<OperationLog>().ToTable("OperationLogs");
            modelBuilder.Entity<SystemConfig>().ToTable("SystemConfigs");
            modelBuilder.Entity<ReportTemplate>().ToTable("ReportTemplates");
            modelBuilder.Entity<DataBackup>().ToTable("DataBackups");

            // 配置唯一索引
            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(true);

            modelBuilder.Entity<Product>()
                .Property(p => p.ProductCode)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(true);

            modelBuilder.Entity<Product>()
                .Property(p => p.BarCode)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(true);

            modelBuilder.Entity<InboundOrder>()
                .Property(o => o.OrderNo)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(true);

            modelBuilder.Entity<OutboundOrder>()
                .Property(o => o.OrderNo)
                .IsRequired()
                .HasMaxLength(50)
                .IsUnicode(true);

            base.OnModelCreating(modelBuilder);
        }
    }
}
