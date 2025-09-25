using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Практика
{
    public partial class SupplierForm : Form
    {
        private string connectionString = @"Data Source=localhost\SQLEXPRESS01;Initial Catalog=Practica;Integrated Security=True";

        public SupplierForm()
        {
            InitializeComponent();
            LoadData();
            SetupEventHandlers();

            // Подключаем событие Load (вместо ручного вызова)
            this.Load += SupplierForm_Load;
        }

        private void LoadData()
        {
            LoadЗаявкиПоставщикам();
            LoadПозицииЗаявокПоставщикам();
        }

        private void LoadЗаявкиПоставщикам()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM dbo.Заявки_Поставщикам";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewПоставки.DataSource = dataTable;
                    dataGridViewМояЗаявка.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявок поставщикам: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadПозицииЗаявокПоставщикам()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM dbo.Позиции_Заявки_Поставщикам";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewПозиции.DataSource = dataTable;
                    dataGridViewпПозицииЗаявокНаПоставку.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки позиций: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupEventHandlers()
        {
            dataGridViewПоставки.SelectionChanged += DataGridViewПоставки_SelectionChanged;

            buttonДобавитьЗаявку.Click += buttonДобавитьЗаявку_Click;
            buttonПоискПоставщики.Click += buttonПоискПоставщики_Click;
            buttonПоиск.Click += buttonПоиск_Click;
            buttonПоискПозиций.Click += buttonПоискПозиций_Click;
        }

        private void DataGridViewПоставки_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewПоставки.SelectedRows.Count > 0)
            {
                var row = dataGridViewПоставки.SelectedRows[0];
                textBoxIDЗаявки.Text = row.Cells["Id_Заявки_Поставщику"].Value?.ToString() ?? "";
                LoadSumForCurrentRequest();
                comboBoxСтатус.Text = row.Cells["Статус_Заявки"].Value?.ToString() ?? "";
                comboBoxПредоплата.Text = row.Cells["Предоплата"]?.Value?.ToString() == "True" ? "Да" : "Нет";
            }
        }

        private void LoadSumForCurrentRequest()
        {
            if (string.IsNullOrWhiteSpace(textBoxIDЗаявки.Text) || !int.TryParse(textBoxIDЗаявки.Text, out int requestId))
            {
                textBoxСумма.Text = "0.00";
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT ISNULL(SUM(Итоговая_Цена), 0) AS TotalSum 
                        FROM dbo.Позиции_Заявки_Поставщикам 
                        WHERE Id_Заявки_Поставщику = @requestId";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@requestId", requestId);
                        object result = cmd.ExecuteScalar();
                        textBoxСумма.Text = result != null && decimal.TryParse(result.ToString(), out decimal total)
                            ? total.ToString("F2")
                            : "0.00";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка расчета суммы: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxСумма.Text = "0.00";
            }
        }

        private void buttonДобавитьЗаявку_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxIDЗаявки.Text) || !int.TryParse(textBoxIDЗаявки.Text, out int requestId))
            {
                MessageBox.Show("Выберите корректную заявку.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        UPDATE dbo.Заявки_Поставщикам 
                        SET 
                            Статус_Заявки = @status,
                            Предоплата = @prepayment,
                            Сумма = @total
                        WHERE Id_Заявки_Поставщику = @id";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", requestId);
                        cmd.Parameters.AddWithValue("@status", comboBoxСтатус.Text);
                        cmd.Parameters.AddWithValue("@prepayment", comboBoxПредоплата.Text == "Да");
                        cmd.Parameters.AddWithValue("@total", decimal.Parse(textBoxСумма.Text));

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            MessageBox.Show($"Заявка {requestId} успешно обновлена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadЗаявкиПоставщикам();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления заявки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonПоискПоставщики_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxПоискПоставщики.Text, out int requestId))
            {
                MessageBox.Show("Введите корректный ID заявки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM dbo.Позиции_Заявки_Поставщикам WHERE Id_Заявки_Поставщику = @id";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", requestId);
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridViewПозиции.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска позиций: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonПоиск_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxПоиск.Text, out int supplierId))
            {
                MessageBox.Show("Введите корректный ID поставщика.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM dbo.Заявки_Поставщикам WHERE Id_Поставщика = @supplierId";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@supplierId", supplierId);
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridViewМояЗаявка.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска заявок: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonПоискПозиций_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBoxIDПозиций.Text, out int requestId))
            {
                MessageBox.Show("Введите корректный ID заявки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM dbo.Позиции_Заявки_Поставщикам WHERE Id_Заявки_Поставщику = @id";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", requestId);
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridViewпПозицииЗаявокНаПоставку.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска позиций: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SupplierForm_Load(object sender, EventArgs e)
        {
            comboBoxСтатус.Items.Clear();
            comboBoxСтатус.Items.AddRange(new string[] { "Новая", "В работе", "Выполнена", "Отменена" });
            comboBoxСтатус.SelectedIndex = 0;

            comboBoxПредоплата.Items.Clear();
            comboBoxПредоплата.Items.AddRange(new string[] { "Да", "Нет" });
            comboBoxПредоплата.SelectedIndex = 0;
        }
    }
}