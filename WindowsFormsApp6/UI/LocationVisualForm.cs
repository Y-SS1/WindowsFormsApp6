using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp6.BLL;
using WindowsFormsApp6.DAL;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.UI
{
    /// <summary>
    /// 库位可视化窗体
    /// </summary>
    public partial class LocationVisualForm : Form
    {
        private UnitOfWork _unitOfWork;
        private InventoryService _inventoryService;
        private Panel visualPanel;

        public LocationVisualForm()
        {
            InitializeComponent();
            _unitOfWork = new UnitOfWork(new WarehouseDbContext());
            _inventoryService = new InventoryService(_unitOfWork);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // 
            // LocationVisualForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 700);
            this.Name = "LocationVisualForm";
            this.Text = "库位可视化";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load += LocationVisualForm_Load;

            this.ResumeLayout(false);
        }

        private void LocationVisualForm_Load(object sender, EventArgs e)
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

            var comboBoxWarehouse = new ToolStripComboBox("仓库");
            comboBoxWarehouse.Items.Add("全部仓库");
            comboBoxWarehouse.SelectedIndex = 0;
            comboBoxWarehouse.Width = 150;

            var btnRefresh = new ToolStripButton("刷新", null, (s, e) => LoadVisualData());

            toolStrip.Items.AddRange(new ToolStripItem[] { new ToolStripLabel("仓库："), comboBoxWarehouse, btnRefresh });
            this.Controls.Add(toolStrip);

            // 创建可视化面板
            visualPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true
            };
            this.Controls.Add(visualPanel);

            LoadVisualData();
        }

        private void LoadVisualData()
        {
            visualPanel.Controls.Clear();

            // 示例：创建一个简单的库位可视化
            var titleLabel = new Label
            {
                Text = "库位可视化示意图",
                Font = new Font("微软雅黑", 16F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 20)
            };
            visualPanel.Controls.Add(titleLabel);

            // 创建示例库位
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    var locationBtn = new Button
                    {
                        Text = $"A{row + 1}-{col + 1}",
                        Size = new Size(100, 80),
                        Location = new Point(30 + col * 120, 60 + row * 100),
                        BackColor = Color.FromArgb(76, 175, 80),
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat
                    };
                    visualPanel.Controls.Add(locationBtn);
                }
            }

            // 添加图例
            var legendPanel = new GroupBox
            {
                Text = "图例",
                Location = new Point(30, 400),
                Size = new Size(300, 100)
            };

            var lblAvailable = new Label { Text = "■  空闲", Location = new Point(20, 30), ForeColor = Color.FromArgb(76, 175, 80) };
            var lblPartial = new Label { Text = "■  部分占用", Location = new Point(20, 55), ForeColor = Color.FromArgb(255, 193, 7) };
            var lblFull = new Label { Text = "■  已满", Location = new Point(20, 80), ForeColor = Color.FromArgb(244, 67, 54) };

            legendPanel.Controls.AddRange(new Control[] { lblAvailable, lblPartial, lblFull });
            visualPanel.Controls.Add(legendPanel);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _unitOfWork?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
