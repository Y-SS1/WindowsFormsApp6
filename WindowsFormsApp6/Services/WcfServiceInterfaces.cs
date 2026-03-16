using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.Services
{
    /// <summary>
    /// WCF服务接口 - 为未来ERP或IoT设备集成预留
    /// </summary>

    #region 服务契约
    [ServiceContract]
    public interface IWarehouseInventoryService
    {
        /// <summary>
        /// 获取库存信息
        /// </summary>
        [OperationContract]
        List<InventoryDTO> GetInventoryList(string productCode = null);

        /// <summary>
        /// 获取商品库存
        /// </summary>
        [OperationContract]
        int GetProductStock(int productId);

        /// <summary>
        /// 创建入库单
        /// </summary>
        [OperationContract]
        bool CreateInboundOrder(InboundOrderDTO order);

        /// <summary>
        /// 创建出库单
        /// </summary>
        [OperationContract]
        bool CreateOutboundOrder(OutboundOrderDTO order);

        /// <summary>
        /// 扫码入库
        /// </summary>
        [OperationContract]
        bool ScanInbound(int detailId, string barCode, int quantity);

        /// <summary>
        /// 扫码出库
        /// </summary>
        [OperationContract]
        bool ScanOutbound(int detailId, string barCode, int quantity);

        /// <summary>
        /// 获取库存预警
        /// </summary>
        [OperationContract]
        List<StockAlertDTO> GetStockAlerts(bool? isProcessed = null);

        /// <summary>
        /// 同步商品信息
        /// </summary>
        [OperationContract]
        bool SyncProduct(ProductDTO product);
    }

    [ServiceContract]
    public interface IWarehouseIoTService
    {
        /// <summary>
        /// IoT设备注册
        /// </summary>
        [OperationContract]
        bool RegisterDevice(DeviceDTO device);

        /// <summary>
        /// 上报设备状态
        /// </summary>
        [OperationContract]
        bool ReportDeviceStatus(string deviceId, DeviceStatusDTO status);

        /// <summary>
        /// 接收扫码数据
        /// </summary>
        [OperationContract]
        bool ReceiveScanData(ScanDataDTO scanData);

        /// <summary>
        /// 获取库位信息
        /// </summary>
        [OperationContract]
        List<LocationDTO> GetLocationList(string warehouseCode = null);

        /// <summary>
        /// 更新库位状态
        /// </summary>
        [OperationContract]
        bool UpdateLocationStatus(int locationId, bool isEmpty, bool isLocked);
    }

    [ServiceContract]
    public interface IWarehouseReportService
    {
        /// <summary>
        /// 获取入库报表
        /// </summary>
        [OperationContract]
        List<InboundReportDTO> GetInboundReport(DateTime startDate, DateTime endDate);

        /// <summary>
        /// 获取出库报表
        /// </summary>
        [OperationContract]
        List<OutboundReportDTO> GetOutboundReport(DateTime startDate, DateTime endDate);

        /// <summary>
        /// 获取库存报表
        /// </summary>
        [OperationContract]
        List<InventoryReportDTO> GetInventoryReport(string categoryCode = null);

        /// <summary>
        /// 导出报表
        /// </summary>
        [OperationContract]
        byte[] ExportReport(string reportType, DateTime startDate, DateTime endDate);
    }
    #endregion

    #region 数据传输对象 (DTO)
    /// <summary>
    /// 库存DTO
    /// </summary>
    [DataContract]
    public class InventoryDTO
    {
        [DataMember]
        public int InventoryId { get; set; }

        [DataMember]
        public int ProductId { get; set; }

        [DataMember]
        public string ProductCode { get; set; }

        [DataMember]
        public string ProductName { get; set; }

        [DataMember]
        public int LocationId { get; set; }

        [DataMember]
        public string LocationCode { get; set; }

        [DataMember]
        public int Quantity { get; set; }

        [DataMember]
        public DateTime InboundDate { get; set; }

        [DataMember]
        public DateTime? ExpiryDate { get; set; }

        [DataMember]
        public string BatchNumber { get; set; }
    }

    /// <summary>
    /// 入库单DTO
    /// </summary>
    [DataContract]
    public class InboundOrderDTO
    {
        [DataMember]
        public string OrderNo { get; set; }

        [DataMember]
        public string OrderType { get; set; }

        [DataMember]
        public DateTime OrderDate { get; set; }

        [DataMember]
        public string SupplierCode { get; set; }

        [DataMember]
        public string SupplierName { get; set; }

        [DataMember]
        public List<InboundDetailDTO> Details { get; set; }

        [DataMember]
        public string Remark { get; set; }
    }

    /// <summary>
    /// 入库单明细DTO
    /// </summary>
    [DataContract]
    public class InboundDetailDTO
    {
        [DataMember]
        public int ProductId { get; set; }

        [DataMember]
        public string ProductCode { get; set; }

        [DataMember]
        public int Quantity { get; set; }

        [DataMember]
        public decimal UnitPrice { get; set; }

        [DataMember]
        public int? LocationId { get; set; }

        [DataMember]
        public string BatchNumber { get; set; }

        [DataMember]
        public DateTime? ExpiryDate { get; set; }
    }

    /// <summary>
    /// 出库单DTO
    /// </summary>
    [DataContract]
    public class OutboundOrderDTO
    {
        [DataMember]
        public string OrderNo { get; set; }

        [DataMember]
        public string OrderType { get; set; }

        [DataMember]
        public DateTime OrderDate { get; set; }

        [DataMember]
        public string CustomerCode { get; set; }

        [DataMember]
        public string CustomerName { get; set; }

        [DataMember]
        public List<OutboundDetailDTO> Details { get; set; }

        [DataMember]
        public string Remark { get; set; }
    }

    /// <summary>
    /// 出库单明细DTO
    /// </summary>
    [DataContract]
    public class OutboundDetailDTO
    {
        [DataMember]
        public int ProductId { get; set; }

        [DataMember]
        public string ProductCode { get; set; }

        [DataMember]
        public int Quantity { get; set; }

        [DataMember]
        public decimal UnitPrice { get; set; }
    }

    /// <summary>
    /// 库存预警DTO
    /// </summary>
    [DataContract]
    public class StockAlertDTO
    {
        [DataMember]
        public int AlertId { get; set; }

        [DataMember]
        public int ProductId { get; set; }

        [DataMember]
        public string ProductName { get; set; }

        [DataMember]
        public string AlertType { get; set; }

        [DataMember]
        public int CurrentQuantity { get; set; }

        [DataMember]
        public int AlertThreshold { get; set; }

        [DataMember]
        public string AlertMessage { get; set; }

        [DataMember]
        public bool IsProcessed { get; set; }

        [DataMember]
        public DateTime CreateTime { get; set; }
    }

    /// <summary>
    /// 商品DTO
    /// </summary>
    [DataContract]
    public class ProductDTO
    {
        [DataMember]
        public string ProductCode { get; set; }

        [DataMember]
        public string ProductName { get; set; }

        [DataMember]
        public string BarCode { get; set; }

        [DataMember]
        public string Unit { get; set; }

        [DataMember]
        public decimal Length { get; set; }

        [DataMember]
        public decimal Width { get; set; }

        [DataMember]
        public decimal Height { get; set; }

        [DataMember]
        public decimal Weight { get; set; }

        [DataMember]
        public decimal Volume { get; set; }

        [DataMember]
        public int MinStockLevel { get; set; }

        [DataMember]
        public int WarningStockLevel { get; set; }

        [DataMember]
        public int MaxStockLevel { get; set; }
    }

    /// <summary>
    /// 设备DTO
    /// </summary>
    [DataContract]
    public class DeviceDTO
    {
        [DataMember]
        public string DeviceId { get; set; }

        [DataMember]
        public string DeviceType { get; set; }

        [DataMember]
        public string DeviceName { get; set; }

        [DataMember]
        public string IpAddress { get; set; }

        [DataMember]
        public int Port { get; set; }

        [DataMember]
        public string Location { get; set; }

        [DataMember]
        public bool IsActive { get; set; }
    }

    /// <summary>
    /// 设备状态DTO
    /// </summary>
    [DataContract]
    public class DeviceStatusDTO
    {
        [DataMember]
        public string Status { get; set; }

        [DataMember]
        public decimal? Temperature { get; set; }

        [DataMember]
        public decimal? Humidity { get; set; }

        [DataMember]
        public string Message { get; set; }

        [DataMember]
        public DateTime ReportTime { get; set; }
    }

    /// <summary>
    /// 扫码数据DTO
    /// </summary>
    [DataContract]
    public class ScanDataDTO
    {
        [DataMember]
        public string DeviceId { get; set; }

        [DataMember]
        public string BarCode { get; set; }

        [DataMember]
        public int Quantity { get; set; }

        [DataMember]
        public int OrderId { get; set; }

        [DataMember]
        public int DetailId { get; set; }

        [DataMember]
        public DateTime ScanTime { get; set; }
    }

    /// <summary>
    /// 库位DTO
    /// </summary>
    [DataContract]
    public class LocationDTO
    {
        [DataMember]
        public int LocationId { get; set; }

        [DataMember]
        public string LocationCode { get; set; }

        [DataMember]
        public string ZoneCode { get; set; }

        [DataMember]
        public string Row { get; set; }

        [DataMember]
        public string Column { get; set; }

        [DataMember]
        public string Level { get; set; }

        [DataMember]
        public decimal MaxVolume { get; set; }

        [DataMember]
        public decimal MaxWeight { get; set; }

        [DataMember]
        public decimal CurrentVolume { get; set; }

        [DataMember]
        public decimal CurrentWeight { get; set; }

        [DataMember]
        public bool IsEmpty { get; set; }

        [DataMember]
        public bool IsLocked { get; set; }
    }

    /// <summary>
    /// 入库报表DTO
    /// </summary>
    [DataContract]
    public class InboundReportDTO
    {
        [DataMember]
        public string OrderNo { get; set; }

        [DataMember]
        public DateTime OrderDate { get; set; }

        [DataMember]
        public string SupplierName { get; set; }

        [DataMember]
        public int ProductCount { get; set; }

        [DataMember]
        public int TotalQuantity { get; set; }

        [DataMember]
        public decimal TotalAmount { get; set; }
    }

    /// <summary>
    /// 出库报表DTO
    /// </summary>
    [DataContract]
    public class OutboundReportDTO
    {
        [DataMember]
        public string OrderNo { get; set; }

        [DataMember]
        public DateTime OrderDate { get; set; }

        [DataMember]
        public string CustomerName { get; set; }

        [DataMember]
        public int ProductCount { get; set; }

        [DataMember]
        public int TotalQuantity { get; set; }

        [DataMember]
        public decimal TotalAmount { get; set; }
    }

    /// <summary>
    /// 库存报表DTO
    /// </summary>
    [DataContract]
    public class InventoryReportDTO
    {
        [DataMember]
        public string ProductCode { get; set; }

        [DataMember]
        public string ProductName { get; set; }

        [DataMember]
        public string CategoryName { get; set; }

        [DataMember]
        public int TotalQuantity { get; set; }

        [DataMember]
        public decimal TotalVolume { get; set; }

        [DataMember]
        public decimal TotalWeight { get; set; }

        [DataMember]
        public decimal TotalValue { get; set; }
    }
    #endregion
}
