using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Практика
{
    public partial class ManagerForm : Form
    {
        private string connectionString = @"Data Source=localhost\SQLEXPRESS01;Initial Catalog=Practica;Integrated Security=True";

        public ManagerForm()
        {
            InitializeComponent();
            LoadData();
            SetupEventHandlers();

            // Подключаем событие Load для инициализации комбобоксов
            this.Load += ManagerForm_Load;
        }

        private void LoadData()
        {
            LoadЗаявкиПартнерам();
            LoadПозицииПартнерам();
            LoadЗаявкиПоставщикам();
            LoadТовары();
            LoadПозицииПоставщикам();
            LoadПоступленияНаСклад();
        }

        private void LoadЗаявкиПартнерам()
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
                    dataGridViewПартнерыЗаявкиМенеджер.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявок партнерам: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadПозицииПартнерам()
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
                    dataGridViewПозицииМенеджерПартнеры.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки позиций заявок партнерам: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
                    dataGridViewЗаявкаПоставщику.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявок поставщикам: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    dataGridViewТоварыМенеджер.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadПозицииПоставщикам()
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
                    dataGridViewПозицииМенеджер.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки позиций поставщикам: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadПоступленияНаСклад()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM dbo.Поступления_На_Склад";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewПоступленияНаСкладМенеджер.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки поступлений на склад: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupEventHandlers()
        {
            // Обработка выбора строки в таблице Заявки_Партнеров
            dataGridViewПартнерыЗаявкиМенеджер.SelectionChanged += DataGridViewПартнерыЗаявкиМенеджер_SelectionChanged;

            // Обработка выбора строки в таблице Товары
            dataGridViewТоварыМенеджер.SelectionChanged += DataGridViewТоварыМенеджер_SelectionChanged;

            // Обработка изменения количества или цены — пересчёт итоговой суммы
            textBoxКоличествоМненеджер.TextChanged += TextBoxКоличествоМненеджер_TextChanged;
            textBoxЦенаЗаЕдиницуМенеджер.TextChanged += TextBoxЦенаЗаЕдиницуМенеджер_TextChanged;

            // Обработчики кнопок
            buttonДобавитьЗаявкуПоставщику.Click += buttonДобавитьЗаявкуПоставщику_Click;
            buttonДобавитьПозиции.Click += buttonДобавитьПозиции_Click;
            buttonОформить.Click += buttonОформить_Click;
            buttonДобавитьЗаявкуМенеджер.Click += buttonДобавитьЗаявкуМенеджер_Click;
            buttonОдобритьМенеджер.Click += buttonОдобритьМенеджер_Click;
            buttonПоискПартнерыМенеджер.Click += buttonПоискПартнерыМенеджер_Click;
            buttonПоискПоступленияМенеджер.Click += buttonПоискПоступленияМенеджер_Click;
        }

        private void DataGridViewПартнерыЗаявкиМенеджер_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewПартнерыЗаявкиМенеджер.SelectedRows.Count > 0)
            {
                var row = dataGridViewПартнерыЗаявкиМенеджер.SelectedRows[0];
                textBoxIDЗаявки.Text = row.Cells["Id_Заявки"].Value?.ToString() ?? "";

                // Загружаем сумму по этой заявке
                LoadSumForCurrentRequestPartner();

                // Заполняем статус, предоплату, скидку и срок
                comboBoxСтатусМенеджер.Text = row.Cells["Статус_Заявки"].Value?.ToString() ?? "";
                comboBoxПредоплатаМенеджер.Text = row.Cells["Предоплата"].Value?.ToString() == "True" ? "Да" : "Нет";
                textBoxСкидкаМенеджер.Text = row.Cells["Скидка"].Value?.ToString() ?? "";
                comboBoxСрокМенеджер.Text = row.Cells["Срок_Предоплаты"].Value?.ToString() ?? "";
            }
        }

        private void LoadSumForCurrentRequestPartner()
        {
            if (string.IsNullOrWhiteSpace(textBoxIDЗаявки.Text) || !int.TryParse(textBoxIDЗаявки.Text, out int requestId))
            {
                textBoxСуммаМенеджер.Text = "0.00";
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT ISNULL(SUM(Итоговая_Цена), 0) AS TotalSum 
                        FROM dbo.Позиции_Заявки_Партнеров 
                        WHERE Id_Заявки = @requestId";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@requestId", requestId);
                        object result = cmd.ExecuteScalar();
                        if (result != null && decimal.TryParse(result.ToString(), out decimal total))
                        {
                            textBoxСуммаМенеджер.Text = total.ToString("F2");
                        }
                        else
                        {
                            textBoxСуммаМенеджер.Text = "0.00";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка расчета суммы: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxСуммаМенеджер.Text = "0.00";
            }
        }

        private void DataGridViewТоварыМенеджер_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewТоварыМенеджер.SelectedRows.Count > 0)
            {
                var row = dataGridViewТоварыМенеджер.SelectedRows[0];
                textBoxIDТовараПозицииМенеджер.Text = row.Cells["Id_Товара"].Value?.ToString() ?? "";
                textBoxЦенаЗаЕдиницуМенеджер.Text = row.Cells["Цена"].Value?.ToString() ?? "";
                CalculateTotalPrice();
            }
        }

        private void TextBoxКоличествоМненеджер_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalPrice();
        }

        private void TextBoxЦенаЗаЕдиницуМенеджер_TextChanged(object sender, EventArgs e)
        {
            CalculateTotalPrice();
        }

        private void CalculateTotalPrice()
        {
            textBoxИтоговаяСуммаМенеджер.Text = PriceCalculator.CalculateTotal(
                textBoxКоличествоМненеджер.Text,
                textBoxЦенаЗаЕдиницуМенеджер.Text
            );
        }

        private void buttonДобавитьЗаявкуПоставщику_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxПоставщикЗаявка.Text) ||
                string.IsNullOrWhiteSpace(textBoxСотрудникЗаявка.Text))
            {
                MessageBox.Show("Пожалуйста, заполните ID Поставщика и ID Сотрудника.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string insertQuery = @"
                        INSERT INTO dbo.Заявки_Поставщикам (
                            Id_Поставщика, 
                            Id_Сотрудника, 
                            Дата_Заявки, 
                            Дата_Приемки
                        ) VALUES (
                            @IdПоставщика, 
                            @IdСотрудника, 
                            @ДатаЗаявки, 
                            @ДатаПриемки
                        );
                        SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@IdПоставщика", int.Parse(textBoxПоставщикЗаявка.Text));
                        command.Parameters.AddWithValue("@IdСотрудника", int.Parse(textBoxСотрудникЗаявка.Text));
                        command.Parameters.AddWithValue("@ДатаЗаявки", dateTimePickerДатаЗаявки.Value);
                        command.Parameters.AddWithValue("@ДатаПриемки", dateTimePickerДатаПриемки.Value);

                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int newId))
                        {
                            MessageBox.Show($"Заявка успешно добавлена. ID новой заявки: {newId}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            textBoxЗаявкаПоставщику.Text = newId.ToString();
                            LoadЗаявкиПоставщикам(); // Обновляем таблицу
                        }
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("ID Поставщика и ID Сотрудника должны быть целыми числами.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления заявки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonДобавитьПозиции_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxIDЗаявкиПозицииМенеджер.Text) ||
                string.IsNullOrWhiteSpace(textBoxIDТовараПозицииМенеджер.Text) ||
                string.IsNullOrWhiteSpace(textBoxКоличествоМненеджер.Text) ||
                string.IsNullOrWhiteSpace(textBoxЦенаЗаЕдиницуМенеджер.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля позиции.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    int requestId = int.Parse(textBoxIDЗаявкиПозицииМенеджер.Text);
                    int productId = int.Parse(textBoxIDТовараПозицииМенеджер.Text);
                    decimal quantity = decimal.Parse(textBoxКоличествоМненеджер.Text);
                    decimal price = decimal.Parse(textBoxЦенаЗаЕдиницуМенеджер.Text);
                    decimal total = quantity * price;

                    // Проверяем, существует ли уже позиция с этим товаром в этой заявке
                    string checkQuery = @"
                        SELECT Id_Позиции 
                        FROM dbo.Позиции_Заявки_Поставщикам 
                        WHERE Id_Заявки_Поставщику = @requestId AND Id_Товара = @productId";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@requestId", requestId);
                        checkCmd.Parameters.AddWithValue("@productId", productId);

                        object existingId = checkCmd.ExecuteScalar();

                        if (existingId != null)
                        {
                            // Обновляем существующую позицию
                            string updateQuery = @"
                                UPDATE dbo.Позиции_Заявки_Поставщикам 
                                SET 
                                    Количество = Количество + @quantity,
                                    Итоговая_Цена = (Количество + @quantity) * Цена_За_Единицу
                                WHERE Id_Позиции = @id";

                            using (SqlCommand updateCmd = new SqlCommand(updateQuery, connection))
                            {
                                updateCmd.Parameters.AddWithValue("@id", existingId);
                                updateCmd.Parameters.AddWithValue("@quantity", quantity);

                                int rowsAffected = updateCmd.ExecuteNonQuery();
                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show($"Позиция обновлена. Товар добавлен к существующей строке.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    LoadПозицииПоставщикам(); // Обновляем таблицу
                                    ClearPositionInputs(); // Очищаем поля
                                }
                            }
                        }
                        else
                        {
                            // Добавляем новую позицию
                            string insertQuery = @"
                                INSERT INTO dbo.Позиции_Заявки_Поставщикам (
                                    Id_Заявки_Поставщику, 
                                    Id_Товара, 
                                    Количество, 
                                    Цена_За_Единицу, 
                                    Итоговая_Цена
                                ) VALUES (
                                    @IdЗаявки, 
                                    @IdТовара, 
                                    @Количество, 
                                    @ЦенаЗаЕдиницу, 
                                    @ИтоговаяСумма
                                );
                                SELECT SCOPE_IDENTITY();";

                            using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection))
                            {
                                insertCmd.Parameters.AddWithValue("@IdЗаявки", requestId);
                                insertCmd.Parameters.AddWithValue("@IdТовара", productId);
                                insertCmd.Parameters.AddWithValue("@Количество", quantity);
                                insertCmd.Parameters.AddWithValue("@ЦенаЗаЕдиницу", price);
                                insertCmd.Parameters.AddWithValue("@ИтоговаяСумма", total);

                                object result = insertCmd.ExecuteScalar();
                                if (result != null && int.TryParse(result.ToString(), out int newId))
                                {
                                    MessageBox.Show($"Позиция успешно добавлена. ID позиции: {newId}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    textBoxIDПозицииМенеджер.Text = newId.ToString();
                                    LoadПозицииПоставщикам(); // Обновляем таблицу
                                    ClearPositionInputs(); // Очищаем поля
                                }
                            }
                        }
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте правильность ввода числовых значений.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления позиции: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonОформить_Click(object sender, EventArgs e)
        {
            ClearPositionInputs();
            MessageBox.Show("Форма позиций очищена. Вы можете продолжить добавление позиций или оформить новую заявку.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonДобавитьЗаявкуМенеджер_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxIDЗаявки.Text))
            {
                MessageBox.Show("Выберите заявку для редактирования.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBoxIDЗаявки.Text, out int requestId))
            {
                MessageBox.Show("Некорректный ID заявки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        UPDATE dbo.Заявки_Партнеров 
                        SET 
                            Статус_Заявки = @status,
                            Предоплата = @prepayment,
                            Скидка = @discount,
                            Срок_Предоплаты = @deadline,
                            Сумма = @total
                        WHERE Id_Заявки = @id";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", requestId);
                        cmd.Parameters.AddWithValue("@status", comboBoxСтатусМенеджер.Text);
                        cmd.Parameters.AddWithValue("@prepayment", comboBoxПредоплатаМенеджер.Text == "Да" ? true : false);
                        cmd.Parameters.AddWithValue("@discount", decimal.Parse(textBoxСкидкаМенеджер.Text));
                        cmd.Parameters.AddWithValue("@deadline", comboBoxСрокМенеджер.Text);
                        cmd.Parameters.AddWithValue("@total", decimal.Parse(textBoxСуммаМенеджер.Text));

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show($"Заявка {requestId} успешно обновлена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadЗаявкиПартнерам(); // Обновляем таблицу
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления заявки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonОдобритьМенеджер_Click(object sender, EventArgs e)
        {
            // Очищаем поля для ввода позиций
            textBoxIDПозицииМенеджер.Text = "";
            textBoxIDЗаявкиПозицииМенеджер.Text = "";
            textBoxIDТовараПозицииМенеджер.Text = "";
            textBoxКоличествоМненеджер.Text = "";
            textBoxЦенаЗаЕдиницуМенеджер.Text = "";
            textBoxИтоговаяСуммаМенеджер.Text = "";

            MessageBox.Show("Форма позиций очищена. Вы можете продолжить добавление позиций или оформить новую заявку.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonПоискПартнерыМенеджер_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxПоискМенеджерПартнеры.Text))
            {
                MessageBox.Show("Введите ID партнера для поиска заявок.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int partnerId;
                if (!int.TryParse(textBoxПоискМенеджерПартнеры.Text, out partnerId))
                {
                    MessageBox.Show("ID партнера должен быть целым числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        dataGridViewПартнерыЗаявкиМенеджер.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonПоискПоступленияМенеджер_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxПоискПоступленияМенеджер.Text))
            {
                MessageBox.Show("Введите ключевое слово для поиска поступлений.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string keyword = textBoxПоискПоступленияМенеджер.Text.Trim();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT * FROM dbo.Поступления_На_Склад 
                        WHERE Принята LIKE @keyword OR 
                              CAST(Id_Поступления AS VARCHAR) LIKE @keyword OR 
                              CAST(Id_Заявки_Поставщику AS VARCHAR) LIKE @keyword OR 
                              CAST(Дата_Поставки AS VARCHAR) LIKE @keyword OR 
                              CAST(Количество_товаров AS VARCHAR) LIKE @keyword";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridViewПоступленияНаСкладМенеджер.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска поступлений: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearPositionInputs()
        {
            textBoxIDПозицииМенеджер.Text = "";
            textBoxIDЗаявкиПозицииМенеджер.Text = "";
            textBoxIDТовараПозицииМенеджер.Text = "";
            textBoxКоличествоМненеджер.Text = "";
            textBoxЦенаЗаЕдиницуМенеджер.Text = "";
            textBoxИтоговаяСуммаМенеджер.Text = "";
        }

        private void ManagerForm_Load(object sender, EventArgs e)
        {
            // Инициализация комбобоксов
            comboBoxСтатусМенеджер.Items.AddRange(new string[] { "Новая", "В работе", "Выполнена", "Отменена" });
            comboBoxПредоплатаМенеджер.Items.AddRange(new string[] { "Да", "Нет" });
            comboBoxСрокМенеджер.Items.AddRange(new string[] { "1 день", "3 дня", "7 дней", "14 дней", "30 дней" });
            comboBoxСтатусМенеджер.SelectedIndex = 0;
            comboBoxПредоплатаМенеджер.SelectedIndex = 0;
            comboBoxСрокМенеджер.SelectedIndex = 0;
        }
        }
    }
