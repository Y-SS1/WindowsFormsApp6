using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp6.BLL;
using WindowsFormsApp6.DAL;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.UI
{
    /// <summary>
    /// 用户管理窗体
    /// </summary>
    public partial class UserManageForm : Form
    {
        private UnitOfWork _unitOfWork;
        private PermissionService _permissionService;
        private DataGridView dataGridView;

        public UserManageForm()
        {
            InitializeComponent();
            _unitOfWork = new UnitOfWork(new WarehouseDbContext());
            _permissionService = new PermissionService(_unitOfWork);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // 
            // UserManageForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 600);
            this.Name = "UserManageForm";
            this.Text = "用户管理";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load += UserManageForm_Load;

            this.ResumeLayout(false);
        }

        private void UserManageForm_Load(object sender, EventArgs e)
        {
            CreateUI();
        }

        private void CreateUI()
        {
            // 创建工具栏
            var toolStrip = new ToolStrip
            {
                Dock = DockStyle.Top,
                RenderMode = ToolStripRenderMode.System
            };

            var btnNew = new ToolStripButton("新建", null, (s, e) => BtnNew_Click());
            var btnEdit = new ToolStripButton("编辑", null, (s, e) => BtnEdit_Click());
            var btnDelete = new ToolStripButton("删除", null, (s, e) => BtnDelete_Click());
            var btnResetPwd = new ToolStripButton("重置密码", null, (s, e) => BtnResetPwd_Click());
            var btnRefresh = new ToolStripButton("刷新", null, (s, e) => LoadData());

            toolStrip.Items.AddRange(new ToolStripItem[] { btnNew, btnEdit, btnDelete, btnResetPwd, new ToolStripSeparator(), btnRefresh });
            this.Controls.Add(toolStrip);

            // 创建网格
            dataGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(240, 242, 245) }
            };

            dataGridView.Columns.Add("UserId", "ID");
            dataGridView.Columns["UserId"].Visible = false;

            dataGridView.Columns.Add("Username", "用户名");
            dataGridView.Columns["Username"].Width = 120;

            dataGridView.Columns.Add("RealName", "姓名");
            dataGridView.Columns["RealName"].Width = 120;

            dataGridView.Columns.Add("Phone", "电话");
            dataGridView.Columns["Phone"].Width = 120;

            dataGridView.Columns.Add("Email", "邮箱");
            dataGridView.Columns["Email"].Width = 180;

            dataGridView.Columns.Add("RoleName", "角色");
            dataGridView.Columns["RoleName"].Width = 100;

            dataGridView.Columns.Add("IsActive", "状态");
            dataGridView.Columns["IsActive"].Width = 80;

            this.Controls.Add(dataGridView);

            LoadData();
        }

        #region 按钮事件
        private void BtnNew_Click()
        {
            MessageBox.Show("新建用户功能开发中...", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEdit_Click()
        {
            MessageBox.Show("编辑用户功能开发中...", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDelete_Click()
        {
            MessageBox.Show("删除用户功能开发中...", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnResetPwd_Click()
        {
            MessageBox.Show("重置密码功能开发中...", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadData()
        {
            MessageBox.Show("加载数据功能开发中...", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _unitOfWork?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
