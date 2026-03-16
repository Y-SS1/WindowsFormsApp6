using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp6.BLL;
using WindowsFormsApp6.DAL;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.UI
{
    /// <summary>
    /// 报表窗体
    /// </summary>
    public partial class ReportForm : Form
    {
        private UnitOfWork _unitOfWork;
        private ReportService _reportService;
        private DataGridView dataGridView;

        public ReportForm()
        {
            InitializeComponent();
            _unitOfWork = new UnitOfWork(new WarehouseDbContext());
            _reportService = new ReportService(_unitOfWork);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // 
            // ReportForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1000, 600);
            this.Name = "ReportForm";
            this.Text = "报表管理";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Load += ReportForm_Load;

            this.ResumeLayout(false);
        }

        private void ReportForm_Load(object sender, EventArgs e)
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

            var comboBoxReport = new ToolStripComboBox("报表类型");
            comboBoxReport.Items.AddRange(new object[] { "库存汇总", "入库统计", "出库统计", "预警统计" });
            comboBoxReport.SelectedIndex = 0;
            comboBoxReport.Width = 150;

            var btnGenerate = new ToolStripButton("生成报表", null, (s, e) => GenerateReport());
            var btnExport = new ToolStripButton("导出Excel", null, (s, e) => ExportReport());

            toolStrip.Items.AddRange(new ToolStripItem[] { new ToolStripLabel("报表类型："), comboBoxReport, new ToolStripSeparator(), btnGenerate, btnExport });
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

            this.Controls.Add(dataGridView);
        }

        private void GenerateReport()
        {
            MessageBox.Show("生成报表功能开发中...", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExportReport()
        {
            MessageBox.Show("导出报表功能开发中...", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _unitOfWork?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
