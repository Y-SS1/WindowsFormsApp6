using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using WindowsFormsApp6.Interfaces;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.BLL
{
    /// <summary>
    /// 入库业务逻辑服务
    /// </summary>
    public class InboundService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InboundService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// 创建入库单
        /// </summary>
        public InboundOrder CreateInboundOrder(InboundOrder order, List<InboundDetail> details)
        {
            try
            {
                _unitOfWork.BeginTransaction();

                // 检查单号是否已存在
                if (_unitOfWork.InboundOrderRepository.Exists(o => o.OrderNo == order.OrderNo))
                {
                    throw new Exception("入库单号已存在");
                }

                // 设置默认值
                order.CreateTime = DateTime.Now;
                order.Status = "待审核";
                order.InboundOrderId = 0; // 让EF自动生成ID

                // 添加入库单
                _unitOfWork.InboundOrderRepository.Add(order);

                // 添加入库单明细
                foreach (var detail in details)
                {
                    detail.InboundOrderId = order.InboundOrderId; // 会在SaveChanges后更新
                    detail.ScanQuantity = 0;
                }

                _unitOfWork.InboundDetailRepository.AddRange(details);

                // 保存获取自增ID
                _unitOfWork.SaveChanges();

                // 更新明细的外键
                foreach (var detail in details)
                {
                    detail.InboundOrderId = order.InboundOrderId;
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
        /// 审核入库单
        /// </summary>
        public bool AuditInboundOrder(int orderId, int auditorId)
        {
            try
            {
                _unitOfWork.BeginTransaction();

                var order = _unitOfWork.InboundOrderRepository.GetById(orderId);
                if (order == null)
                {
                    throw new Exception("入库单不存在");
                }

                if (order.Status != "待审核")
                {
                    throw new Exception("入库单状态不允许审核");
                }

                order.Status = "已审核";
                order.AuditTime = DateTime.Now;
                order.AuditorId = auditorId;

                _unitOfWork.InboundOrderRepository.Update(order);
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
        /// 扫码录入入库明细
        /// </summary>
        public bool ScanInboundDetail(int detailId, string barCode, int quantity)
        {
            try
            {
                _unitOfWork.BeginTransaction();

                var detail = _unitOfWork.InboundDetailRepository.GetAll()
                    .Include(d => d.Product)
                    .FirstOrDefault(d => d.DetailId == detailId);
                if (detail == null)
                {
                    throw new Exception("入库明细不存在");
                }

                // 验证条码
                if (detail.Product.BarCode != barCode)
                {
                    throw new Exception("条码不匹配");
                }

                // 更新扫码数量
                detail.ScanQuantity += quantity;
                detail.BarCode = barCode;
                detail.ScanTime = DateTime.Now;

                if (detail.ScanQuantity > detail.Quantity)
                {
                    throw new Exception("扫码数量超过入库数量");
                }

                _unitOfWork.InboundDetailRepository.Update(detail);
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
        /// 确认入库（生成库存）
        /// </summary>
        public bool ConfirmInbound(int orderId)
        {
            try
            {
                _unitOfWork.BeginTransaction();

                var order = _unitOfWork.InboundOrderRepository.GetById(orderId);
                if (order == null)
                {
                    throw new Exception("入库单不存在");
                }

                if (order.Status != "已审核")
                {
                    throw new Exception("入库单未审核");
                }

                var details = _unitOfWork.InboundDetailRepository.GetAll()
                    .Include(d => d.Product)
                    .Include(d => d.Location)
                    .Where(d => d.InboundOrderId == orderId).ToList();

                foreach (var detail in details)
                {
                    // 检查扫码数量
                    if (detail.ScanQuantity < detail.Quantity)
                    {
                        throw new Exception($"商品 {detail.Product.ProductName} 扫码数量不足");
                    }

                    // 生成库存记录
                    var inventory = new Inventory
                    {
                        ProductId = detail.ProductId,
                        LocationId = detail.LocationId,
                        Quantity = detail.Quantity,
                        Volume = detail.Quantity * detail.Product.Volume,
                        Weight = detail.Quantity * detail.Product.Weight,
                        InboundDate = DateTime.Now,
                        ExpiryDate = detail.ExpiryDate,
                        BatchNumber = detail.BatchNumber
                    };

                    _unitOfWork.InventoryRepository.Add(inventory);
                    _unitOfWork.SaveChanges();

                    // 更新明细的库存ID
                    detail.InventoryId = inventory.InventoryId;
                    _unitOfWork.InboundDetailRepository.Update(detail);

                    // 更新库位信息
                    if (detail.LocationId > 0)
                    {
                        var location = _unitOfWork.LocationRepository.GetById(detail.LocationId);
                        if (location != null)
                        {
                            location.CurrentVolume += inventory.Volume;
                            location.CurrentWeight += inventory.Weight;
                            location.IsEmpty = false;
                            _unitOfWork.LocationRepository.Update(location);
                        }
                    }
                }

                // 更新入库单状态
                order.Status = "已完成";
                _unitOfWork.InboundOrderRepository.Update(order);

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
        /// 取消入库单
        /// </summary>
        public bool CancelInboundOrder(int orderId)
        {
            try
            {
                _unitOfWork.BeginTransaction();

                var order = _unitOfWork.InboundOrderRepository.GetById(orderId);
                if (order == null)
                {
                    throw new Exception("入库单不存在");
                }

                if (order.Status == "已完成")
                {
                    throw new Exception("已完成的入库单不能取消");
                }

                order.Status = "已取消";
                _unitOfWork.InboundOrderRepository.Update(order);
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
        /// 获取入库单列表
        /// </summary>
        public List<InboundOrder> GetInboundOrders(string status = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _unitOfWork.InboundOrderRepository.GetAll();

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
        /// 获取入库单详情
        /// </summary>
        public InboundOrder GetInboundOrderDetails(int orderId)
        {
            return _unitOfWork.InboundOrderRepository.GetAll()
                .Include(o => o.Details.Select(d => d.Product))
                .Include(o => o.Details.Select(d => d.Location))
                .FirstOrDefault(o => o.InboundOrderId == orderId);
        }
    }
}
