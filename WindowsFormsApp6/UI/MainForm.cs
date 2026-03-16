using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp6.BLL;
using WindowsFormsApp6.DAL;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.UI
{
    /// <summary>
    /// 主窗体 - MDI容器
    /// </summary>
    public partial class MainForm : Form
    {
        private User _currentUser;
        private UnitOfWork _unitOfWork;
        private PermissionService _permissionService;
        private BackgroundService _backgroundService;
        
        // 菜单控件
        private MenuStrip menuStrip;
        private ToolStripMenuItem menuInbound;
        private ToolStripMenuItem menuOutbound;
        private ToolStripMenuItem menuInventory;
        private ToolStripMenuItem menuAlert;
        private ToolStripMenuItem menuReport;
        private ToolStripMenuItem menuSystem;
        private StatusStrip statusStrip;

        public MainForm(User user)
        {
            InitializeComponent();
            _currentUser = user;

            // 初始化界面
            CreateMenuStrip();
            CreateStatusStrip();

            // 初始化业务层
            _unitOfWork = new UnitOfWork(new WarehouseDbContext());
            _permissionService = new PermissionService(_unitOfWork);

            // 设置窗体标题
            this.Text = $"仓储管理系统 - {_currentUser.RealName}";

            // 加载用户权限
            LoadUserPermissions();

            // 启动后台服务
            StartBackgroundService();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            //
            // MainForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1200, 800);
            this.IsMdiContainer = true;
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void CreateMenuStrip()
        {
            menuStrip = new MenuStrip();
            
            // 入库管理
            menuInbound = new ToolStripMenuItem("入库管理");
            var createInbound = new ToolStripMenuItem("新建入库单", null, (s, e) => CreateInboundOrder());
            var inboundList = new ToolStripMenuItem("入库单列表", null, (s, e) => ShowInboundList());
            menuInbound.DropDownItems.AddRange(new ToolStripItem[] { createInbound, inboundList });
            
            // 出库管理
            menuOutbound = new ToolStripMenuItem("出库管理");
            var createOutbound = new ToolStripMenuItem("新建出库单", null, (s, e) => CreateOutboundOrder());
            var outboundList = new ToolStripMenuItem("出库单列表", null, (s, e) => ShowOutboundList());
            menuOutbound.DropDownItems.AddRange(new ToolStripItem[] { createOutbound, outboundList });
            
            // 库存管理
            menuInventory = new ToolStripMenuItem("库存管理");
            var inventoryQuery = new ToolStripMenuItem("库存查询", null, (s, e) => ShowInventoryQuery());
            var locationVisual = new ToolStripMenuItem("库位可视化", null, (s, e) => ShowLocationVisual());
            menuInventory.DropDownItems.AddRange(new ToolStripItem[] { inventoryQuery, locationVisual });
            
            // 预警管理
            menuAlert = new ToolStripMenuItem("预警管理");
            var alertList = new ToolStripMenuItem("预警列表", null, (s, e) => ShowAlertList());
            menuAlert.DropDownItems.Add(alertList);
            
            // 报表管理
            menuReport = new ToolStripMenuItem("报表管理");
            var reportView = new ToolStripMenuItem("查看报表", null, (s, e) => ShowReport());
            menuReport.DropDownItems.Add(reportView);
            
            // 系统管理
            menuSystem = new ToolStripMenuItem("系统管理");
            var userManage = new ToolStripMenuItem("用户管理", null, (s, e) => ShowUserManage());
            var logout = new ToolStripMenuItem("退出登录", null, (s, e) => Logout());
            menuSystem.DropDownItems.AddRange(new ToolStripItem[] { userManage, new ToolStripSeparator(), logout });
            
            menuStrip.Items.AddRange(new ToolStripItem[] { menuInbound, menuOutbound, menuInventory, menuAlert, menuReport, menuSystem });
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
        }

        private void CreateStatusStrip()
        {
            statusStrip = new StatusStrip();
            var statusLabel = new ToolStripStatusLabel($"当前用户: {_currentUser.RealName}  |  角色: {_currentUser.Role?.RoleName}  |  登录时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            statusStrip.Items.Add(statusLabel);
            this.Controls.Add(statusStrip);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 停止后台服务
            StopBackgroundService();

            // 释放资源
            _unitOfWork?.Dispose();
            _backgroundService?.Dispose();

            base.OnFormClosing(e);
        }

        private void StartBackgroundService()
        {
            try
            {
                _backgroundService = new BackgroundService();
                _backgroundService.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动后台服务失败：{ex.Message}", "警告",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void StopBackgroundService()
        {
            try
            {
                _backgroundService?.Stop();
            }
            catch (Exception ex)
            {
                // 静默处理停止失败
            }
        }

        private void LoadUserPermissions()
        {
            // 根据用户权限设置菜单可见性
            // 这里可以根据实际需求实现权限控制
        }

        #region 菜单事件处理
        private void CreateInboundOrder()
        {
            var form = new InboundForm();
            form.MdiParent = this;
            form.Show();
        }

        private void ShowInboundList()
        {
            MessageBox.Show("入库单列表功能开发中...", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CreateOutboundOrder()
        {
            var form = new OutboundForm();
            form.MdiParent = this;
            form.Show();
        }

        private void ShowOutboundList()
        {
            MessageBox.Show("出库单列表功能开发中...", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowInventoryQuery()
        {
            var form = new InventoryQueryForm();
            form.MdiParent = this;
            form.Show();
        }

        private void ShowLocationVisual()
        {
            var form = new LocationVisualForm();
            form.MdiParent = this;
            form.Show();
        }

        private void ShowAlertList()
        {
            var form = new AlertListForm();
            form.MdiParent = this;
            form.Show();
        }

        private void ShowReport()
        {
            var form = new ReportForm();
            form.MdiParent = this;
            form.Show();
        }

        private void ShowUserManage()
        {
            var form = new UserManageForm();
            form.MdiParent = this;
            form.Show();
        }

        private void Logout()
        {
            if (MessageBox.Show("确定要退出登录吗？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        #endregion
    }
}
