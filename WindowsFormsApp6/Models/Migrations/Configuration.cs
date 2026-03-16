using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.Models.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<WarehouseDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
            ContextKey = "WindowsFormsApp6.Models.WarehouseDbContext";
        }

        protected override void Seed(WarehouseDbContext context)
        {
            // 初始化默认数据
            SeedDefaultData(context);
        }

        private void SeedDefaultData(WarehouseDbContext context)
        {
            // 初始化权限
            if (!context.Permissions.Any())
            {
                var permissions = new List<Permission>
                {
                    new Permission { PermissionName = "入库管理", PermissionCode = "INBOUND_MANAGE", Description = "入库单管理权限", ModuleName = "入库" },
                    new Permission { PermissionName = "出库管理", PermissionCode = "OUTBOUND_MANAGE", Description = "出库单管理权限", ModuleName = "出库" },
                    new Permission { PermissionName = "库存查询", PermissionCode = "INVENTORY_QUERY", Description = "库存查询权限", ModuleName = "库存" },
                    new Permission { PermissionName = "库存预警", PermissionCode = "INVENTORY_ALERT", Description = "库存预警管理权限", ModuleName = "预警" },
                    new Permission { PermissionName = "权限管理", PermissionCode = "PERMISSION_MANAGE", Description = "用户权限管理权限", ModuleName = "权限" },
                    new Permission { PermissionName = "报表管理", PermissionCode = "REPORT_MANAGE", Description = "报表管理权限", ModuleName = "报表" },
                    new Permission { PermissionName = "系统设置", PermissionCode = "SYSTEM_CONFIG", Description = "系统配置权限", ModuleName = "系统" },
                    new Permission { PermissionName = "数据备份", PermissionCode = "DATA_BACKUP", Description = "数据备份权限", ModuleName = "备份" }
                };
                context.Permissions.AddRange(permissions);
                context.SaveChanges();
            }

            // 初始化角色
            if (!context.Roles.Any())
            {
                var adminRole = new Role
                {
                    RoleName = "管理员",
                    Description = "系统管理员，拥有所有权限",
                    PermissionLevel = 1,
                    IsActive = true,
                    CreateTime = DateTime.Now
                };
                context.Roles.Add(adminRole);
                context.SaveChanges();

                var managerRole = new Role
                {
                    RoleName = "仓库管理员",
                    Description = "仓库管理员，拥有入库、出库、库存管理权限",
                    PermissionLevel = 2,
                    IsActive = true,
                    CreateTime = DateTime.Now
                };
                context.Roles.Add(managerRole);
                context.SaveChanges();

                var operatorRole = new Role
                {
                    RoleName = "操作员",
                    Description = "普通操作员，拥有基本操作权限",
                    PermissionLevel = 3,
                    IsActive = true,
                    CreateTime = DateTime.Now
                };
                context.Roles.Add(operatorRole);
                context.SaveChanges();

                // 为管理员角色分配所有权限
                var allPermissions = context.Permissions.ToList();
                foreach (var permission in allPermissions)
                {
                    context.RolePermissions.Add(new RolePermission
                    {
                        RoleId = adminRole.RoleId,
                        PermissionId = permission.PermissionId
                    });
                }
                context.SaveChanges();

                // 为仓库管理员分配主要权限
                var managerPermissions = allPermissions
                    .Where(p => p.PermissionCode != "PERMISSION_MANAGE" && p.PermissionCode != "SYSTEM_CONFIG")
                    .ToList();
                foreach (var permission in managerPermissions)
                {
                    context.RolePermissions.Add(new RolePermission
                    {
                        RoleId = managerRole.RoleId,
                        PermissionId = permission.PermissionId
                    });
                }
                context.SaveChanges();

                // 为操作员分配基本权限
                var operatorPermissions = allPermissions
                    .Where(p => new[] { "INBOUND_MANAGE", "OUTBOUND_MANAGE", "INVENTORY_QUERY" }.Contains(p.PermissionCode))
                    .ToList();
                foreach (var permission in operatorPermissions)
                {
                    context.RolePermissions.Add(new RolePermission
                    {
                        RoleId = operatorRole.RoleId,
                        PermissionId = permission.PermissionId
                    });
                }
                context.SaveChanges();
            }

            // 初始化默认管理员用户
            if (!context.Users.Any())
            {
                var adminUser = new User
                {
                    Username = "admin",
                    Password = "21232f297a57a5a743894a0e4a801fc3", // MD5("admin")
                    RealName = "系统管理员",
                    Phone = "13800000000",
                    Email = "admin@wms.com",
                    RoleId = context.Roles.First(r => r.RoleName == "管理员").RoleId,
                    IsActive = true,
                    CreateTime = DateTime.Now
                };
                context.Users.Add(adminUser);
                context.SaveChanges();
            }

            // 初始化默认仓库
            if (!context.Warehouses.Any())
            {
                var warehouse = new Warehouse
                {
                    WarehouseCode = "WH001",
                    WarehouseName = "主仓库",
                    Address = "北京市朝阳区工业园A区",
                    ContactPerson = "张三",
                    ContactPhone = "13800138000",
                    Area = 10000,
                    ZoneRows = 10,
                    ZoneColumns = 20,
                    ZoneLevels = 5,
                    IsActive = true,
                    CreateTime = DateTime.Now
                };
                context.Warehouses.Add(warehouse);
                context.SaveChanges();
            }

            // 初始化商品分类
            if (!context.ProductCategories.Any())
            {
                var categories = new List<ProductCategory>
                {
                    new ProductCategory { CategoryCode = "CAT001", CategoryName = "电子产品", Description = "各类电子设备", SortOrder = 1, IsActive = true },
                    new ProductCategory { CategoryCode = "CAT002", CategoryName = "家居用品", Description = "家居生活用品", SortOrder = 2, IsActive = true },
                    new ProductCategory { CategoryCode = "CAT003", CategoryName = "服装鞋帽", Description = "服装鞋帽类商品", SortOrder = 3, IsActive = true },
                    new ProductCategory { CategoryCode = "CAT004", CategoryName = "食品饮料", Description = "食品饮料类商品", SortOrder = 4, IsActive = true }
                };
                context.ProductCategories.AddRange(categories);
                context.SaveChanges();
            }

            // 初始化系统配置
            if (!context.SystemConfigs.Any())
            {
                var configs = new List<SystemConfig>
                {
                    new SystemConfig { ConfigKey = "AUTO_WARN_ENABLED", ConfigValue = "true", Description = "是否启用自动预警", ConfigType = "Boolean", IsActive = true },
                    new SystemConfig { ConfigKey = "WARN_CHECK_INTERVAL", ConfigValue = "3600", Description = "预警检查间隔（秒）", ConfigType = "Integer", IsActive = true },
                    new SystemConfig { ConfigKey = "BACKUP_ENABLED", ConfigValue = "true", Description = "是否启用自动备份", ConfigType = "Boolean", IsActive = true },
                    new SystemConfig { ConfigKey = "BACKUP_TIME", ConfigValue = "02:00", Description = "自动备份时间", ConfigType = "String", IsActive = true },
                    new SystemConfig { ConfigKey = "BACKUP_RETENTION_DAYS", ConfigValue = "30", Description = "备份保留天数", ConfigType = "Integer", IsActive = true },
                    new SystemConfig { ConfigKey = "CDC_ENABLED", ConfigValue = "true", Description = "是否启用CDC数据捕获", ConfigType = "Boolean", IsActive = true }
                };
                context.SystemConfigs.AddRange(configs);
                context.SaveChanges();
            }

            // 初始化报表模板
            if (!context.ReportTemplates.Any())
            {
                var templates = new List<ReportTemplate>
                {
                    new ReportTemplate { TemplateCode = "RPT001", TemplateName = "入库明细报表", ReportType = "入库", Description = "入库单明细统计报表", IsActive = true, CreateTime = DateTime.Now },
                    new ReportTemplate { TemplateCode = "RPT002", TemplateName = "出库明细报表", ReportType = "出库", Description = "出库单明细统计报表", IsActive = true, CreateTime = DateTime.Now },
                    new ReportTemplate { TemplateCode = "RPT003", TemplateName = "库存汇总报表", ReportType = "库存", Description = "库存汇总统计报表", IsActive = true, CreateTime = DateTime.Now },
                    new ReportTemplate { TemplateCode = "RPT004", TemplateName = "库存流水报表", ReportType = "库存", Description = "库存变动流水报表", IsActive = true, CreateTime = DateTime.Now },
                    new ReportTemplate { TemplateCode = "RPT005", TemplateName = "库存预警报表", ReportType = "预警", Description = "库存预警汇总报表", IsActive = true, CreateTime = DateTime.Now },
                    new ReportTemplate { TemplateCode = "RPT006", TemplateName = "库位占用报表", ReportType = "库位", Description = "库位占用情况报表", IsActive = true, CreateTime = DateTime.Now },
                    new ReportTemplate { TemplateCode = "RPT007", TemplateName = "商品销售报表", ReportType = "销售", Description = "商品销售统计报表", IsActive = true, CreateTime = DateTime.Now },
                    new ReportTemplate { TemplateCode = "RPT008", TemplateName = "操作日志报表", ReportType = "日志", Description = "用户操作日志报表", IsActive = true, CreateTime = DateTime.Now }
                };
                context.ReportTemplates.AddRange(templates);
                context.SaveChanges();
            }
        }
    }
}
