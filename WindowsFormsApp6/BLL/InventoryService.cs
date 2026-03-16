using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using WindowsFormsApp6.Interfaces;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.BLL
{
    /// <summary>
    /// 库存业务逻辑服务
    /// </summary>
    public class InventoryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InventoryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// 获取库存汇总
        /// </summary>
        public List<dynamic> GetInventorySummary(int? productId = null, int? locationId = null,
            int? categoryId = null, string productKeyword = null, string locationKeyword = null)
        {
            var query = _unitOfWork.InventoryRepository.GetAll()
                .Include(i => i.Product.Category)
                .Include(i => i.Product)
                .Include(i => i.Location)
                .Include(i => i.Location.Zone)
                .AsQueryable();

            if (productId.HasValue)
            {
                query = query.Where(i => i.ProductId == productId.Value);
            }

            if (locationId.HasValue)
            {
                query = query.Where(i => i.LocationId == locationId.Value);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(i => i.Product.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrEmpty(productKeyword))
            {
                query = query.Where(i => i.Product.ProductCode.Contains(productKeyword) ||
                                       i.Product.ProductName.Contains(productKeyword) ||
                                       i.Product.BarCode.Contains(productKeyword));
            }

            if (!string.IsNullOrEmpty(locationKeyword))
            {
                query = query.Where(i => i.Location.LocationCode.Contains(locationKeyword));
            }

            var result = query.Select(i => new
            {
                i.InventoryId,
                i.ProductId,
                ProductCode = i.Product.ProductCode,
                ProductName = i.Product.ProductName,
                BarCode = i.Product.BarCode,
                CategoryName = i.Product.Category.CategoryName,
                i.Quantity,
                库存数量 = i.Quantity,
                i.Volume,
                体积_m3_ = i.Volume,
                i.Weight,
                重量_kg_ = i.Weight,
                InboundDate = i.InboundDate,
                ExpiryDate = i.ExpiryDate,
                i.BatchNumber,
                LocationCode = i.Location.LocationCode,
                ZoneName = i.Location.Zone.ZoneName,
                Unit = i.Product.Unit
            })
            .AsEnumerable()
            .Select(i => new
            {
                i.InventoryId,
                i.ProductId,
                i.ProductCode,
                i.ProductName,
                i.BarCode,
                i.CategoryName,
                i.Quantity,
                i.库存数量,
                i.Volume,
                i.体积_m3_,
                i.Weight,
                i.重量_kg_,
                InboundDate = i.InboundDate.ToString("yyyy-MM-dd"),
                ExpiryDate = i.ExpiryDate.HasValue ? i.ExpiryDate.Value.ToString("yyyy-MM-dd") : "",
                i.BatchNumber,
                i.LocationCode,
                i.ZoneName,
                i.Unit
            })
            .ToList<dynamic>();

            return result;
        }

        /// <summary>
        /// 获取商品库存统计
        /// </summary>
        public List<dynamic> GetProductInventorySummary()
        {
            return _unitOfWork.InventoryRepository.GetAll()
                .GroupBy(i => i.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    ProductCode = g.FirstOrDefault().Product.ProductCode,
                    ProductName = g.FirstOrDefault().Product.ProductName,
                    BarCode = g.FirstOrDefault().Product.BarCode,
                    CategoryName = g.FirstOrDefault().Product.Category.CategoryName,
                    TotalQuantity = g.Sum(i => i.Quantity),
                    TotalVolume = g.Sum(i => i.Volume),
                    TotalWeight = g.Sum(i => i.Weight),
                    Unit = g.FirstOrDefault().Product.Unit,
                    MinStockLevel = g.FirstOrDefault().Product.MinStockLevel,
                    WarningStockLevel = g.FirstOrDefault().Product.WarningStockLevel,
                    MaxStockLevel = g.FirstOrDefault().Product.MaxStockLevel,
                    StockStatus = g.Sum(i => i.Quantity) <= g.FirstOrDefault().Product.MinStockLevel ? "低库存" :
                                 g.Sum(i => i.Quantity) >= g.FirstOrDefault().Product.MaxStockLevel ? "高库存" : "正常"
                })
                .OrderBy(x => x.ProductCode)
                .ToList<dynamic>();
        }

        /// <summary>
        /// 获取库位占用情况
        /// </summary>
        public List<dynamic> GetLocationOccupancy(int? zoneId = null)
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
                l.LocationId,
                l.LocationCode,
                ZoneCode = l.Zone.ZoneCode,
                ZoneName = l.Zone.ZoneName,
                l.MaxVolume,
                l.MaxWeight,
                l.CurrentVolume,
                l.CurrentWeight,
                OccupiedVolumePercent = l.MaxVolume,
                OccupiedWeightPercent = l.MaxWeight,
                InventoryCount = l.Inventories.Count,
                IsEmpty = l.IsEmpty,
                IsLocked = l.IsLocked,
                OccupiedStatus = l.IsEmpty,
                HasVolume = l.MaxVolume > 0,
                HasWeight = l.MaxWeight > 0
            })
            .AsEnumerable()
            .Select(l => new
            {
                l.LocationId,
                l.LocationCode,
                l.ZoneCode,
                l.ZoneName,
                l.MaxVolume,
                l.MaxWeight,
                l.CurrentVolume,
                l.CurrentWeight,
                OccupiedVolumePercent = l.HasVolume ? (l.CurrentVolume / l.MaxVolume * 100).ToString("F2") + "%" : "0%",
                OccupiedWeightPercent = l.HasWeight ? (l.CurrentWeight / l.MaxWeight * 100).ToString("F2") + "%" : "0%",
                l.InventoryCount,
                l.IsEmpty,
                l.IsLocked,
                OccupiedStatus = l.IsEmpty ? "空闲" : l.IsLocked ? "锁定" : "占用"
            })
            .ToList<dynamic>();
        }

        /// <summary>
        /// 获取库存流水
        /// </summary>
        public List<dynamic> GetInventoryFlow(int? productId = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var inboundDetails = _unitOfWork.InboundDetailRepository.GetAll()
                .Include(d => d.Product)
                .Include(d => d.InboundOrder)
                .Where(d => !productId.HasValue || d.ProductId == productId.Value)
                .Where(d => !startDate.HasValue || d.InboundOrder.CreateTime >= startDate.Value)
                .Where(d => !endDate.HasValue || d.InboundOrder.CreateTime <= endDate.Value)
                .Select(d => new
                {
                    OperationType = "入库",
                    ProductCode = d.Product.ProductCode,
                    ProductName = d.Product.ProductName,
                    Quantity = d.Quantity,
                    Amount = d.Amount,
                    OrderNo = d.InboundOrder.OrderNo,
                    OperationTime = d.InboundOrder.CreateTime,
                    BatchNumber = d.BatchNumber
                });

            var outboundDetails = _unitOfWork.OutboundDetailRepository.GetAll()
                .Include(d => d.Product)
                .Include(d => d.OutboundOrder)
                .Where(d => !productId.HasValue || d.ProductId == productId.Value)
                .Where(d => !startDate.HasValue || d.OutboundOrder.CreateTime >= startDate.Value)
                .Where(d => !endDate.HasValue || d.OutboundOrder.CreateTime <= endDate.Value)
                .Select(d => new
                {
                    OperationType = "出库",
                    ProductCode = d.Product.ProductCode,
                    ProductName = d.Product.ProductName,
                    Quantity = -d.OutboundQuantity,
                    Amount = d.Amount,
                    OrderNo = d.OutboundOrder.OrderNo,
                    OperationTime = d.OutboundOrder.CreateTime,
                    BatchNumber = d.BatchNumber
                });

            return inboundDetails.Concat(outboundDetails)
                .OrderByDescending(x => x.OperationTime)
                .AsEnumerable()
                .Select(x => new
                {
                    x.OperationType,
                    x.ProductCode,
                    x.ProductName,
                    x.Quantity,
                    x.Amount,
                    x.OrderNo,
                    OperationTime = x.OperationTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    x.BatchNumber
                })
                .ToList<dynamic>();
        }

        /// <summary>
        /// 获取库存快照（某时间点的库存）
        /// </summary>
        public List<dynamic> GetInventorySnapshot(DateTime snapshotDate)
        {
            var inboundSum = _unitOfWork.InboundDetailRepository.GetAll()
                .Include(d => d.InboundOrder)
                .Where(d => d.InboundOrder.OrderDate <= snapshotDate)
                .GroupBy(d => d.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(d => d.Quantity) });

            var outboundSum = _unitOfWork.OutboundDetailRepository.GetAll()
                .Include(d => d.OutboundOrder)
                .Where(d => d.OutboundOrder.OrderDate <= snapshotDate)
                .GroupBy(d => d.ProductId)
                .Select(g => new { ProductId = g.Key, Quantity = g.Sum(d => d.OutboundQuantity) });

            return inboundSum.Concat(outboundSum)
                .GroupBy(x => x.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Quantity = g.Where(x => x.Quantity > 0).Sum(x => x.Quantity) - 
                              g.Where(x => x.Quantity < 0).Sum(x => Math.Abs(x.Quantity))
                })
                .Join(_unitOfWork.ProductRepository.GetAll(),
                    inv => inv.ProductId,
                    p => p.ProductId,
                    (inv, p) => new
                    {
                        p.ProductCode,
                        p.ProductName,
                        inv.Quantity,
                        Unit = p.Unit
                    })
                .ToList<dynamic>();
        }

        /// <summary>
        /// 盘点库存
        /// </summary>
        public Dictionary<string, object> InventoryCheck(List<InventoryCheckItem> checkItems, int checkUserId)
        {
            var result = new Dictionary<string, object>
            {
                ["TotalItems"] = checkItems.Count,
                ["MatchItems"] = 0,
                ["ErrorItems"] = 0,
                ["LossItems"] = 0,
                ["GainItems"] = 0,
                ["Details"] = new List<dynamic>()
            };

            var details = (List<dynamic>)result["Details"];

            foreach (var item in checkItems)
            {
                var actualStock = _unitOfWork.InventoryRepository
                    .Find(i => i.ProductId == item.ProductId && i.LocationId == item.LocationId)
                    .Sum(i => i.Quantity);

                var diff = item.CheckQuantity - actualStock;

                if (diff == 0)
                {
                    result["MatchItems"] = (int)result["MatchItems"] + 1;
                }
                else if (diff < 0)
                {
                    result["LossItems"] = (int)result["LossItems"] + 1;
                    result["ErrorItems"] = (int)result["ErrorItems"] + 1;
                }
                else
                {
                    result["GainItems"] = (int)result["GainItems"] + 1;
                    result["ErrorItems"] = (int)result["ErrorItems"] + 1;
                }

                var product = _unitOfWork.ProductRepository.GetById(item.ProductId);
                var location = _unitOfWork.LocationRepository.GetById(item.LocationId);

                details.Add(new
                {
                    product.ProductCode,
                    product.ProductName,
                    LocationCode = location.LocationCode,
                    ActualStock = actualStock,
                    CheckQuantity = item.CheckQuantity,
                    Difference = diff,
                    Status = diff == 0 ? "正常" : diff < 0 ? "盘亏" : "盘盈"
                });
            }

            // 记录盘点日志
            _unitOfWork.OperationLogRepository.Add(new OperationLog
            {
                UserId = checkUserId,
                ModuleName = "库存",
                OperationType = "库存盘点",
                OperationContent = $"完成库存盘点，共{checkItems.Count}项",
                OperationTime = DateTime.Now,
                IsSuccess = true
            });

            _unitOfWork.SaveChanges();

            return result;
        }

        /// <summary>
        /// 获取待预警商品列表
        /// </summary>
        public List<dynamic> GetWarningProducts()
        {
            return _unitOfWork.InventoryRepository.GetAll()
                .GroupBy(i => i.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    ProductCode = g.FirstOrDefault().Product.ProductCode,
                    ProductName = g.FirstOrDefault().Product.ProductName,
                    TotalQuantity = g.Sum(i => i.Quantity),
                    MinStockLevel = g.FirstOrDefault().Product.MinStockLevel,
                    WarningStockLevel = g.FirstOrDefault().Product.WarningStockLevel,
                    MaxStockLevel = g.FirstOrDefault().Product.MaxStockLevel
                })
                .Where(x => x.TotalQuantity <= x.WarningStockLevel || x.TotalQuantity >= x.MaxStockLevel)
                .OrderBy(x => x.TotalQuantity)
                .Select(x => new
                {
                    x.ProductCode,
                    x.ProductName,
                    x.TotalQuantity,
                    x.MinStockLevel,
                    x.WarningStockLevel,
                    x.MaxStockLevel,
                    Status = x.TotalQuantity <= x.MinStockLevel ? "严重不足" :
                             x.TotalQuantity <= x.WarningStockLevel ? "预警" :
                             x.TotalQuantity >= x.MaxStockLevel ? "超储" : "正常"
                })
                .ToList<dynamic>();
        }

        /// <summary>
        /// 获取库存列表（用于UI显示）
        /// </summary>
        public List<dynamic> GetInventoryList()
        {
            return _unitOfWork.InventoryRepository.GetAll()
                .Include(i => i.Product)
                .Include(i => i.Location)
                .Include(i => i.Product.Category)
                .Select(i => new
                {
                    i.InventoryId,
                    ProductCode = i.Product.ProductCode,
                    ProductName = i.Product.ProductName,
                    CategoryName = i.Product.Category.CategoryName,
                    LocationCode = i.Location.LocationCode,
                    i.Quantity,
                    Unit = i.Product.Unit,
                    i.Volume,
                    i.Weight,
                    InboundDate = i.InboundDate,
                    ExpiryDate = i.ExpiryDate,
                    i.BatchNumber
                })
                .AsEnumerable()
                .Select(i => new
                {
                    i.InventoryId,
                    i.ProductCode,
                    i.ProductName,
                    i.CategoryName,
                    i.LocationCode,
                    i.Quantity,
                    i.Unit,
                    i.Volume,
                    i.Weight,
                    InboundDate = i.InboundDate.ToString("yyyy-MM-dd"),
                    ExpiryDate = i.ExpiryDate.HasValue ? i.ExpiryDate.Value.ToString("yyyy-MM-dd") : "",
                    i.BatchNumber
                })
                .ToList<dynamic>();
        }

        /// <summary>
        /// 搜索库存
        /// </summary>
        public List<dynamic> SearchInventory(string product, string category, string location, string stockLevel)
        {
            var query = _unitOfWork.InventoryRepository.GetAll()
                .Include(i => i.Product)
                .Include(i => i.Location)
                .Include(i => i.Product.Category);

            if (!string.IsNullOrEmpty(product))
            {
                query = query.Where(i => i.Product.ProductCode.Contains(product) ||
                                        i.Product.ProductName.Contains(product));
            }

            if (!string.IsNullOrEmpty(category) && category != "全部")
            {
                query = query.Where(i => i.Product.Category.CategoryName == category);
            }

            if (!string.IsNullOrEmpty(location))
            {
                query = query.Where(i => i.Location.LocationCode.Contains(location));
            }

            // 按商品分组后再过滤库存状态
            var groupedQuery = query.GroupBy(i => i.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    ProductCode = g.FirstOrDefault().Product.ProductCode,
                    ProductName = g.FirstOrDefault().Product.ProductName,
                    CategoryName = g.FirstOrDefault().Product.Category.CategoryName,
                    TotalQuantity = g.Sum(i => i.Quantity),
                    MinStockLevel = g.FirstOrDefault().Product.MinStockLevel,
                    WarningStockLevel = g.FirstOrDefault().Product.WarningStockLevel,
                    MaxStockLevel = g.FirstOrDefault().Product.MaxStockLevel
                });

            if (!string.IsNullOrEmpty(stockLevel) && stockLevel != "全部")
            {
                if (stockLevel == "低库存")
                {
                    groupedQuery = groupedQuery.Where(x => x.TotalQuantity <= x.MinStockLevel);
                }
                else if (stockLevel == "正常")
                {
                    groupedQuery = groupedQuery.Where(x => x.TotalQuantity > x.WarningStockLevel &&
                                                          x.TotalQuantity < x.MaxStockLevel);
                }
                else if (stockLevel == "高库存")
                {
                    groupedQuery = groupedQuery.Where(x => x.TotalQuantity >= x.MaxStockLevel);
                }
            }

            return groupedQuery.ToList<dynamic>();
        }
    }

    /// <summary>
    /// 库存盘点项
    /// </summary>
    public class InventoryCheckItem
    {
        public int ProductId { get; set; }
        public int LocationId { get; set; }
        public int CheckQuantity { get; set; }
    }
}
