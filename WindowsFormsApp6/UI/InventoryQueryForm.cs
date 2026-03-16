using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WindowsFormsApp6.BLL;
using WindowsFormsApp6.DAL;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.UI
{
    /// <summary>
    /// 库存查询窗体
    /// </summary>
    public partial class InventoryQueryForm : Form
    {
        private UnitOfWork _unitOfWork;
        private InventoryService _inventoryService;
        private DataGridView dataGridView;
        private ComboBox comboCategory;
        private ComboBox comboZone;
        private TextBox txtProduct;
        private TextBox txtLocation;

        public InventoryQueryForm()
        {
            InitializeComponent();
            _unitOfWork = new UnitOfWork(new WarehouseDbContext());
            _inventoryService = new InventoryService(_unitOfWork);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // InventoryQueryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1286, 635);
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "InventoryQueryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "库存查询";
            this.Load += new System.EventHandler(this.InventoryQueryForm_Load);
            this.ResumeLayout(false);

        }

        private void InventoryQueryForm_Load(object sender, EventArgs e)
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

            var btnRefresh = new ToolStripButton("刷新", null, (s, e) => LoadData());
            var btnExport = new ToolStripButton("导出Excel", null, (s, e) => ExportData());

            toolStrip.Items.AddRange(new ToolStripItem[] { btnRefresh, new ToolStripSeparator(), btnExport });
            this.Controls.Add(toolStrip);

            // 创建搜索面板
            var searchPanel = new GroupBox
            {
                Text = "查询条件",
                Dock = DockStyle.Top,
                Height = 110,
                Top = 25
            };

            // 第一行查询条件
            var labelCategory = new Label
            {
                Text = "商品分类：",
                Location = new Point(20, 25),
                Size = new Size(80, 25)
            };
            searchPanel.Controls.Add(labelCategory);

            comboCategory = new ComboBox
            {
                Location = new Point(100, 25),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            LoadCategories();
            searchPanel.Controls.Add(comboCategory);

            var labelZone = new Label
            {
                Text = "区域：",
                Location = new Point(270, 25),
                Size = new Size(60, 25)
            };
            searchPanel.Controls.Add(labelZone);

            comboZone = new ComboBox
            {
                Location = new Point(330, 25),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            LoadZones();
            searchPanel.Controls.Add(comboZone);

            // 第二行查询条件
            var labelProduct = new Label
            {
                Text = "商品：",
                Location = new Point(20, 60),
                Size = new Size(80, 25)
            };
            searchPanel.Controls.Add(labelProduct);

            txtProduct = new TextBox
            {
                Location = new Point(100, 60),
                Size = new Size(150, 25),
                Name = "txtProduct"
            };
            searchPanel.Controls.Add(txtProduct);

            var labelLocation = new Label
            {
                Text = "库位：",
                Location = new Point(270, 60),
                Size = new Size(60, 25)
            };
            searchPanel.Controls.Add(labelLocation);

            txtLocation = new TextBox
            {
                Location = new Point(330, 60),
                Size = new Size(150, 25),
                Name = "txtLocation"
            };
            searchPanel.Controls.Add(txtLocation);

            var btnSearch = new Button
            {
                Text = "查询",
                Location = new Point(500, 55),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSearch.Click += (s, e) => SearchData();
            searchPanel.Controls.Add(btnSearch);

            var btnReset = new Button
            {
                Text = "重置",
                Location = new Point(590, 55),
                Size = new Size(80, 30),
                FlatStyle = FlatStyle.Flat
            };
            btnReset.Click += (s, e) => ResetSearch();
            searchPanel.Controls.Add(btnReset);

            this.Controls.Add(searchPanel);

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
                AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(240, 242, 245) },
                RowHeadersWidth = 50
            };

            // 设置列
            dataGridView.Columns.Add("InventoryId", "ID");
            dataGridView.Columns["InventoryId"].Visible = false;

            dataGridView.Columns.Add("ProductCode", "商品编码");
            dataGridView.Columns["ProductCode"].Width = 120;

            dataGridView.Columns.Add("ProductName", "商品名称");
            dataGridView.Columns["ProductName"].Width = 150;

            dataGridView.Columns.Add("CategoryName", "商品分类");
            dataGridView.Columns["CategoryName"].Width = 100;

            dataGridView.Columns.Add("Quantity", "库存数量");
            dataGridView.Columns["Quantity"].Width = 80;
            dataGridView.Columns["Quantity"].DefaultCellStyle.Format = "N0";

            dataGridView.Columns.Add("Unit", "单位");
            dataGridView.Columns["Unit"].Width = 60;

            dataGridView.Columns.Add("LocationCode", "库位编码");
            dataGridView.Columns["LocationCode"].Width = 100;

            dataGridView.Columns.Add("ZoneName", "区域名称");
            dataGridView.Columns["ZoneName"].Width = 100;

            dataGridView.Columns.Add("Volume", "体积(m³)");
            dataGridView.Columns["Volume"].Width = 80;
            dataGridView.Columns["Volume"].DefaultCellStyle.Format = "F3";

            dataGridView.Columns.Add("Weight", "重量(kg)");
            dataGridView.Columns["Weight"].Width = 80;
            dataGridView.Columns["Weight"].DefaultCellStyle.Format = "F2";

            dataGridView.Columns.Add("InboundDate", "入库日期");
            dataGridView.Columns["InboundDate"].Width = 120;

            dataGridView.Columns.Add("ExpiryDate", "有效期至");
            dataGridView.Columns["ExpiryDate"].Width = 100;

            this.Controls.Add(dataGridView);
        }

        private void LoadData()
        {
            try
            {
                var data = _inventoryService.GetInventorySummary();
                dataGridView.DataSource = data;
                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载数据失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchData()
        {
            try
            {
                int? categoryId = null;
                if (comboCategory.SelectedIndex > 0)
                {
                    var selectedItem = comboCategory.SelectedItem as dynamic;
                    categoryId = selectedItem?.CategoryId;
                }

                int? zoneId = null;
                if (comboZone.SelectedIndex > 0)
                {
                    var selectedItem = comboZone.SelectedItem as dynamic;
                    zoneId = selectedItem?.ZoneId;
                }

                string productKeyword = string.IsNullOrWhiteSpace(txtProduct.Text) ? null : txtProduct.Text.Trim();
                string locationKeyword = string.IsNullOrWhiteSpace(txtLocation.Text) ? null : txtLocation.Text.Trim();

                var data = _inventoryService.GetInventorySummary(null, zoneId, categoryId, productKeyword, locationKeyword);
                dataGridView.DataSource = data;
                UpdateSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"查询失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetSearch()
        {
            comboCategory.SelectedIndex = 0;
            comboZone.SelectedIndex = 0;
            txtProduct.Text = "";
            txtLocation.Text = "";
            LoadData();
        }

        private void LoadCategories()
        {
            try
            {
                comboCategory.Items.Clear();
                comboCategory.Items.Add(new { CategoryId = (int?)null, CategoryName = "全部" });
                comboCategory.SelectedIndex = 0;

                var categories = _unitOfWork.ProductCategoryRepository.GetAll()
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.CategoryName)
                    .Select(c => new { c.CategoryId, c.CategoryName })
                    .ToList();

                foreach (var category in categories)
                {
                    comboCategory.Items.Add(category);
                }

                comboCategory.DisplayMember = "CategoryName";
                comboCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载商品分类失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadZones()
        {
            try
            {
                comboZone.Items.Clear();
                comboZone.Items.Add(new { ZoneId = (int?)null, ZoneName = "全部" });
                comboZone.SelectedIndex = 0;

                var zones = _unitOfWork.ZoneRepository.GetAll()
                    .Where(z => z.IsActive)
                    .OrderBy(z => z.ZoneName)
                    .Select(z => new { z.ZoneId, z.ZoneName })
                    .ToList();

                foreach (var zone in zones)
                {
                    comboZone.Items.Add(zone);
                }

                comboZone.DisplayMember = "ZoneName";
                comboZone.ValueMember = "ZoneId";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载区域信息失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateSummary()
        {
            if (dataGridView.DataSource == null) return;

            var data = dataGridView.DataSource as IEnumerable<dynamic>;
            if (data == null) return;

            int totalQuantity = 0;
            decimal totalVolume = 0;
            decimal totalWeight = 0;

            foreach (var item in data)
            {
                totalQuantity += item.库存数量 ?? 0;
                totalVolume += item.体积_m3_ ?? 0;
                totalWeight += item.重量_kg_ ?? 0;
            }

            this.Text = $"库存查询 - 共 {data.Count()} 条记录 | 总数量: {totalQuantity:N0} | 总体积: {totalVolume:F3} m³ | 总重量: {totalWeight:F2} kg";
        }

        private void ExportData()
        {
            try
            {
                if (dataGridView.Rows.Count == 0)
                {
                    MessageBox.Show("没有数据可导出！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "CSV文件|*.csv",
                    Title = "导出库存数据",
                    FileName = $"库存查询_{DateTime.Now:yyyyMMddHHmmss}.csv"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToCsv(saveFileDialog.FileName);
                    MessageBox.Show("导出成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCsv(string filePath)
        {
            using (var writer = new System.IO.StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                // 写入表头
                var headers = new List<string>();
                foreach (DataGridViewColumn column in dataGridView.Columns)
                {
                    if (column.Visible)
                    {
                        headers.Add($"\"{column.HeaderText}\"");
                    }
                }
                writer.WriteLine(string.Join(",", headers));

                // 写入数据
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    var values = new List<string>();
                    foreach (DataGridViewColumn column in dataGridView.Columns)
                    {
                        if (column.Visible)
                        {
                            var value = row.Cells[column.Index].Value?.ToString() ?? "";
                            values.Add($"\"{value.Replace("\"", "\"\"")}\"");
                        }
                    }
                    writer.WriteLine(string.Join(",", values));
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _unitOfWork?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
