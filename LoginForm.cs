using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Практика
{
    public partial class LoginForm : Form
    {
        private string connectionString = @"Data Source=localhost\SQLEXPRESS01;Initial Catalog=Practica;Integrated Security=True";
        private TextBox txtEmail;
        private TextBox txtPassword;

        public LoginForm()
        {
            ApplyCustomDesign();
        }

        private void ApplyCustomDesign()
        {
            this.Text = "Вход в систему";
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 12);
            this.BackColor = ColorTranslator.FromHtml("#FFFFFF");

            Panel mainPanel = new Panel
            {
                BackColor = ColorTranslator.FromHtml("#F4E8D3"),
                Size = new Size(500, 400),
                Location = new Point((this.ClientSize.Width - 500) / 2, (this.ClientSize.Height - 400) / 2),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(mainPanel);

            Label lblTitle = new Label
            {
                Text = "Вход в систему",
                Font = new Font("Segoe UI", 24, System.Drawing.FontStyle.Bold),
                ForeColor = ColorTranslator.FromHtml("#67BA80"),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(450, 50),
                Location = new Point(25, 40),
                BackColor = Color.Transparent
            };
            mainPanel.Controls.Add(lblTitle);

            Label lblEmail = new Label
            {
                Text = "Имя пользователя",
                Font = new Font("Segoe UI", 14),
                ForeColor = ColorTranslator.FromHtml("#67BA80"),
                Location = new Point(60, 120),
                Size = new Size(150, 25),
                BackColor = Color.Transparent
            };
            mainPanel.Controls.Add(lblEmail);

            txtEmail = new TextBox
            {
                Name = "txtEmail",
                Location = new Point(60, 150),
                Size = new Size(380, 35),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 12),
                BackColor = Color.White
            };
            mainPanel.Controls.Add(txtEmail);

            Label lblPassword = new Label
            {
                Text = "Пароль",
                Font = new Font("Segoe UI", 14),
                ForeColor = ColorTranslator.FromHtml("#67BA80"),
                Location = new Point(60, 200),
                Size = new Size(100, 25),
                BackColor = Color.Transparent
            };
            mainPanel.Controls.Add(lblPassword);

            txtPassword = new TextBox
            {
                Name = "txtPassword",
                Location = new Point(60, 230),
                Size = new Size(380, 35),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '*',
                Font = new Font("Segoe UI", 12),
                BackColor = Color.White
            };
            mainPanel.Controls.Add(txtPassword);

            Button btnLogin = new Button
            {
                Text = "Вход",
                BackColor = ColorTranslator.FromHtml("#67BA80"),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, System.Drawing.FontStyle.Bold),
                Size = new Size(200, 50),
                Location = new Point(150, 300),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            mainPanel.Controls.Add(btnLogin);

            this.Resize += (sender, e) =>
            {
                mainPanel.Location = new Point((this.ClientSize.Width - mainPanel.Width) / 2, (this.ClientSize.Height - mainPanel.Height) / 2);
            };
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            var authService = new AuthService(connectionString);
            var result = authService.Login(email, password);

            if (!result.Success)
            {
                MessageBox.Show(result.ErrorMessage, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Добро пожаловать, {result.EmployeeName}!", "Успешный вход", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Hide();

            switch (result.Role)
            {
                case "Администратор системы":
                    new AdminForm().Show();
                    break;
                case "Менеджер":
                    new ManagerForm().Show();
                    break;
                case "Партнер":
                    new PartnerForm().Show();
                    break;
                case "Поставщик":
                    new SupplierForm().Show();
                    break;
                case "Кладовщик":
                    new WarehouseWorkerForm().Show();
                    break;
                default:
                    MessageBox.Show("Неизвестная роль. Обратитесь к администратору.", "Ошибка роли", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Show();
                    break;
            }
        }
    }
}