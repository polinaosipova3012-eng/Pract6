using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Практика
{
    public partial class PartnerForm : Form
    {
        private string connectionString = @"Data Source=localhost\SQLEXPRESS01;Initial Catalog=Practica;Integrated Security=True";

        public PartnerForm()
        {
            InitializeComponent();
            LoadData();
            SetupEventHandlers();
        }

        private void LoadData()
        {
            LoadЗаявки();
            LoadТовары();
            LoadПозиции();
        }

        private void LoadЗаявки()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM dbo.Заявки_Партнеров";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявок: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadТовары()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT Id_Товара, Название, Цена FROM dbo.Товары";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewТовары.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadПозиции()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM dbo.Позиции_Заявки_Партнеров";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewПозиции.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки позиций: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupEventHandlers()
        {
            // Обработка выбора строки в таблице Товары
            dataGridViewТовары.SelectionChanged += DataGridViewТовары_SelectionChanged;

            // Обработка изменения количества или цены — пересчёт итоговой суммы
            textBoxКоличество.TextChanged += CalculateTotalPrice_TextChanged;
            textBoxЦенаЗаЕдиницу.TextChanged += CalculateTotalPrice_TextChanged;

            // Обработчики кнопок
            buttonДобавитьЗаявку.Click += buttonДобавитьЗаявку_Click;
            buttonДобавитьПозиции.Click += buttonДобавитьПозиции_Click;
            buttonОформить.Click += buttonОформить_Click;
            buttonПоиск.Click += buttonПоиск_Click;
        }

        private void DataGridViewТовары_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewТовары.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridViewТовары.SelectedRows[0];
                textBoxIDТовараПозиции.Text = row.Cells["Id_Товара"].Value?.ToString() ?? "";
                textBoxЦенаЗаЕдиницу.Text = row.Cells["Цена"].Value?.ToString() ?? "";
                CalculateTotalPrice1();
            }
        }

        private void CalculateTotalPrice_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalPrice1();
        }

        private void CalculateTotalPrice1()
        {
            textBoxИтоговаяСумма.Text = PriceCalculator1.CalculateTotal1(
                textBoxКоличество.Text,
                textBoxЦенаЗаЕдиницу.Text
            );
        }

        private void buttonДобавитьЗаявку_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxIDПартнера.Text) ||
                string.IsNullOrWhiteSpace(textBoxIDСотрудника.Text))
            {
                MessageBox.Show("Заполните ID Партнера и ID Сотрудника.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO dbo.Заявки_Партнеров (Id_Партнера, Id_Сотрудника, Дата_Заявки, Дата_Отгрузки)
                        VALUES (@p1, @p2, @p3, @p4);
                        SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@p1", int.Parse(textBoxIDПартнера.Text));
                        cmd.Parameters.AddWithValue("@p2", int.Parse(textBoxIDСотрудника.Text));
                        cmd.Parameters.AddWithValue("@p3", dateTimePickerДатаЗаявки.Value);
                        cmd.Parameters.AddWithValue("@p4", dateTimePickerДатаОтгрузки.Value);

                        var result = cmd.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int newId))
                        {
                            textBoxIDЗаявки.Text = newId.ToString();
                            MessageBox.Show($"Заявка создана. ID: {newId}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadЗаявки();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonДобавитьПозиции_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxIDЗаявкиПозиции.Text) ||
                string.IsNullOrWhiteSpace(textBoxIDТовараПозиции.Text) ||
                string.IsNullOrWhiteSpace(textBoxКоличество.Text) ||
                string.IsNullOrWhiteSpace(textBoxЦенаЗаЕдиницу.Text))
            {
                MessageBox.Show("Заполните все поля для добавления позиции.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            buttonДобавитьПозиции.Enabled = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        INSERT INTO dbo.Позиции_Заявки_Партнеров (Id_Заявки, Id_Товара, Количество, Цена_За_Единицу, Итоговая_Цена)
                        VALUES (@z, @t, @k, @c, @s);
                        SELECT SCOPE_IDENTITY();";

                    decimal qty = decimal.Parse(textBoxКоличество.Text);
                    decimal price = decimal.Parse(textBoxЦенаЗаЕдиницу.Text);
                    decimal total = qty * price;

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@z", int.Parse(textBoxIDЗаявкиПозиции.Text));
                        cmd.Parameters.AddWithValue("@t", int.Parse(textBoxIDТовараПозиции.Text));
                        cmd.Parameters.AddWithValue("@k", qty);
                        cmd.Parameters.AddWithValue("@c", price);
                        cmd.Parameters.AddWithValue("@s", total);

                        var result = cmd.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int newId))
                        {
                            MessageBox.Show($"Позиция добавлена. ID: {newId}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearPositionInputs();
                            LoadПозиции();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                buttonДобавитьПозиции.Enabled = true;
            }
        }

        private void buttonОформить_Click(object sender, EventArgs e)
        {
            ClearPositionInputs();
            MessageBox.Show("Форма очищена. Можно добавлять новые позиции.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonПоиск_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxПоиск.Text))
            {
                MessageBox.Show("Введите ID Партнера для поиска.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int partnerId;
                if (!int.TryParse(textBoxПоиск.Text, out partnerId))
                {
                    MessageBox.Show("ID Партнера должен быть целым числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM dbo.Заявки_Партнеров WHERE Id_Партнера = @partnerId";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@partnerId", partnerId);
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridViewМояЗаявка.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearPositionInputs()
        {
            textBoxIDПозиции.Clear();
            textBoxIDЗаявкиПозиции.Clear();
            textBoxIDТовараПозиции.Clear();
            textBoxКоличество.Clear();
            textBoxЦенаЗаЕдиницу.Clear();
            textBoxИтоговаяСумма.Text = "0.00";
        }
    }
}