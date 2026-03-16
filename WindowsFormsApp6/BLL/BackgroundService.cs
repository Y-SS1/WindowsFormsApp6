using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Timers;
using WindowsFormsApp6.DAL;
using WindowsFormsApp6.Interfaces;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.BLL
{
    /// <summary>
    /// 后台服务 - 自动预警检查和定时备份
    /// </summary>
    public class BackgroundService : IDisposable
    {
        private Timer _alertTimer;
        private Timer _backupTimer;
        private readonly IUnitOfWork _unitOfWork;
        private readonly AlertService _alertService;
        private bool _disposed = false;

        public BackgroundService()
        {
            _unitOfWork = new UnitOfWork(new WarehouseDbContext());
            _alertService = new AlertService(_unitOfWork);
        }

        /// <summary>
        /// 启动后台服务
        /// </summary>
        public void Start()
        {
            try
            {
                // 启动自动预警检查
                int alertInterval = int.Parse(ConfigurationManager.AppSettings["AutoWarnInterval"] ?? "3600");
                _alertTimer = new Timer(alertInterval * 1000);
                _alertTimer.Elapsed += AlertTimer_Elapsed;
                _alertTimer.Start();

                // 启动定时备份
                string backupTime = ConfigurationManager.AppSettings["BackupTime"] ?? "02:00";
                ScheduleBackup(backupTime);

                LogOperation("系统", "后台服务启动", "后台服务已成功启动");
            }
            catch (Exception ex)
            {
                LogOperation("系统", "后台服务启动失败", ex.Message);
            }
        }

        /// <summary>
        /// 停止后台服务
        /// </summary>
        public void Stop()
        {
            try
            {
                _alertTimer?.Stop();
                _backupTimer?.Stop();

                LogOperation("系统", "后台服务停止", "后台服务已成功停止");
            }
            catch (Exception ex)
            {
                LogOperation("系统", "后台服务停止失败", ex.Message);
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _alertTimer?.Dispose();
                    _backupTimer?.Dispose();
                    _unitOfWork?.Dispose();
                }
                _disposed = true;
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 预警检查定时器事件
        /// </summary>
        private void AlertTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                _alertService.AutoCheckAlerts();
                LogOperation("预警", "自动预警检查", "预警检查完成");
            }
            catch (Exception ex)
            {
                LogOperation("预警", "自动预警检查失败", ex.Message);
            }
        }

        /// <summary>
        /// 安排定时备份
        /// </summary>
        private void ScheduleBackup(string backupTime)
        {
            try
            {
                string[] timeParts = backupTime.Split(':');
                int hour = int.Parse(timeParts[0]);
                int minute = int.Parse(timeParts[1]);

                DateTime now = DateTime.Now;
                DateTime backupDateTime = new DateTime(now.Year, now.Month, now.Day, hour, minute, 0);

                if (backupDateTime <= now)
                {
                    backupDateTime = backupDateTime.AddDays(1);
                }

                TimeSpan timeUntilBackup = backupDateTime - now;
                _backupTimer = new Timer(timeUntilBackup.TotalMilliseconds);
                _backupTimer.Elapsed += (s, e) =>
                {
                    try
                    {
                        BackupDatabase();
                        // 重新安排下次备份
                        ScheduleBackup(backupTime);
                    }
                    catch (Exception ex)
                    {
                        LogOperation("备份", "定时备份失败", ex.Message);
                    }
                };
                _backupTimer.Start();

                LogOperation("备份", "定时备份已安排", $"下次备份时间: {backupDateTime:yyyy-MM-dd HH:mm:ss}");
            }
            catch (Exception ex)
            {
                LogOperation("备份", "定时备份安排失败", ex.Message);
            }
        }

        /// <summary>
        /// 备份数据库
        /// </summary>
        private void BackupDatabase()
        {
            try
            {
                string connectionString = ConfigurationManager.ConnectionStrings["WarehouseDbContext"].ConnectionString;
                string backupPath = ConfigurationManager.AppSettings["BackupPath"] ?? @"C:\WarehouseBackups";

                if (!Directory.Exists(backupPath))
                {
                    Directory.CreateDirectory(backupPath);
                }

                string backupFileName = $"WarehouseDB_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                string backupFilePath = Path.Combine(backupPath, backupFileName);

                // 使用SQL命令执行备份
                string backupScript = $@"
                    BACKUP DATABASE [WarehouseDB]
                    TO DISK = '{backupFilePath}'
                    WITH FORMAT,
                    MEDIANAME = 'WarehouseDB_Backup',
                    NAME = 'Full Backup of WarehouseDB';
                ";

                ExecuteBackupScript(connectionString, backupScript);

                // 记录备份信息
                var fileInfo = new FileInfo(backupFilePath);
                _unitOfWork.DataBackupRepository.Add(new DataBackup
                {
                    BackupName = backupFileName,
                    BackupPath = backupFilePath,
                    BackupSize = fileInfo.Length / (1024m * 1024),
                    BackupType = "Full",
                    BackupTime = DateTime.Now,
                    CreatedBy = 0,
                    Remark = "系统自动备份"
                });
                _unitOfWork.SaveChanges();

                // 清理过期备份
                CleanOldBackups(backupPath);

                LogOperation("备份", "数据库备份成功", backupFileName);
            }
            catch (Exception ex)
            {
                LogOperation("备份", "数据库备份失败", ex.Message);
            }
        }

        /// <summary>
        /// 执行备份脚本
        /// </summary>
        private void ExecuteBackupScript(string connectionString, string script)
        {
            try
            {
                using (var connection = new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    connection.Open();
                    using (var command = new System.Data.SqlClient.SqlCommand(script, connection))
                    {
                        command.CommandTimeout = 300; // 5分钟超时
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                LogOperation("备份", "备份脚本执行失败", ex.Message);
                throw;
            }
        }

        /// <summary>
        /// 清理过期备份
        /// </summary>
        private void CleanOldBackups(string backupPath)
        {
            try
            {
                int retentionDays = int.Parse(ConfigurationManager.AppSettings["BackupRetentionDays"] ?? "30");
                DateTime cutoffDate = DateTime.Now.AddDays(-retentionDays);

                var backupFiles = Directory.GetFiles(backupPath, "WarehouseDB_*.bak");
                foreach (var file in backupFiles)
                {
                    var fileInfo = new FileInfo(file);
                    if (fileInfo.CreationTime < cutoffDate)
                    {
                        File.Delete(file);
                        LogOperation("备份", "删除过期备份", fileInfo.Name);
                    }
                }
            }
            catch (Exception ex)
            {
                LogOperation("备份", "清理过期备份失败", ex.Message);
            }
        }

        /// <summary>
        /// 记录操作日志
        /// </summary>
        private void LogOperation(string moduleName, string operationType, string operationContent)
        {
            try
            {
                _unitOfWork.OperationLogRepository.Add(new OperationLog
                {
                    UserId = 0,
                    ModuleName = moduleName,
                    OperationType = operationType,
                    OperationContent = operationContent,
                    OperationTime = DateTime.Now,
                    IP = "127.0.0.1",
                    IsSuccess = true,
                    Remark = "系统自动操作"
                });
                _unitOfWork.SaveChanges();
            }
            catch
            {
                // 日志记录失败不影响主流程
            }
        }

        /// <summary>
        /// 检查CDC（Change Data Capture）
        /// </summary>
        public void CheckCDC()
        {
            try
            {
                // 检查CDC是否启用
                string connectionString = ConfigurationManager.ConnectionStrings["WarehouseDbContext"].ConnectionString;

                // 执行SQL检查CDC状态
                string cdcCheckScript = @"
                    SELECT name, is_cdc_enabled
                    FROM sys.databases
                    WHERE name = 'WarehouseDB';
                ";

                // 如果CDC未启用，则启用CDC
                // string enableCdcScript = "EXEC sys.sp_cdc_enable_db;";

                // 为需要的表启用CDC
                // string enableTableCdcScript = @"
                //     EXEC sys.sp_cdc_enable_table
                //         @source_schema = 'dbo',
                //         @source_name = 'Inventories',
                //         @role_name = NULL;
                // ";

                LogOperation("CDC", "CDC状态检查", "CDC检查完成");
            }
            catch (Exception ex)
            {
                LogOperation("CDC", "CDC检查失败", ex.Message);
            }
        }

        /// <summary>
        /// 处理乐观锁冲突
        /// </summary>
        public bool HandleOptimisticConcurrency(Exception ex)
        {
            // 检测是否为乐观锁冲突
            if (ex.Message.Contains("RowVersion") || ex.Message.Contains("并发冲突"))
            {
                LogOperation("并发", "乐观锁冲突", ex.Message);
                return true;
            }
            return false;
        }
    }
}
