using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using OfficeOpenXml;
using WindowsFormsApp6.Interfaces;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.BLL
{
    /// <summary>
    /// 报表业务逻辑服务
    /// </summary>
    public class ReportService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReportService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            
            // 设置EPPlus许可证上下文
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        #region 入库报表
        /// <summary>
        /// 生成入库明细报表
        /// </summary>
        public List<dynamic> GetInboundReport(DateTime? startDate = null, DateTime? endDate = null, 
            string orderType = null, int? productId = null)
        {
            var query = _unitOfWork.InboundOrderRepository.GetAll()
                .Include(o => o.Details.Select(d => d.Product))
                .AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(o => o.OrderDate <= endDate.Value);
            }

            if (!string.IsNullOrEmpty(orderType))
            {
                query = query.Where(o => o.OrderType == orderType);
            }

            var orders = query.ToList();
            var result = new List<dynamic>();

            foreach (var order in orders)
            {
                foreach (var detail in order.Details)
                {
                    if (productId.HasValue && detail.ProductId != productId.Value)
                        continue;

                    result.Add(new
                    {
                        订单编号 = order.OrderNo,
                        订单类型 = order.OrderType,
                        订单日期 = order.OrderDate.ToString("yyyy-MM-dd"),
                        供应商 = order.SupplierName,
                        商品编码 = detail.Product.ProductCode,
                        商品名称 = detail.Product.ProductName,
                        条码 = detail.Product.BarCode,
                        规格 = detail.Product.Specification,
                        单位 = detail.Product.Unit,
                        入库数量 = detail.Quantity,
                        单价 = detail.UnitPrice.ToString("F2"),
                        金额 = detail.Amount.ToString("F2"),
                        库位 = detail.Location != null ? detail.Location.LocationCode : "",
                        批次号 = detail.BatchNumber,
                        有效期 = detail.ExpiryDate.HasValue ? detail.ExpiryDate.Value.ToString("yyyy-MM-dd") : "",
                        状态 = order.Status,
                        备注 = order.Remark
                    });
                }
            }

            return result;
        }

        /// <summary>
        /// 导出入库报表到Excel
        /// </summary>
        public string ExportInboundReport(DateTime? startDate = null, DateTime? endDate = null, 
            string orderType = null, int? productId = null, string filePath = null)
        {
            var data = GetInboundReport(startDate, endDate, orderType, productId);
            
            if (string.IsNullOrEmpty(filePath))
            {
                filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), 
                    $"入库报表_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }

            return ExportToExcel(data, "入库明细", filePath);
        }
        #endregion

        #region 出库报表
        /// <summary>
        /// 生成出库明细报表
        /// </summary>
        public List<dynamic> GetOutboundReport(DateTime? startDate = null, DateTime? endDate = null, 
            string orderType = null, int? productId = null)
        {
            var query = _unitOfWork.OutboundOrderRepository.GetAll()
                .Include(o => o.Details.Select(d => d.Product))
                .AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(o => o.OrderDate <= endDate.Value);
            }

            if (!string.IsNullOrEmpty(orderType))
            {
                query = query.Where(o => o.OrderType == orderType);
            }

            var orders = query.ToList();
            var result = new List<dynamic>();

            foreach (var order in orders)
            {
                foreach (var detail in order.Details)
                {
                    if (productId.HasValue && detail.ProductId != productId.Value)
                        continue;

                    result.Add(new
                    {
                        订单编号 = order.OrderNo,
                        订单类型 = order.OrderType,
                        订单日期 = order.OrderDate.ToString("yyyy-MM-dd"),
                        客户 = order.CustomerName,
                        商品编码 = detail.Product.ProductCode,
                        商品名称 = detail.Product.ProductName,
                        条码 = detail.Product.BarCode,
                        规格 = detail.Product.Specification,
                        单位 = detail.Product.Unit,
                        出库数量 = detail.OutboundQuantity,
                        单价 = detail.UnitPrice.ToString("F2"),
                        金额 = detail.Amount.ToString("F2"),
                        库位 = detail.Location != null ? detail.Location.LocationCode : "",
                        批次号 = detail.BatchNumber,
                        状态 = order.Status,
                        备注 = order.Remark
                    });
                }
            }

            return result;
        }

        /// <summary>
        /// 导出出库报表到Excel
        /// </summary>
        public string ExportOutboundReport(DateTime? startDate = null, DateTime? endDate = null, 
            string orderType = null, int? productId = null, string filePath = null)
        {
            var data = GetOutboundReport(startDate, endDate, orderType, productId);
            
            if (string.IsNullOrEmpty(filePath))
            {
                filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), 
                    $"出库报表_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }

            return ExportToExcel(data, "出库明细", filePath);
        }
        #endregion

        #region 库存报表
        /// <summary>
        /// 生成库存汇总报表
        /// </summary>
        public List<dynamic> GetInventorySummaryReport(int? productId = null, int? categoryId = null)
        {
            var query = _unitOfWork.InventoryRepository.GetAll()
                .Include(i => i.Product)
                .Include(i => i.Product.Category)
                .AsQueryable();

            if (productId.HasValue)
            {
                query = query.Where(i => i.ProductId == productId.Value);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(i => i.Product.CategoryId == categoryId.Value);
            }

            var result = query.GroupBy(i => i.ProductId)
                .Select(g => new
                {
                    商品编码 = g.FirstOrDefault().Product.ProductCode,
                    商品名称 = g.FirstOrDefault().Product.ProductName,
                    分类 = g.FirstOrDefault().Product.Category.CategoryName,
                    条码 = g.FirstOrDefault().Product.BarCode,
                    单位 = g.FirstOrDefault().Product.Unit,
                    规格 = g.FirstOrDefault().Product.Specification,
                    当前库存 = g.Sum(i => i.Quantity),
                    最低库存 = g.FirstOrDefault().Product.MinStockLevel,
                    预警库存 = g.FirstOrDefault().Product.WarningStockLevel,
                    最高库存 = g.FirstOrDefault().Product.MaxStockLevel,
                    总体积 = g.Sum(i => i.Volume).ToString("F2"),
                    总重量 = g.Sum(i => i.Weight).ToString("F2"),
                    库存状态 = g.Sum(i => i.Quantity) <= g.FirstOrDefault().Product.MinStockLevel ? "严重不足" :
                                 g.Sum(i => i.Quantity) <= g.FirstOrDefault().Product.WarningStockLevel ? "预警" :
                                 g.Sum(i => i.Quantity) >= g.FirstOrDefault().Product.MaxStockLevel ? "超储" : "正常"
                })
                .OrderBy(x => x.商品编码)
                .ToList<dynamic>();

            return result;
        }

        /// <summary>
        /// 导出库存汇总报表到Excel
        /// </summary>
        public string ExportInventorySummaryReport(int? productId = null, int? categoryId = null, string filePath = null)
        {
            var data = GetInventorySummaryReport(productId, categoryId);
            
            if (string.IsNullOrEmpty(filePath))
            {
                filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), 
                    $"库存汇总报表_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }

            return ExportToExcel(data, "库存汇总", filePath);
        }

        /// <summary>
        /// 生成库存流水报表
        /// </summary>
        public List<dynamic> GetInventoryFlowReport(DateTime? startDate = null, DateTime? endDate = null, 
            int? productId = null)
        {
            var inboundDetails = _unitOfWork.InboundDetailRepository.GetAll()
                .Include(d => d.Product)
                .Include(d => d.InboundOrder)
                .Where(d => !startDate.HasValue || d.InboundOrder.OrderDate >= startDate.Value)
                .Where(d => !endDate.HasValue || d.InboundOrder.OrderDate <= endDate.Value)
                .Where(d => !productId.HasValue || d.ProductId == productId.Value)
                .Select(d => new
                {
                    日期 = d.InboundOrder.OrderDate,
                    类型 = "入库",
                    订单编号 = d.InboundOrder.OrderNo,
                    商品编码 = d.Product.ProductCode,
                    商品名称 = d.Product.ProductName,
                    数量 = d.Quantity,
                    金额 = d.Amount,
                    批次号 = d.BatchNumber
                });

            var outboundDetails = _unitOfWork.OutboundDetailRepository.GetAll()
                .Include(d => d.Product)
                .Include(d => d.OutboundOrder)
                .Where(d => !startDate.HasValue || d.OutboundOrder.OrderDate >= startDate.Value)
                .Where(d => !endDate.HasValue || d.OutboundOrder.OrderDate <= endDate.Value)
                .Where(d => !productId.HasValue || d.ProductId == productId.Value)
                .Select(d => new
                {
                    日期 = d.OutboundOrder.OrderDate,
                    类型 = "出库",
                    订单编号 = d.OutboundOrder.OrderNo,
                    商品编码 = d.Product.ProductCode,
                    商品名称 = d.Product.ProductName,
                    数量 = -d.OutboundQuantity,
                    金额 = d.Amount,
                    批次号 = d.BatchNumber
                });

            return inboundDetails.Concat(outboundDetails)
                .OrderByDescending(x => x.日期)
                .Select(x => new
                {
                    日期 = x.日期.ToString("yyyy-MM-dd"),
                    x.类型,
                    x.订单编号,
                    x.商品编码,
                    x.商品名称,
                    数量 = x.数量,
                    金额 = x.金额.ToString("F2"),
                    x.批次号
                })
                .ToList<dynamic>();
        }

        /// <summary>
        /// 导出库存流水报表到Excel
        /// </summary>
        public string ExportInventoryFlowReport(DateTime? startDate = null, DateTime? endDate = null, 
            int? productId = null, string filePath = null)
        {
            var data = GetInventoryFlowReport(startDate, endDate, productId);
            
            if (string.IsNullOrEmpty(filePath))
            {
                filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), 
                    $"库存流水报表_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }

            return ExportToExcel(data, "库存流水", filePath);
        }
        #endregion

        #region 预警报表
        /// <summary>
        /// 生成库存预警报表
        /// </summary>
        public List<dynamic> GetAlertReport(string alertType = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _unitOfWork.StockAlertRepository.GetAll()
                .Include(a => a.Product)
                .AsQueryable();

            if (!string.IsNullOrEmpty(alertType))
            {
                query = query.Where(a => a.AlertType == alertType);
            }

            if (startDate.HasValue)
            {
                query = query.Where(a => a.CreateTime >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(a => a.CreateTime <= endDate.Value);
            }

            return query.Select(a => new
            {
                预警ID = a.AlertId,
                商品编码 = a.Product.ProductCode,
                商品名称 = a.Product.ProductName,
                条码 = a.Product.BarCode,
                预警类型 = a.AlertType,
                当前库存 = a.CurrentQuantity,
                预警阈值 = a.AlertThreshold,
                预警消息 = a.AlertMessage,
                是否已处理 = a.IsProcessed ? "已处理" : "未处理",
                创建时间 = a.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                处理时间 = a.ProcessTime.HasValue ? a.ProcessTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                处理人 = a.ProcessBy.ToString()
            })
            .OrderByDescending(a => a.创建时间)
            .ToList<dynamic>();
        }

        /// <summary>
        /// 导出预警报表到Excel
        /// </summary>
        public string ExportAlertReport(string alertType = null, DateTime? startDate = null, 
            DateTime? endDate = null, string filePath = null)
        {
            var data = GetAlertReport(alertType, startDate, endDate);
            
            if (string.IsNullOrEmpty(filePath))
            {
                filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), 
                    $"库存预警报表_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }

            return ExportToExcel(data, "库存预警", filePath);
        }
        #endregion

        #region 库位报表
        /// <summary>
        /// 生成库位占用报表
        /// </summary>
        public List<dynamic> GetLocationReport(int? zoneId = null)
        {
            var query = _unitOfWork.LocationRepository.GetAll()
                .Include(l => l.Zone)
                .Include(l => l.Inventories)
                .AsQueryable();

            if (zoneId.HasValue)
            {
                query = query.Where(l => l.ZoneId == zoneId.Value);
            }

            return query.Select(l => new
            {
                库位编码 = l.LocationCode,
                区域编码 = l.Zone.ZoneCode,
                区域名称 = l.Zone.ZoneName,
                最大体积 = l.MaxVolume,
                最大重量 = l.MaxWeight,
                当前体积 = l.CurrentVolume,
                当前重量 = l.CurrentWeight,
                体积利用率 = l.MaxVolume > 0 ? (l.CurrentVolume / l.MaxVolume * 100).ToString("F2") + "%" : "0%",
                重量利用率 = l.MaxWeight > 0 ? (l.CurrentWeight / l.MaxWeight * 100).ToString("F2") + "%" : "0%",
                库存数量 = l.Inventories.Count,
                占用状态 = l.IsEmpty ? "空闲" : l.IsLocked ? "锁定" : "占用",
                库位类型 = l.LocationType
            })
            .OrderBy(x => x.库位编码)
            .ToList<dynamic>();
        }

        /// <summary>
        /// 导出库位报表到Excel
        /// </summary>
        public string ExportLocationReport(int? zoneId = null, string filePath = null)
        {
            var data = GetLocationReport(zoneId);
            
            if (string.IsNullOrEmpty(filePath))
            {
                filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), 
                    $"库位占用报表_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }

            return ExportToExcel(data, "库位占用", filePath);
        }
        #endregion

        #region 销售报表
        /// <summary>
        /// 生成商品销售报表
        /// </summary>
        public List<dynamic> GetSalesReport(DateTime? startDate = null, DateTime? endDate = null, 
            int? productId = null)
        {
            var query = _unitOfWork.OutboundOrderRepository.GetAll()
                .Include(o => o.Details.Select(d => d.Product))
                .AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(o => o.OrderDate <= endDate.Value);
            }

            var orders = query.Where(o => o.Status == "已完成").ToList();
            var result = new List<dynamic>();

            foreach (var order in orders)
            {
                foreach (var detail in order.Details)
                {
                    if (productId.HasValue && detail.ProductId != productId.Value)
                        continue;

                    result.Add(new
                    {
                        订单编号 = order.OrderNo,
                        订单类型 = order.OrderType,
                        订单日期 = order.OrderDate.ToString("yyyy-MM-dd"),
                        客户 = order.CustomerName,
                        商品编码 = detail.Product.ProductCode,
                        商品名称 = detail.Product.ProductName,
                        规格 = detail.Product.Specification,
                        单位 = detail.Product.Unit,
                        销售数量 = detail.OutboundQuantity,
                        单价 = detail.UnitPrice.ToString("F2"),
                        销售金额 = detail.Amount.ToString("F2")
                    });
                }
            }

            return result;
        }

        /// <summary>
        /// 导出销售报表到Excel
        /// </summary>
        public string ExportSalesReport(DateTime? startDate = null, DateTime? endDate = null, 
            int? productId = null, string filePath = null)
        {
            var data = GetSalesReport(startDate, endDate, productId);
            
            if (string.IsNullOrEmpty(filePath))
            {
                filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), 
                    $"商品销售报表_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }

            return ExportToExcel(data, "商品销售", filePath);
        }
        #endregion

        #region 操作日志报表
        /// <summary>
        /// 生成操作日志报表
        /// </summary>
        public List<dynamic> GetOperationLogReport(DateTime? startDate = null, DateTime? endDate = null, 
            string moduleName = null, string operationType = null)
        {
            var query = _unitOfWork.OperationLogRepository.GetAll()
                .AsQueryable();

            if (startDate.HasValue)
            {
                query = query.Where(l => l.OperationTime >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(l => l.OperationTime <= endDate.Value);
            }

            if (!string.IsNullOrEmpty(moduleName))
            {
                query = query.Where(l => l.ModuleName == moduleName);
            }

            if (!string.IsNullOrEmpty(operationType))
            {
                query = query.Where(l => l.OperationType == operationType);
            }

            return query.Select(l => new
            {
                日志ID = l.LogId,
                用户ID = l.UserId,
                模块名称 = l.ModuleName,
                操作类型 = l.OperationType,
                操作内容 = l.OperationContent,
                操作时间 = l.OperationTime.ToString("yyyy-MM-dd HH:mm:ss"),
                IP地址 = l.IP,
                是否成功 = l.IsSuccess ? "成功" : "失败",
                备注 = l.Remark
            })
            .OrderByDescending(l => l.操作时间)
            .ToList<dynamic>();
        }

        /// <summary>
        /// 导出操作日志报表到Excel
        /// </summary>
        public string ExportOperationLogReport(DateTime? startDate = null, DateTime? endDate = null, 
            string moduleName = null, string operationType = null, string filePath = null)
        {
            var data = GetOperationLogReport(startDate, endDate, moduleName, operationType);
            
            if (string.IsNullOrEmpty(filePath))
            {
                filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), 
                    $"操作日志报表_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
            }

            return ExportToExcel(data, "操作日志", filePath);
        }
        #endregion

        #region Excel导出通用方法
        /// <summary>
        /// 导出到Excel（通用方法）
        /// </summary>
        private string ExportToExcel(List<dynamic> data, string sheetName, string filePath)
        {
            if (!data.Any())
            {
                throw new Exception("没有数据可导出");
            }

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add(sheetName);

                // 获取动态对象的属性
                var firstItem = data[0];
                var properties = firstItem.GetType().GetProperties();

                // 写入表头
                for (int i = 0; i < properties.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = properties[i].Name;
                    worksheet.Cells[1, i + 1].Style.Font.Bold = true;
                }

                // 写入数据
                for (int row = 0; row < data.Count; row++)
                {
                    var item = data[row];
                    var itemProperties = item.GetType().GetProperties();

                    for (int col = 0; col < itemProperties.Length; col++)
                    {
                        worksheet.Cells[row + 2, col + 1].Value = itemProperties[col].GetValue(item);
                    }
                }

                // 自动调整列宽
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // 保存文件
                var fileInfo = new FileInfo(filePath);
                package.SaveAs(fileInfo);

                return filePath;
            }
        }
        #endregion
    }
}
