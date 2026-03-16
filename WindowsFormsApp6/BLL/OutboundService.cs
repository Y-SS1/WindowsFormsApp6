using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using WindowsFormsApp6.Interfaces;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.BLL
{
    /// <summary>
    /// 出库业务逻辑服务 - 实现FIFO出库策略
    /// </summary>
    public class OutboundService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OutboundService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// 创建出库单
        /// </summary>
        public OutboundOrder CreateOutboundOrder(OutboundOrder order, List<OutboundDetail> details)
        {
            try
            {
                _unitOfWork.BeginTransaction();

                // 检查单号是否已存在
                if (_unitOfWork.OutboundOrderRepository.Exists(o => o.OrderNo == order.OrderNo))
                {
                    throw new Exception("出库单号已存在");
                }

                // 检查库存是否充足
                foreach (var detail in details)
                {
                    var totalStock = _unitOfWork.InventoryRepository
                        .Find(i => i.ProductId == detail.ProductId)
                        .Sum(i => i.Quantity);

                    if (totalStock < detail.Quantity)
                    {
                        var product = _unitOfWork.ProductRepository.GetById(detail.ProductId);
                        throw new Exception($"商品 {product.ProductName} 库存不足，当前库存: {totalStock}，需求: {detail.Quantity}");
                    }
                }

                // 设置默认值
                order.CreateTime = DateTime.Now;
                order.Status = "待审核";
                order.OutboundOrderId = 0;

                // 添加出库单
                _unitOfWork.OutboundOrderRepository.Add(order);

                // 添加出库单明细
                foreach (var detail in details)
                {
                    detail.OutboundOrderId = order.OutboundOrderId;
                    detail.OutboundQuantity = 0;
                    detail.ScanQuantity = 0;
                }

                _unitOfWork.OutboundDetailRepository.AddRange(details);
                _unitOfWork.SaveChanges();

                // 更新明细的外键
                foreach (var detail in details)
                {
                    detail.OutboundOrderId = order.OutboundOrderId;
                }
                _unitOfWork.SaveChanges();

                _unitOfWork.Commit();
                return order;
            }
            catch
            {
                _unitOfWork.Rollback();
                throw;
            }
        }

        /// <summary>
        /// 审核出库单
        /// </summary>
        public bool AuditOutboundOrder(int orderId, int auditorId)
        {
            try
            {
                _unitOfWork.BeginTransaction();

                var order = _unitOfWork.OutboundOrderRepository.GetById(orderId);
                if (order == null)
                {
                    throw new Exception("出库单不存在");
                }

                if (order.Status != "待审核")
                {
                    throw new Exception("出库单状态不允许审核");
                }

                order.Status = "已审核";
                order.AuditTime = DateTime.Now;
                order.AuditorId = auditorId;

                _unitOfWork.OutboundOrderRepository.Update(order);
                _unitOfWork.SaveChanges();

                _unitOfWork.Commit();
                return true;
            }
            catch
            {
                _unitOfWork.Rollback();
                throw;
            }
        }

        /// <summary>
        /// 分配出库商品（FIFO策略）
        /// </summary>
        public bool AllocateOutboundItems(int orderId)
        {
            try
            {
                _unitOfWork.BeginTransaction();

                var order = _unitOfWork.OutboundOrderRepository.GetById(orderId);
                if (order == null)
                {
                    throw new Exception("出库单不存在");
                }

                if (order.Status != "已审核")
                {
                    throw new Exception("出库单未审核");
                }

                var details = _unitOfWork.OutboundDetailRepository
                    .Find(d => d.OutboundOrderId == orderId).ToList();

                foreach (var detail in details)
                {
                    // FIFO：按入库时间升序获取库存
                    var inventories = _unitOfWork.InventoryRepository
                        .Find(i => i.ProductId == detail.ProductId && i.Quantity > 0)
                        .OrderBy(i => i.InboundDate)
                        .ToList();

                    int remainingQuantity = detail.Quantity;

                    foreach (var inventory in inventories)
                    {
                        if (remainingQuantity <= 0)
                            break;

                        int outboundQty = Math.Min(inventory.Quantity, remainingQuantity);

                        // 创建出库明细关联
                        detail.InventoryId = inventory.InventoryId;
                        detail.LocationId = inventory.LocationId;
                        detail.OutboundQuantity = outboundQty;
                        detail.BatchNumber = inventory.BatchNumber;

                        remainingQuantity -= outboundQty;
                        _unitOfWork.OutboundDetailRepository.Update(detail);
                    }

                    if (remainingQuantity > 0)
                    {
                        var product = _unitOfWork.ProductRepository.GetById(detail.ProductId);
                        throw new Exception($"商品 {product.ProductName} 库存不足");
                    }
                }

                order.Status = "已分配";
                _unitOfWork.OutboundOrderRepository.Update(order);
                _unitOfWork.SaveChanges();

                _unitOfWork.Commit();
                return true;
            }
            catch
            {
                _unitOfWork.Rollback();
                throw;
            }
        }

        /// <summary>
        /// 扫码出库
        /// </summary>
        public bool ScanOutboundDetail(int detailId, string barCode, int quantity)
        {
            try
            {
                _unitOfWork.BeginTransaction();

                var detail = _unitOfWork.OutboundDetailRepository.GetAll()
                    .Include(d => d.Product)
                    .FirstOrDefault(d => d.DetailId == detailId);
                if (detail == null)
                {
                    throw new Exception("出库明细不存在");
                }

                // 验证条码
                if (detail.Product.BarCode != barCode)
                {
                    throw new Exception("条码不匹配");
                }

                detail.ScanQuantity += quantity;
                detail.BarCode = barCode;
                detail.ScanTime = DateTime.Now;

                if (detail.ScanQuantity > detail.OutboundQuantity)
                {
                    throw new Exception("扫码数量超过出库数量");
                }

                _unitOfWork.OutboundDetailRepository.Update(detail);
                _unitOfWork.SaveChanges();

                _unitOfWork.Commit();
                return true;
            }
            catch
            {
                _unitOfWork.Rollback();
                throw;
            }
        }

        /// <summary>
        /// 确认出库（扣减库存）
        /// </summary>
        public bool ConfirmOutbound(int orderId)
        {
            try
            {
                _unitOfWork.BeginTransaction();

                var order = _unitOfWork.OutboundOrderRepository.GetById(orderId);
                if (order == null)
                {
                    throw new Exception("出库单不存在");
                }

                if (order.Status != "已分配")
                {
                    throw new Exception("出库单未分配");
                }

                var details = _unitOfWork.OutboundDetailRepository
                    .Find(d => d.OutboundOrderId == orderId).ToList();

                foreach (var detail in details)
                {
                    // 检查扫码数量
                    if (detail.ScanQuantity < detail.OutboundQuantity)
                    {
                        throw new Exception($"商品 {detail.Product.ProductName} 扫码数量不足");
                    }

                    // 扣减库存
                    var inventory = _unitOfWork.InventoryRepository.GetById(detail.InventoryId);
                    if (inventory != null)
                    {
                        inventory.Quantity -= detail.OutboundQuantity;
                        inventory.Volume -= detail.OutboundQuantity * detail.Product.Volume;
                        inventory.Weight -= detail.OutboundQuantity * detail.Product.Weight;

                        // 更新库位信息
                        if (inventory.LocationId > 0)
                        {
                            var location = _unitOfWork.LocationRepository.GetById(inventory.LocationId);
                            if (location != null)
                            {
                                location.CurrentVolume -= detail.OutboundQuantity * detail.Product.Volume;
                                location.CurrentWeight -= detail.OutboundQuantity * detail.Product.Weight;
                                location.IsEmpty = location.CurrentVolume <= 0;
                                _unitOfWork.LocationRepository.Update(location);
                            }
                        }

                        if (inventory.Quantity <= 0)
                        {
                            _unitOfWork.InventoryRepository.Delete(inventory);
                        }
                        else
                        {
                            _unitOfWork.InventoryRepository.Update(inventory);
                        }
                    }
                }

                // 更新出库单状态
                order.Status = "已完成";
                _unitOfWork.OutboundOrderRepository.Update(order);
                _unitOfWork.SaveChanges();

                // 检查库存预警
                CheckStockAlert();

                _unitOfWork.Commit();
                return true;
            }
            catch
            {
                _unitOfWork.Rollback();
                throw;
            }
        }

        /// <summary>
        /// 取消出库单
        /// </summary>
        public bool CancelOutboundOrder(int orderId)
        {
            try
            {
                _unitOfWork.BeginTransaction();

                var order = _unitOfWork.OutboundOrderRepository.GetById(orderId);
                if (order == null)
                {
                    throw new Exception("出库单不存在");
                }

                if (order.Status == "已完成")
                {
                    throw new Exception("已完成的出库单不能取消");
                }

                order.Status = "已取消";
                _unitOfWork.OutboundOrderRepository.Update(order);
                _unitOfWork.SaveChanges();

                _unitOfWork.Commit();
                return true;
            }
            catch
            {
                _unitOfWork.Rollback();
                throw;
            }
        }

        /// <summary>
        /// 获取出库单列表
        /// </summary>
        public List<OutboundOrder> GetOutboundOrders(string status = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _unitOfWork.OutboundOrderRepository.GetAll();

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(o => o.Status == status);
            }

            if (startDate.HasValue)
            {
                query = query.Where(o => o.OrderDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(o => o.OrderDate <= endDate.Value);
            }

            return query.OrderByDescending(o => o.OrderDate).ToList();
        }

        /// <summary>
        /// 获取出库单详情
        /// </summary>
        public OutboundOrder GetOutboundOrderDetails(int orderId)
        {
            return _unitOfWork.OutboundOrderRepository.GetAll()
                .Include(o => o.Details.Select(d => d.Product))
                .Include(o => o.Details.Select(d => d.Location))
                .FirstOrDefault(o => o.OutboundOrderId == orderId);
        }

        /// <summary>
        /// 检查库存预警
        /// </summary>
        private void CheckStockAlert()
        {
            var products = _unitOfWork.ProductRepository.GetAll().Where(p => p.IsActive).ToList();

            foreach (var product in products)
            {
                var totalStock = _unitOfWork.InventoryRepository
                    .Find(i => i.ProductId == product.ProductId)
                    .Sum(i => i.Quantity);

                // 检查最低库存预警
                if (totalStock <= product.MinStockLevel)
                {
                    var existingAlert = _unitOfWork.StockAlertRepository
                        .FirstOrDefault(a => a.ProductId == product.ProductId 
                            && a.AlertType == "低库存" 
                            && !a.IsProcessed);

                    if (existingAlert == null)
                    {
                        _unitOfWork.StockAlertRepository.Add(new StockAlert
                        {
                            ProductId = product.ProductId,
                            AlertType = "低库存",
                            CurrentQuantity = totalStock,
                            AlertThreshold = product.MinStockLevel,
                            AlertMessage = $"商品 {product.ProductName} 库存低于最低库存阈值 {product.MinStockLevel}",
                            IsProcessed = false,
                            CreateTime = DateTime.Now
                        });
                    }
                }

                // 检查预警库存
                if (totalStock <= product.WarningStockLevel)
                {
                    var existingAlert = _unitOfWork.StockAlertRepository
                        .FirstOrDefault(a => a.ProductId == product.ProductId 
                            && a.AlertType == "预警库存" 
                            && !a.IsProcessed);

                    if (existingAlert == null)
                    {
                        _unitOfWork.StockAlertRepository.Add(new StockAlert
                        {
                            ProductId = product.ProductId,
                            AlertType = "预警库存",
                            CurrentQuantity = totalStock,
                            AlertThreshold = product.WarningStockLevel,
                            AlertMessage = $"商品 {product.ProductName} 库存低于预警阈值 {product.WarningStockLevel}",
                            IsProcessed = false,
                            CreateTime = DateTime.Now
                        });
                    }
                }

                // 检查最高库存预警
                if (totalStock >= product.MaxStockLevel)
                {
                    var existingAlert = _unitOfWork.StockAlertRepository
                        .FirstOrDefault(a => a.ProductId == product.ProductId 
                            && a.AlertType == "高库存" 
                            && !a.IsProcessed);

                    if (existingAlert == null)
                    {
                        _unitOfWork.StockAlertRepository.Add(new StockAlert
                        {
                            ProductId = product.ProductId,
                            AlertType = "高库存",
                            CurrentQuantity = totalStock,
                            AlertThreshold = product.MaxStockLevel,
                            AlertMessage = $"商品 {product.ProductName} 库存超过最高库存阈值 {product.MaxStockLevel}",
                            IsProcessed = false,
                            CreateTime = DateTime.Now
                        });
                    }
                }
            }

            _unitOfWork.SaveChanges();
        }
    }
}
