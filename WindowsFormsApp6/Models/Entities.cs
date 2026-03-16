using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace WindowsFormsApp6.Models
{
    #region 用户与权限相关
    /// <summary>
    /// 用户表
    /// </summary>
    [Table("Users")]
    public class User
    {
        [Key]
        public int UserId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Username { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Password { get; set; }
        
        [Required]
        [StringLength(50)]
        public string RealName { get; set; }
        
        [StringLength(20)]
        public string Phone { get; set; }
        
        [StringLength(100)]
        public string Email { get; set; }
        
        public int RoleId { get; set; }
        
        public bool IsActive { get; set; }
        
        public DateTime CreateTime { get; set; }
        
        public DateTime? LastLoginTime { get; set; }
        
        [Timestamp]
        public byte[] RowVersion { get; set; }
        
        // 导航属性
        [ForeignKey("RoleId")]
        public virtual Role Role { get; set; }
        
        public virtual ICollection<UserPermission> UserPermissions { get; set; }
    }

    /// <summary>
    /// 角色表
    /// </summary>
    [Table("Roles")]
    public class Role
    {
        [Key]
        public int RoleId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string RoleName { get; set; }
        
        [StringLength(200)]
        public string Description { get; set; }
        
        public int PermissionLevel { get; set; }
        
        public bool IsActive { get; set; }
        
        public DateTime CreateTime { get; set; }
        
        public virtual ICollection<User> Users { get; set; }
        public virtual ICollection<RolePermission> RolePermissions { get; set; }
    }

    /// <summary>
    /// 权限表
    /// </summary>
    [Table("Permissions")]
    public class Permission
    {
        [Key]
        public int PermissionId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string PermissionName { get; set; }
        
        [StringLength(100)]
        public string PermissionCode { get; set; }
        
        [StringLength(200)]
        public string Description { get; set; }
        
        public string ModuleName { get; set; }
        
        public virtual ICollection<RolePermission> RolePermissions { get; set; }
    }

    /// <summary>
    /// 角色权限关联表
    /// </summary>
    [Table("RolePermissions")]
    public class RolePermission
    {
        [Key]
        public int Id { get; set; }
        
        public int RoleId { get; set; }
        
        public int PermissionId { get; set; }
        
        public virtual Role Role { get; set; }
        public virtual Permission Permission { get; set; }
    }

    /// <summary>
    /// 用户特殊权限表
    /// </summary>
    [Table("UserPermissions")]
    public class UserPermission
    {
        [Key]
        public int Id { get; set; }
        
        public int UserId { get; set; }
        
        public int PermissionId { get; set; }
        
        public bool IsGranted { get; set; }
        
        public virtual User User { get; set; }
    }
    #endregion

    #region 基础数据
    /// <summary>
    /// 仓库表
    /// </summary>
    [Table("Warehouses")]
    public class Warehouse
    {
        [Key]
        public int WarehouseId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string WarehouseCode { get; set; }
        
        [Required]
        [StringLength(100)]
        public string WarehouseName { get; set; }
        
        [StringLength(200)]
        public string Address { get; set; }
        
        [StringLength(20)]
        public string ContactPerson { get; set; }
        
        [StringLength(20)]
        public string ContactPhone { get; set; }
        
        public decimal Area { get; set; }
        
        public int ZoneRows { get; set; }
        
        public int ZoneColumns { get; set; }
        
        public int ZoneLevels { get; set; }
        
        public bool IsActive { get; set; }
        
        public DateTime CreateTime { get; set; }
        
        [Timestamp]
        public byte[] RowVersion { get; set; }
        
        public virtual ICollection<Zone> Zones { get; set; }
    }

    /// <summary>
    /// 区域表
    /// </summary>
    [Table("Zones")]
    public class Zone
    {
        [Key]
        public int ZoneId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string ZoneCode { get; set; }
        
        [Required]
        [StringLength(100)]
        public string ZoneName { get; set; }
        
        public int WarehouseId { get; set; }
        
        [Required]
        [StringLength(20)]
        public string ZoneType { get; set; }
        
        public decimal Area { get; set; }
        
        public int Rows { get; set; }
        
        public int Columns { get; set; }
        
        public int Levels { get; set; }
        
        public bool IsActive { get; set; }
        
        [ForeignKey("WarehouseId")]
        public virtual Warehouse Warehouse { get; set; }
        
        public virtual ICollection<Location> Locations { get; set; }
    }

    /// <summary>
    /// 库位表
    /// </summary>
    [Table("Locations")]
    public class Location
    {
        [Key]
        public int LocationId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string LocationCode { get; set; }
        
        public int ZoneId { get; set; }
        
        [StringLength(10)]
        public string Row { get; set; }
        
        [StringLength(10)]
        public string Column { get; set; }
        
        [StringLength(10)]
        public string Level { get; set; }
        
        public decimal MaxVolume { get; set; }
        
        public decimal MaxWeight { get; set; }
        
        [StringLength(50)]
        public string LocationType { get; set; }
        
        public decimal CurrentVolume { get; set; }
        
        public decimal CurrentWeight { get; set; }
        
        public bool IsEmpty { get; set; }
        
        public bool IsLocked { get; set; }
        
        [ForeignKey("ZoneId")]
        public virtual Zone Zone { get; set; }
        
        public virtual ICollection<Inventory> Inventories { get; set; }
    }

    /// <summary>
    /// 商品分类表
    /// </summary>
    [Table("ProductCategories")]
    public class ProductCategory
    {
        [Key]
        public int CategoryId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string CategoryCode { get; set; }
        
        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; }
        
        public int? ParentId { get; set; }
        
        [StringLength(200)]
        public string Description { get; set; }
        
        public int SortOrder { get; set; }
        
        public bool IsActive { get; set; }
        
        public virtual ICollection<Product> Products { get; set; }
    }

    /// <summary>
    /// 商品表
    /// </summary>
    [Table("Products")]
    public class Product
    {
        [Key]
        public int ProductId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string ProductCode { get; set; }
        
        [Required]
        [StringLength(100)]
        public string ProductName { get; set; }
        
        [Required]
        [StringLength(50)]
        public string BarCode { get; set; }
        
        public int CategoryId { get; set; }
        
        [StringLength(50)]
        public string Unit { get; set; }
        
        [StringLength(200)]
        public string Specification { get; set; }
        
        public decimal Length { get; set; }
        
        public decimal Width { get; set; }
        
        public decimal Height { get; set; }
        
        public decimal Weight { get; set; }
        
        public decimal Volume { get; set; }
        
        public int MinStockLevel { get; set; }
        
        public int WarningStockLevel { get; set; }
        
        public int MaxStockLevel { get; set; }
        
        public decimal PurchasePrice { get; set; }
        
        public decimal SalePrice { get; set; }
        
        [StringLength(500)]
        public string Remark { get; set; }
        
        public bool IsActive { get; set; }
        
        public DateTime CreateTime { get; set; }
        
        [Timestamp]
        public byte[] RowVersion { get; set; }
        
        [ForeignKey("CategoryId")]
        public virtual ProductCategory Category { get; set; }
        
        public virtual ICollection<Inventory> Inventories { get; set; }
    }
    #endregion

    #region 库存管理
    /// <summary>
    /// 库存表
    /// </summary>
    [Table("Inventories")]
    public class Inventory
    {
        [Key]
        public int InventoryId { get; set; }
        
        public int ProductId { get; set; }
        
        public int LocationId { get; set; }
        
        public int Quantity { get; set; }
        
        public decimal Volume { get; set; }
        
        public decimal Weight { get; set; }
        
        public DateTime InboundDate { get; set; }
        
        public DateTime? ExpiryDate { get; set; }
        
        [StringLength(50)]
        public string BatchNumber { get; set; }
        
        [Timestamp]
        public byte[] RowVersion { get; set; }
        
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
        
        [ForeignKey("LocationId")]
        public virtual Location Location { get; set; }
        
        public virtual ICollection<InboundDetail> InboundDetails { get; set; }
    }

    /// <summary>
    /// 入库单表
    /// </summary>
    [Table("InboundOrders")]
    public class InboundOrder
    {
        [Key]
        public int InboundOrderId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string OrderNo { get; set; }
        
        [Required]
        [StringLength(20)]
        public string OrderType { get; set; }
        
        public DateTime OrderDate { get; set; }
        
        [StringLength(50)]
        public string SupplierCode { get; set; }
        
        [StringLength(100)]
        public string SupplierName { get; set; }
        
        [StringLength(200)]
        public string Remark { get; set; }
        
        [StringLength(20)]
        public string Status { get; set; }
        
        public int CreatedBy { get; set; }
        
        public DateTime CreateTime { get; set; }
        
        public DateTime? AuditTime { get; set; }
        
        public int? AuditorId { get; set; }
        
        [Timestamp]
        public byte[] RowVersion { get; set; }
        
        public virtual ICollection<InboundDetail> Details { get; set; }
    }

    /// <summary>
    /// 入库单明细表
    /// </summary>
    [Table("InboundDetails")]
    public class InboundDetail
    {
        [Key]
        public int DetailId { get; set; }
        
        public int InboundOrderId { get; set; }
        
        public int ProductId { get; set; }
        
        public int Quantity { get; set; }
        
        public decimal UnitPrice { get; set; }
        
        public decimal Amount { get; set; }
        
        public int LocationId { get; set; }
        
        [StringLength(50)]
        public string BatchNumber { get; set; }
        
        public DateTime? ExpiryDate { get; set; }
        
        [StringLength(50)]
        public string BarCode { get; set; }
        
        public int ScanQuantity { get; set; }
        
        public DateTime ScanTime { get; set; }
        
        [ForeignKey("InboundOrderId")]
        public virtual InboundOrder InboundOrder { get; set; }
        
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
        
        public int? InventoryId { get; set; }
        
        [ForeignKey("InventoryId")]
        public virtual Inventory Inventory { get; set; }
        
        [ForeignKey("LocationId")]
        public virtual Location Location { get; set; }
    }

    /// <summary>
    /// 出库单表
    /// </summary>
    [Table("OutboundOrders")]
    public class OutboundOrder
    {
        [Key]
        public int OutboundOrderId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string OrderNo { get; set; }
        
        [Required]
        [StringLength(20)]
        public string OrderType { get; set; }
        
        public DateTime OrderDate { get; set; }
        
        [StringLength(50)]
        public string CustomerCode { get; set; }
        
        [StringLength(100)]
        public string CustomerName { get; set; }
        
        [StringLength(200)]
        public string Remark { get; set; }
        
        [StringLength(20)]
        public string Status { get; set; }
        
        public int CreatedBy { get; set; }
        
        public DateTime CreateTime { get; set; }
        
        public DateTime? AuditTime { get; set; }
        
        public int? AuditorId { get; set; }
        
        [Timestamp]
        public byte[] RowVersion { get; set; }
        
        public virtual ICollection<OutboundDetail> Details { get; set; }
    }

    /// <summary>
    /// 出库单明细表
    /// </summary>
    [Table("OutboundDetails")]
    public class OutboundDetail
    {
        [Key]
        public int DetailId { get; set; }
        
        public int OutboundOrderId { get; set; }
        
        public int ProductId { get; set; }
        
        public int Quantity { get; set; }
        
        public decimal UnitPrice { get; set; }
        
        public decimal Amount { get; set; }
        
        [StringLength(50)]
        public string BatchNumber { get; set; }
        
        public int? LocationId { get; set; }
        
        public int InventoryId { get; set; }
        
        public int OutboundQuantity { get; set; }
        
        [StringLength(50)]
        public string BarCode { get; set; }
        
        public int ScanQuantity { get; set; }
        
        public DateTime ScanTime { get; set; }
        
        [ForeignKey("OutboundOrderId")]
        public virtual OutboundOrder OutboundOrder { get; set; }
        
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
        
        [ForeignKey("LocationId")]
        public virtual Location Location { get; set; }
    }
    #endregion

    #region 预警与日志
    /// <summary>
    /// 库存预警表
    /// </summary>
    [Table("StockAlerts")]
    public class StockAlert
    {
        [Key]
        public int AlertId { get; set; }
        
        public int ProductId { get; set; }
        
        [Required]
        [StringLength(20)]
        public string AlertType { get; set; }
        
        public int CurrentQuantity { get; set; }
        
        public int AlertThreshold { get; set; }
        
        [StringLength(200)]
        public string AlertMessage { get; set; }
        
        public bool IsProcessed { get; set; }
        
        public DateTime CreateTime { get; set; }
        
        public DateTime? ProcessTime { get; set; }
        
        public int? ProcessBy { get; set; }
        
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
    }

    /// <summary>
    /// 操作日志表
    /// </summary>
    [Table("OperationLogs")]
    public class OperationLog
    {
        [Key]
        public int LogId { get; set; }
        
        public int UserId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string ModuleName { get; set; }
        
        [Required]
        [StringLength(50)]
        public string OperationType { get; set; }
        
        [StringLength(100)]
        public string OperationContent { get; set; }
        
        public DateTime OperationTime { get; set; }
        
        [StringLength(50)]
        public string IP { get; set; }
        
        public bool IsSuccess { get; set; }
        
        [StringLength(500)]
        public string Remark { get; set; }
    }

    /// <summary>
    /// 系统配置表
    /// </summary>
    [Table("SystemConfigs")]
    public class SystemConfig
    {
        [Key]
        public int ConfigId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string ConfigKey { get; set; }
        
        [Required]
        [StringLength(200)]
        public string ConfigValue { get; set; }
        
        [StringLength(100)]
        public string Description { get; set; }
        
        [StringLength(20)]
        public string ConfigType { get; set; }
        
        public bool IsActive { get; set; }
    }
    #endregion

    #region 报表与备份
    /// <summary>
    /// 报表模板表
    /// </summary>
    [Table("ReportTemplates")]
    public class ReportTemplate
    {
        [Key]
        public int TemplateId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string TemplateCode { get; set; }
        
        [Required]
        [StringLength(100)]
        public string TemplateName { get; set; }
        
        [StringLength(20)]
        public string ReportType { get; set; }
        
        [StringLength(200)]
        public string Description { get; set; }
        
        public string TemplateContent { get; set; }
        
        public bool IsActive { get; set; }
        
        public DateTime CreateTime { get; set; }
    }

    /// <summary>
    /// 数据备份表
    /// </summary>
    [Table("DataBackups")]
    public class DataBackup
    {
        [Key]
        public int BackupId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string BackupName { get; set; }
        
        [Required]
        [StringLength(200)]
        public string BackupPath { get; set; }
        
        public decimal BackupSize { get; set; }
        
        public string BackupType { get; set; }
        
        public DateTime BackupTime { get; set; }
        
        public int CreatedBy { get; set; }
        
        [StringLength(200)]
        public string Remark { get; set; }
    }
    #endregion
}
