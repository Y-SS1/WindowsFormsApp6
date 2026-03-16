using System;
using System.Drawing;
using System.Windows.Forms;
using WindowsFormsApp6.BLL;
using WindowsFormsApp6.DAL;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.UI
{
    /// <summary>
    /// 登录窗体
    /// </summary>
    public partial class LoginForm : Form
    {
        private UnitOfWork _unitOfWork;
        private PermissionService _permissionService;

        public LoginForm()
        {
            InitializeComponent();
            _unitOfWork = new UnitOfWork(new WarehouseDbContext());
            _permissionService = new PermissionService(_unitOfWork);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(450, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "仓储管理系统 - 登录";
            this.Load += LoginForm_Load;

            this.ResumeLayout(false);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            CreateLoginUI();
        }

        private void CreateLoginUI()
        {
            // 主面板
            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 242, 245)
            };
            this.Controls.Add(mainPanel);

            // 标题标签
            var titleLabel = new Label
            {
                Text = "仓储管理系统",
                Font = new Font("微软雅黑", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 150, 243),
                AutoSize = true,
                Location = new Point(110, 30)
            };
            mainPanel.Controls.Add(titleLabel);

            // 用户名标签
            var usernameLabel = new Label
            {
                Text = "用户名：",
                Location = new Point(50, 90),
                Size = new Size(80, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };
            mainPanel.Controls.Add(usernameLabel);

            // 用户名文本框
            var usernameTextEdit = new TextBox
            {
                Location = new Point(140, 90),
                Size = new Size(250, 30),
                Name = "usernameTextEdit"
            };
            mainPanel.Controls.Add(usernameTextEdit);

            // 密码标签
            var passwordLabel = new Label
            {
                Text = "密  码：",
                Location = new Point(50, 130),
                Size = new Size(80, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };
            mainPanel.Controls.Add(passwordLabel);

            // 密码文本框
            var passwordTextEdit = new TextBox
            {
                Location = new Point(140, 130),
                Size = new Size(250, 30),
                Name = "passwordTextEdit",
                PasswordChar = '●'
            };
            mainPanel.Controls.Add(passwordTextEdit);

            // 登录按钮
            var loginButton = new Button
            {
                Text = "登  录",
                Location = new Point(140, 190),
                Size = new Size(115, 40),
                Name = "loginButton",
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 10F)
            };
            loginButton.Click += (s, args) =>
            {
                var username = usernameTextEdit.Text.Trim();
                var password = passwordTextEdit.Text.Trim();

                if (string.IsNullOrEmpty(username))
                {
                    MessageBox.Show("请输入用户名！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    usernameTextEdit.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("请输入密码！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    passwordTextEdit.Focus();
                    return;
                }

                try
                {
                    var user = _permissionService.Login(username, password);
                    if (user != null)
                    {
                        // 登录成功，打开主窗体
                        Hide();
                        var mainForm = new MainForm(user);
                        mainForm.FormClosed += (sender, e) => Application.Exit();
                        mainForm.Show();
                    }
                    else
                    {
                        MessageBox.Show("用户名或密码错误！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        passwordTextEdit.Text = "";
                        passwordTextEdit.Focus();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"登录失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            mainPanel.Controls.Add(loginButton);

            // 取消按钮
            var cancelButton = new Button
            {
                Text = "取  消",
                Location = new Point(275, 190),
                Size = new Size(115, 40),
                Name = "cancelButton",
                FlatStyle = FlatStyle.Flat,
                Font = new Font("微软雅黑", 10F)
            };
            cancelButton.Click += (s, args) => Application.Exit();
            mainPanel.Controls.Add(cancelButton);

            // 默认按钮设置为登录按钮
            this.AcceptButton = loginButton;

            // 设置默认焦点
            usernameTextEdit.Focus();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 释放资源
            _unitOfWork?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
