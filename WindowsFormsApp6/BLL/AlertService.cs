using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using WindowsFormsApp6.Interfaces;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.BLL
{
    /// <summary>
    /// 预警业务逻辑服务
    /// </summary>
    public class AlertService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AlertService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// 检查所有库存预警
        /// </summary>
        public List<StockAlert> CheckAllStockAlerts()
        {
            var alerts = new List<StockAlert>();
            var products = _unitOfWork.ProductRepository.GetAll().Where(p => p.IsActive).ToList();

            foreach (var product in products)
            {
                var totalStock = _unitOfWork.InventoryRepository
                    .Find(i => i.ProductId == product.ProductId)
                    .Sum(i => i.Quantity);

                // 检查最低库存预警（三级：严重）
                if (totalStock <= product.MinStockLevel)
                {
                    var existingAlert = _unitOfWork.StockAlertRepository
                        .FirstOrDefault(a => a.ProductId == product.ProductId 
                            && a.AlertType == "低库存" 
                            && !a.IsProcessed);

                    if (existingAlert == null)
                    {
                        var alert = new StockAlert
                        {
                            ProductId = product.ProductId,
                            AlertType = "低库存",
                            CurrentQuantity = totalStock,
                            AlertThreshold = product.MinStockLevel,
                            AlertMessage = $"商品 [{product.ProductName}] 库存严重不足！当前库存: {totalStock}，最低阈值: {product.MinStockLevel}",
                            IsProcessed = false,
                            CreateTime = DateTime.Now
                        };
                        _unitOfWork.StockAlertRepository.Add(alert);
                        alerts.Add(alert);
                    }
                }

                // 检查预警库存（二级：警告）
                if (totalStock <= product.WarningStockLevel && totalStock > product.MinStockLevel)
                {
                    var existingAlert = _unitOfWork.StockAlertRepository
                        .FirstOrDefault(a => a.ProductId == product.ProductId 
                            && a.AlertType == "预警库存" 
                            && !a.IsProcessed);

                    if (existingAlert == null)
                    {
                        var alert = new StockAlert
                        {
                            ProductId = product.ProductId,
                            AlertType = "预警库存",
                            CurrentQuantity = totalStock,
                            AlertThreshold = product.WarningStockLevel,
                            AlertMessage = $"商品 [{product.ProductName}] 库存达到预警水平。当前库存: {totalStock}，预警阈值: {product.WarningStockLevel}",
                            IsProcessed = false,
                            CreateTime = DateTime.Now
                        };
                        _unitOfWork.StockAlertRepository.Add(alert);
                        alerts.Add(alert);
                    }
                }

                // 检查最高库存预警（三级：超储）
                if (totalStock >= product.MaxStockLevel)
                {
                    var existingAlert = _unitOfWork.StockAlertRepository
                        .FirstOrDefault(a => a.ProductId == product.ProductId 
                            && a.AlertType == "高库存" 
                            && !a.IsProcessed);

                    if (existingAlert == null)
                    {
                        var alert = new StockAlert
                        {
                            ProductId = product.ProductId,
                            AlertType = "高库存",
                            CurrentQuantity = totalStock,
                            AlertThreshold = product.MaxStockLevel,
                            AlertMessage = $"商品 [{product.ProductName}] 库存超过最高阈值！当前库存: {totalStock}，最高阈值: {product.MaxStockLevel}",
                            IsProcessed = false,
                            CreateTime = DateTime.Now
                        };
                        _unitOfWork.StockAlertRepository.Add(alert);
                        alerts.Add(alert);
                    }
                }

                // 检查近效期预警（库存有有效期且即将到期）
                var expiringInventories = _unitOfWork.InventoryRepository
                    .Find(i => i.ProductId == product.ProductId && i.ExpiryDate.HasValue)
                    .Where(i => i.ExpiryDate.Value <= DateTime.Now.AddDays(30))
                    .ToList();

                if (expiringInventories.Any())
                {
                    var existingAlert = _unitOfWork.StockAlertRepository
                        .FirstOrDefault(a => a.ProductId == product.ProductId 
                            && a.AlertType == "近效期" 
                            && !a.IsProcessed);

                    if (existingAlert == null)
                    {
                        var alert = new StockAlert
                        {
                            ProductId = product.ProductId,
                            AlertType = "近效期",
                            CurrentQuantity = expiringInventories.Sum(i => i.Quantity),
                            AlertThreshold = 30,
                            AlertMessage = $"商品 [{product.ProductName}] 有 {expiringInventories.Sum(i => i.Quantity)} 件即将过期（30天内）",
                            IsProcessed = false,
                            CreateTime = DateTime.Now
                        };
                        _unitOfWork.StockAlertRepository.Add(alert);
                        alerts.Add(alert);
                    }
                }
            }

            _unitOfWork.SaveChanges();
            return alerts;
        }

        /// <summary>
        /// 获取未处理的预警列表
        /// </summary>
        public List<StockAlert> GetUnprocessedAlerts()
        {
            return _unitOfWork.StockAlertRepository.GetAll()
                .Include(a => a.Product)
                .Where(a => !a.IsProcessed)
                .OrderByDescending(a => a.CreateTime)
                .ToList();
        }

        /// <summary>
        /// 获取所有预警列表
        /// </summary>
        public List<StockAlert> GetAllAlerts(string alertType = null, bool? isProcessed = null, 
            DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _unitOfWork.StockAlertRepository.GetAll()
                .Include(a => a.Product);

            if (!string.IsNullOrEmpty(alertType))
            {
                query = query.Where(a => a.AlertType == alertType);
            }

            if (isProcessed.HasValue)
            {
                query = query.Where(a => a.IsProcessed == isProcessed.Value);
            }

            if (startDate.HasValue)
            {
                query = query.Where(a => a.CreateTime >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(a => a.CreateTime <= endDate.Value);
            }

            return query.OrderByDescending(a => a.CreateTime).ToList();
        }

        /// <summary>
        /// 处理预警
        /// </summary>
        public bool ProcessAlert(int alertId, int userId, string remark = "")
        {
            try
            {
                var alert = _unitOfWork.StockAlertRepository.GetById(alertId);
                if (alert == null)
                {
                    throw new Exception("预警不存在");
                }

                alert.IsProcessed = true;
                alert.ProcessTime = DateTime.Now;
                alert.ProcessBy = userId;
                
                _unitOfWork.StockAlertRepository.Update(alert);
                _unitOfWork.SaveChanges();

                // 记录操作日志
                _unitOfWork.OperationLogRepository.Add(new OperationLog
                {
                    UserId = userId,
                    ModuleName = "预警",
                    OperationType = "处理预警",
                    OperationContent = $"处理预警: {alert.AlertMessage}",
                    OperationTime = DateTime.Now,
                    IsSuccess = true,
                    Remark = remark
                });
                _unitOfWork.SaveChanges();

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 批量处理预警
        /// </summary>
        public bool BatchProcessAlerts(List<int> alertIds, int userId, string remark = "")
        {
            try
            {
                foreach (var alertId in alertIds)
                {
                    ProcessAlert(alertId, userId, remark);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 删除预警
        /// </summary>
        public bool DeleteAlert(int alertId)
        {
            try
            {
                var alert = _unitOfWork.StockAlertRepository.GetById(alertId);
                if (alert != null)
                {
                    _unitOfWork.StockAlertRepository.Delete(alert);
                    _unitOfWork.SaveChanges();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 获取预警统计
        /// </summary>
        public Dictionary<string, object> GetAlertStatistics()
        {
            var allAlerts = _unitOfWork.StockAlertRepository.GetAll();
            
            return new Dictionary<string, object>
            {
                ["TotalAlerts"] = allAlerts.Count(),
                ["UnprocessedAlerts"] = allAlerts.Count(a => !a.IsProcessed),
                ["ProcessedAlerts"] = allAlerts.Count(a => a.IsProcessed),
                ["LowStockAlerts"] = allAlerts.Count(a => a.AlertType == "低库存"),
                ["WarningAlerts"] = allAlerts.Count(a => a.AlertType == "预警库存"),
                ["HighStockAlerts"] = allAlerts.Count(a => a.AlertType == "高库存"),
                ["ExpiringAlerts"] = allAlerts.Count(a => a.AlertType == "近效期"),
                ["TodayAlerts"] = allAlerts.Count(a => a.CreateTime >= DateTime.Today),
                ["WeekAlerts"] = allAlerts.Count(a => a.CreateTime >= DateTime.Today.AddDays(-7))
            };
        }

        /// <summary>
        /// 获取预警趋势（按日期统计）
        /// </summary>
        public List<dynamic> GetAlertTrend(DateTime startDate, DateTime endDate)
        {
            var alerts = _unitOfWork.StockAlertRepository.GetAll()
                .Where(a => a.CreateTime >= startDate && a.CreateTime <= endDate)
                .GroupBy(a => new { Date = System.Data.Entity.DbFunctions.TruncateTime(a.CreateTime) })
                .Select(g => new
                {
                    Date = g.Key.Date,
                    Count = g.Count(),
                    LowStockCount = g.Count(a => a.AlertType == "低库存"),
                    WarningCount = g.Count(a => a.AlertType == "预警库存"),
                    HighStockCount = g.Count(a => a.AlertType == "高库存"),
                    ExpiringCount = g.Count(a => a.AlertType == "近效期")
                })
                .OrderBy(x => x.Date)
                .ToList<dynamic>();

            // 填充缺失日期
            var result = new List<dynamic>();
            var currentDate = startDate;
            
            while (currentDate <= endDate)
            {
                var dayData = alerts.FirstOrDefault(x => ((DateTime)x.Date).Date == currentDate.Date);
                result.Add(new
                {
                    Date = currentDate.ToString("yyyy-MM-dd"),
                    Count = dayData != null ? (int)dayData.Count : 0,
                    LowStockCount = dayData != null ? (int)dayData.LowStockCount : 0,
                    WarningCount = dayData != null ? (int)dayData.WarningCount : 0,
                    HighStockCount = dayData != null ? (int)dayData.HighStockCount : 0,
                    ExpiringCount = dayData != null ? (int)dayData.ExpiringCount : 0
                });
                currentDate = currentDate.AddDays(1);
            }

            return result;
        }

        /// <summary>
        /// 自动预警检查（定时任务）
        /// </summary>
        public void AutoCheckAlerts()
        {
            // 检查系统配置是否启用自动预警
            var config = _unitOfWork.SystemConfigRepository
                .FirstOrDefault(c => c.ConfigKey == "AUTO_WARN_ENABLED");

            if (config == null || config.ConfigValue != "true")
            {
                return;
            }

            // 执行预警检查
            var alerts = CheckAllStockAlerts();

            // 如果有新预警，可以发送通知（此处预留接口）
            if (alerts.Any())
            {
                // TODO: 实现邮件、短信或消息推送通知
            }
        }

        /// <summary>
        /// 获取预警列表（用于UI显示）
        /// </summary>
        public List<dynamic> GetAlertList()
        {
            return _unitOfWork.StockAlertRepository.GetAll()
                .Include(a => a.Product)
                .OrderByDescending(a => a.CreateTime)
                .Select(a => new
                {
                    a.AlertId,
                    ProductCode = a.Product.ProductCode,
                    ProductName = a.Product.ProductName,
                    a.AlertType,
                    a.CurrentQuantity,
                    a.AlertThreshold,
                    a.AlertMessage,
                    a.IsProcessed,
                    CreateTime = a.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ProcessTime = a.ProcessTime.HasValue ? a.ProcessTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : ""
                })
                .ToList<dynamic>();
        }

        /// <summary>
        /// 搜索预警
        /// </summary>
        public List<dynamic> SearchAlerts(bool? isProcessed, string alertType)
        {
            var query = _unitOfWork.StockAlertRepository.GetAll()
                .Include(a => a.Product);

            if (isProcessed.HasValue)
            {
                query = query.Where(a => a.IsProcessed == isProcessed.Value);
            }

            if (!string.IsNullOrEmpty(alertType) && alertType != "全部")
            {
                query = query.Where(a => a.AlertType == alertType);
            }

            return query.OrderByDescending(a => a.CreateTime)
                .Select(a => new
                {
                    a.AlertId,
                    ProductCode = a.Product.ProductCode,
                    ProductName = a.Product.ProductName,
                    a.AlertType,
                    a.CurrentQuantity,
                    a.AlertThreshold,
                    a.AlertMessage,
                    a.IsProcessed,
                    CreateTime = a.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    ProcessTime = a.ProcessTime.HasValue ? a.ProcessTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : ""
                })
                .ToList<dynamic>();
        }
    }
}
