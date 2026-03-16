using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp6.BLL;
using WindowsFormsApp6.DAL;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.UI
{
    /// <summary>
    /// 预警列表窗体
    /// </summary>
    public partial class AlertListForm : Form
    {
        private UnitOfWork _unitOfWork;
        private AlertService _alertService;
        private DataGridView dataGridView;
        private ToolStripComboBox comboStatus;
        private ToolStripComboBox comboAlertType;
        private BindingSource bindingSource;

        public AlertListForm()
        {
            InitializeComponent();
            _unitOfWork = new UnitOfWork(new WarehouseDbContext());
            _alertService = new AlertService(_unitOfWork);
            bindingSource = new BindingSource();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // 窗体设置
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1200, 700);
            this.Name = "AlertListForm";
            this.Text = "库存预警列表";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Load += AlertListForm_Load;

            // 创建工具栏
            CreateToolStrip();

            // 创建数据网格
            CreateDataGridView();

            this.ResumeLayout(false);
        }

        private void CreateToolStrip()
        {
            var toolStrip = new ToolStrip
            {
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(240, 242, 245),
                RenderMode = ToolStripRenderMode.System
            };

            // 状态标签
            toolStrip.Items.Add(new ToolStripLabel("状态："));

            // �状态下拉框
            comboStatus = new ToolStripComboBox
            {
                Width = 100,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboStatus.Items.AddRange(new object[] { "全部", "未处理", "已处理" });
            comboStatus.SelectedIndex = 0;
            toolStrip.Items.Add(comboStatus);

            // 预警类型标签
            toolStrip.Items.Add(new ToolStripLabel("  预警类型："));

            // 预警类型下拉框
            comboAlertType = new ToolStripComboBox
            {
                Width = 100,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            comboAlertType.Items.AddRange(new object[] { "全部", "低库存", "预警库存", "高库存" });
            comboAlertType.SelectedIndex = 0;
            toolStrip.Items.Add(comboAlertType);

            // 查询按钮
            var btnSearch = new ToolStripButton("查询")
            {
                ImageScaling = ToolStripItemImageScaling.None,
                ForeColor = Color.FromArgb(33, 150, 243)
            };
            btnSearch.Click += (s, e) => SearchData();
            toolStrip.Items.Add(btnSearch);

            // 重置按钮
            var btnReset = new ToolStripButton("重置")
            {
                ForeColor = Color.FromArgb(33, 150, 243)
            };
            btnReset.Click += (s, e) =>
            {
                comboStatus.SelectedIndex = 0;
                comboAlertType.SelectedIndex = 0;
                SearchData();
            };
            toolStrip.Items.Add(btnReset);

            toolStrip.Items.Add(new ToolStripSeparator());

            // 批量处理按钮
            var btnProcess = new ToolStripButton("批量处理")
            {
                ForeColor = Color.FromArgb(76, 175, 80)
            };
            btnProcess.Click += (s, e) => ProcessAlerts();
            toolStrip.Items.Add(btnProcess);

            // 自动检查按钮
            var btnAutoCheck = new ToolStripButton("自动检查")
            {
                ForeColor = Color.FromArgb(33, 150, 243)
            };
            btnAutoCheck.Click += (s, e) => AutoCheckAlerts();
            toolStrip.Items.Add(btnAutoCheck);

            this.Controls.Add(toolStrip);
        }

        private void CreateDataGridView()
        {
            dataGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = true,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(229, 229, 229),
                RowHeadersVisible = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(240, 242, 245),
                    ForeColor = Color.FromArgb(51, 51, 51),
                    Font = new Font("微软雅黑", 9F, FontStyle.Bold),
                    Padding = new Padding(5, 8, 5, 8)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Padding = new Padding(5, 8, 5, 8),
                    Font = new Font("微软雅黑", 9F)
                },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(250, 250, 250)
                }
            };

            // 添加列
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "AlertId",
                HeaderText = "ID",
                DataPropertyName = "AlertId",
                Visible = false
            });

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductCode",
                HeaderText = "商品编码",
                DataPropertyName = "ProductCode",
                Width = 120
            });

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProductName",
                HeaderText = "商品名称",
                DataPropertyName = "ProductName",
                Width = 200
            });

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "AlertType",
                HeaderText = "预警类型",
                DataPropertyName = "AlertType",
                Width = 100
            });

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CurrentQuantity",
                HeaderText = "当前数量",
                DataPropertyName = "CurrentQuantity",
                Width = 100
            });

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "AlertThreshold",
                HeaderText = "预警阈值",
                DataPropertyName = "AlertThreshold",
                Width = 100
            });

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "AlertMessage",
                HeaderText = "预警信息",
                DataPropertyName = "AlertMessage",
                Width = 300
            });

            dataGridView.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "IsProcessed",
                HeaderText = "已处理",
                DataPropertyName = "IsProcessed",
                Width = 80
            });

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreateTime",
                HeaderText = "创建时间",
                DataPropertyName = "CreateTime",
                Width = 160
            });

            dataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ProcessTime",
                HeaderText = "处理时间",
                DataPropertyName = "ProcessTime",
                Width = 160
            });

            dataGridView.DataSource = bindingSource;

            this.Controls.Add(dataGridView);
        }

        private void AlertListForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var data = _alertService.GetAlertList();
                bindingSource.DataSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载数据失败：{ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchData()
        {
            try
            {
                bool? isProcessed = comboStatus.SelectedIndex == 0 ? (bool?)null :
                    comboStatus.SelectedIndex == 1 ? false : true;
                string typeFilter = comboAlertType.SelectedIndex == 0 ? null :
                    comboAlertType.SelectedItem?.ToString();

                var data = _alertService.SearchAlerts(isProcessed, typeFilter);
                bindingSource.DataSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"查询失败：{ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProcessAlerts()
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("请选择要处理的预警记录！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                foreach (DataGridViewRow row in dataGridView.SelectedRows)
                {
                    dynamic alert = row.DataBoundItem;
                    if (alert != null && !(bool)alert.IsProcessed)
                    {
                        _alertService.ProcessAlert((int)alert.AlertId, 1);
                    }
                }
                LoadData();
                MessageBox.Show("预警处理成功！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"处理预警失败：{ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AutoCheckAlerts()
        {
            try
            {
                _alertService.AutoCheckAlerts();
                LoadData();
                MessageBox.Show("预警检查完成！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"预警检查失败：{ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _unitOfWork?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
