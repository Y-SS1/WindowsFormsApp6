using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp6.BLL;
using WindowsFormsApp6.DAL;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.UI
{
    /// <summary>
    /// 出库单管理窗体
    /// </summary>
    public partial class OutboundForm : Form
    {
        private UnitOfWork _unitOfWork;
        private OutboundService _outboundService;
        private DataGridView dataGridView;

        public OutboundForm()
        {
            InitializeComponent();
            _unitOfWork = new UnitOfWork(new WarehouseDbContext());
            _outboundService = new OutboundService(_unitOfWork);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // 
            // OutboundForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 600);
            this.Name = "OutboundForm";
            this.Text = "出库单管理";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load += OutboundForm_Load;

            this.ResumeLayout(false);
        }

        private void OutboundForm_Load(object sender, EventArgs e)
        {
            CreateUI();
        }

        private void CreateUI()
        {
            // 创建工具栏
            CreateToolBar();

            // 创建搜索面板
            CreateSearchPanel();

            // 创建网格
            CreateGrid();
        }

        private void CreateToolBar()
        {
            var toolStrip = new ToolStrip
            {
                Dock = DockStyle.Top,
                RenderMode = ToolStripRenderMode.System
            };

            var btnNew = new ToolStripButton("新建", null, (s, e) => BtnNew_Click());
            var btnEdit = new ToolStripButton("编辑", null, (s, e) => BtnEdit_Click());
            var btnDelete = new ToolStripButton("删除", null, (s, e) => BtnDelete_Click());
            var btnRefresh = new ToolStripButton("刷新", null, (s, e) => BtnRefresh_Click());

            toolStrip.Items.AddRange(new ToolStripItem[] { btnNew, btnEdit, btnDelete, new ToolStripSeparator(), btnRefresh });
            this.Controls.Add(toolStrip);
        }

        private void CreateSearchPanel()
        {
            var searchPanel = new GroupBox
            {
                Text = "查询条件",
                Dock = DockStyle.Top,
                Height = 80,
                Top = 25
            };

            var labelOrderNo = new Label
            {
                Text = "单号：",
                Location = new Point(20, 30),
                Size = new Size(60, 25)
            };
            searchPanel.Controls.Add(labelOrderNo);

            var txtOrderNo = new TextBox
            {
                Location = new Point(80, 30),
                Size = new Size(150, 25),
                Name = "txtOrderNo"
            };
            searchPanel.Controls.Add(txtOrderNo);

            var btnSearch = new Button
            {
                Text = "查询",
                Location = new Point(250, 27),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSearch.Click += (s, e) => SearchData();
            searchPanel.Controls.Add(btnSearch);

            this.Controls.Add(searchPanel);
        }

        private void CreateGrid()
        {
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

            dataGridView.Columns.Add("OutboundOrderId", "ID");
            dataGridView.Columns["OutboundOrderId"].Visible = false;

            dataGridView.Columns.Add("OrderNo", "单号");
            dataGridView.Columns["OrderNo"].Width = 120;

            dataGridView.Columns.Add("OrderType", "类型");
            dataGridView.Columns["OrderType"].Width = 100;

            dataGridView.Columns.Add("OrderDate", "日期");
            dataGridView.Columns["OrderDate"].Width = 100;

            dataGridView.Columns.Add("CustomerName", "客户");
            dataGridView.Columns["CustomerName"].Width = 150;

            dataGridView.Columns.Add("Status", "状态");
            dataGridView.Columns["Status"].Width = 100;

            this.Controls.Add(dataGridView);
        }

        #region 按钮事件
        private void BtnNew_Click()
        {
            MessageBox.Show("新建出库单功能开发中...", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEdit_Click()
        {
            MessageBox.Show("编辑出库单功能开发中...", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDelete_Click()
        {
            MessageBox.Show("删除出库单功能开发中...", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnRefresh_Click()
        {
            LoadData();
        }

        private void SearchData()
        {
            MessageBox.Show("查询功能开发中...", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
