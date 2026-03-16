using System;
using System.Linq;
using System.Data.Entity;
using WindowsFormsApp6.Interfaces;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.DAL
{
    /// <summary>
    /// 工作单元类
    /// </summary>
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly WarehouseDbContext _context;
        private bool _disposed = false;

        #region 仓储实例
        private IRepository<User> _userRepository;
        private IRepository<Role> _roleRepository;
        private IRepository<Permission> _permissionRepository;
        private IRepository<RolePermission> _rolePermissionRepository;
        private IRepository<UserPermission> _userPermissionRepository;
        private IRepository<Warehouse> _warehouseRepository;
        private IRepository<Zone> _zoneRepository;
        private IRepository<Location> _locationRepository;
        private IRepository<ProductCategory> _productCategoryRepository;
        private IRepository<Product> _productRepository;
        private IRepository<Inventory> _inventoryRepository;
        private IRepository<InboundOrder> _inboundOrderRepository;
        private IRepository<InboundDetail> _inboundDetailRepository;
        private IRepository<OutboundOrder> _outboundOrderRepository;
        private IRepository<OutboundDetail> _outboundDetailRepository;
        private IRepository<StockAlert> _stockAlertRepository;
        private IRepository<OperationLog> _operationLogRepository;
        private IRepository<SystemConfig> _systemConfigRepository;
        private IRepository<ReportTemplate> _reportTemplateRepository;
        private IRepository<DataBackup> _dataBackupRepository;
        #endregion

        public UnitOfWork(WarehouseDbContext context)
        {
            _context = context;
        }

        #region 仓储属性
        public IRepository<User> UserRepository
        {
            get
            {
                if (_userRepository == null)
                {
                    _userRepository = new Repository<User>(_context);
                }
                return _userRepository;
            }
        }

        public IRepository<Role> RoleRepository
        {
            get
            {
                if (_roleRepository == null)
                {
                    _roleRepository = new Repository<Role>(_context);
                }
                return _roleRepository;
            }
        }

        public IRepository<Permission> PermissionRepository
        {
            get
            {
                if (_permissionRepository == null)
                {
                    _permissionRepository = new Repository<Permission>(_context);
                }
                return _permissionRepository;
            }
        }

        public IRepository<RolePermission> RolePermissionRepository
        {
            get
            {
                if (_rolePermissionRepository == null)
                {
                    _rolePermissionRepository = new Repository<RolePermission>(_context);
                }
                return _rolePermissionRepository;
            }
        }

        public IRepository<UserPermission> UserPermissionRepository
        {
            get
            {
                if (_userPermissionRepository == null)
                {
                    _userPermissionRepository = new Repository<UserPermission>(_context);
                }
                return _userPermissionRepository;
            }
        }

        public IRepository<Warehouse> WarehouseRepository
        {
            get
            {
                if (_warehouseRepository == null)
                {
                    _warehouseRepository = new Repository<Warehouse>(_context);
                }
                return _warehouseRepository;
            }
        }

        public IRepository<Zone> ZoneRepository
        {
            get
            {
                if (_zoneRepository == null)
                {
                    _zoneRepository = new Repository<Zone>(_context);
                }
                return _zoneRepository;
            }
        }

        public IRepository<Location> LocationRepository
        {
            get
            {
                if (_locationRepository == null)
                {
                    _locationRepository = new Repository<Location>(_context);
                }
                return _locationRepository;
            }
        }

        public IRepository<ProductCategory> ProductCategoryRepository
        {
            get
            {
                if (_productCategoryRepository == null)
                {
                    _productCategoryRepository = new Repository<ProductCategory>(_context);
                }
                return _productCategoryRepository;
            }
        }

        public IRepository<Product> ProductRepository
        {
            get
            {
                if (_productRepository == null)
                {
                    _productRepository = new Repository<Product>(_context);
                }
                return _productRepository;
            }
        }

        public IRepository<Inventory> InventoryRepository
        {
            get
            {
                if (_inventoryRepository == null)
                {
                    _inventoryRepository = new Repository<Inventory>(_context);
                }
                return _inventoryRepository;
            }
        }

        public IRepository<InboundOrder> InboundOrderRepository
        {
            get
            {
                if (_inboundOrderRepository == null)
                {
                    _inboundOrderRepository = new Repository<InboundOrder>(_context);
                }
                return _inboundOrderRepository;
            }
        }

        public IRepository<InboundDetail> InboundDetailRepository
        {
            get
            {
                if (_inboundDetailRepository == null)
                {
                    _inboundDetailRepository = new Repository<InboundDetail>(_context);
                }
                return _inboundDetailRepository;
            }
        }

        public IRepository<OutboundOrder> OutboundOrderRepository
        {
            get
            {
                if (_outboundOrderRepository == null)
                {
                    _outboundOrderRepository = new Repository<OutboundOrder>(_context);
                }
                return _outboundOrderRepository;
            }
        }

        public IRepository<OutboundDetail> OutboundDetailRepository
        {
            get
            {
                if (_outboundDetailRepository == null)
                {
                    _outboundDetailRepository = new Repository<OutboundDetail>(_context);
                }
                return _outboundDetailRepository;
            }
        }

        public IRepository<StockAlert> StockAlertRepository
        {
            get
            {
                if (_stockAlertRepository == null)
                {
                    _stockAlertRepository = new Repository<StockAlert>(_context);
                }
                return _stockAlertRepository;
            }
        }

        public IRepository<OperationLog> OperationLogRepository
        {
            get
            {
                if (_operationLogRepository == null)
                {
                    _operationLogRepository = new Repository<OperationLog>(_context);
                }
                return _operationLogRepository;
            }
        }

        public IRepository<SystemConfig> SystemConfigRepository
        {
            get
            {
                if (_systemConfigRepository == null)
                {
                    _systemConfigRepository = new Repository<SystemConfig>(_context);
                }
                return _systemConfigRepository;
            }
        }

        public IRepository<ReportTemplate> ReportTemplateRepository
        {
            get
            {
                if (_reportTemplateRepository == null)
                {
                    _reportTemplateRepository = new Repository<ReportTemplate>(_context);
                }
                return _reportTemplateRepository;
            }
        }

        public IRepository<DataBackup> DataBackupRepository
        {
            get
            {
                if (_dataBackupRepository == null)
                {
                    _dataBackupRepository = new Repository<DataBackup>(_context);
                }
                return _dataBackupRepository;
            }
        }
        #endregion

        #region 事务操作
        public void BeginTransaction()
        {
            var repository = _userRepository ?? new Repository<User>(_context);
            repository.BeginTransaction();
        }

        public void Commit()
        {
            var repository = _userRepository ?? new Repository<User>(_context);
            repository.Commit();
        }

        public void Rollback()
        {
            var repository = _userRepository ?? new Repository<User>(_context);
            repository.Rollback();
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }
        #endregion

        #region IDisposable 实现
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            _disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}
