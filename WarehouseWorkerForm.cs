using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace Практика
{
    public partial class WarehouseWorkerForm : Form
    {
        private string connectionString = @"Data Source=localhost\SQLEXPRESS01;Initial Catalog=Practica;Integrated Security=True";

        public WarehouseWorkerForm()
        {
            InitializeComponent();
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // Привязываем обработчики кнопок поиска к соответствующим вкладкам
            button1.Click += ButtonSearch_Click;
            button2.Click += ButtonSearch_Click;
            button3.Click += ButtonSearch_Click;
            button4.Click += ButtonSearch_Click;
            button5.Click += ButtonSearch_Click;
            button6.Click += ButtonSearch_Click;
            button7.Click += button7_Click;
            button8.Click += button8_Click;
            dataGridView6.CellClick += dataGridView6_CellClick;
        }

        // Общий обработчик для всех кнопок "Поиск"
        private void ButtonSearch_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            TextBox textBox = null;
            DataGridView dataGridView = null;

            // Определяем, какая кнопка нажата и какие компоненты использовать
            switch (button.Name)
            {
                case "button1": // Товары
                    textBox = textBox1;
                    dataGridView = dataGridView1;
                    break;
                case "button2": // Материалы
                    textBox = textBox2;
                    dataGridView = dataGridView2;
                    break;
                case "button3": // Нормы расходов
                    textBox = textBox3;
                    dataGridView = dataGridView3;
                    break;
                case "button4": // Заявки партнеров
                    textBox = textBox4;
                    dataGridView = dataGridView4;
                    break;
                case "button5": // Позиции заявки партнеров
                    textBox = textBox5;
                    dataGridView = dataGridView5;
                    break;
                case "button6": // Поступления на склад
                    textBox = textBox6;
                    dataGridView = dataGridView6;
                    break;
                default:
                    MessageBox.Show("Неизвестная кнопка поиска.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            string search = textBox.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadDataForCurrentTab();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = GetSearchQueryForCurrentTab();
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Получаем SQL-запрос для текущей вкладки с фильтром LIKE
        private string GetSearchQueryForCurrentTab()
        {
            int selectedIndex = tabControl1.SelectedIndex;
            switch (selectedIndex)
            {
                case 0: // Товары
                    return @"
SELECT 
    Id_Товара,
    Название,
    Описание,
    Цена
FROM dbo.Товары 
WHERE 
    Название LIKE @search OR
    Описание LIKE @search";

                case 1: // Материалы
                    return @"
SELECT 
    Id_Материала,
    Название,
    Единица_Измерения,
    Минимальный_Остаток,
    Заказано_У_Поставщика
FROM dbo.Материалы 
WHERE 
    Название LIKE @search OR
    Единица_Измерения LIKE @search";

                case 2: // Нормы расходов
                    return @"
SELECT 
    Id_Товара,
    Id_Материала,
    Количество
FROM dbo.Нормы_Расходов 
WHERE 
    CAST(Id_Товара AS VARCHAR) LIKE @search OR
    CAST(Id_Материала AS VARCHAR) LIKE @search OR
    CAST(Количество AS VARCHAR) LIKE @search";

                case 3: // Поступления на склад
                    return @"
SELECT 
    Id_Поступления,
    Id_Заявки_Поставщику,
    Дата_Поставки,
    Принята,
    Количество_товаров
FROM dbo.Поступления_На_Склад 
WHERE 
    CAST(Id_Поступления AS VARCHAR) LIKE @search OR
    CAST(Id_Заявки_Поставщику AS VARCHAR) LIKE @search OR
    Дата_Поставки LIKE @search OR
    Принята LIKE @search OR
    CAST(Количество_товаров AS VARCHAR) LIKE @search";

                case 4: // Заявки партнеров
                    return @"
SELECT 
    Id_Заявки,
    Id_Партнера,
    Id_Сотрудника,
    Дата_Заявки,
    Дата_Отгрузки,
    Срок_Предоплаты,
    Статус_Заявки,
    Сумма,
    Скидка,
    Предоплата
FROM dbo.Заявки_Партнеров 
WHERE 
    CAST(Id_Заявки AS VARCHAR) LIKE @search OR
    CAST(Id_Партнера AS VARCHAR) LIKE @search OR
    CAST(Id_Сотрудника AS VARCHAR) LIKE @search OR
    Дата_Заявки LIKE @search OR
    Дата_Отгрузки LIKE @search OR
    Срок_Предоплаты LIKE @search OR
    Статус_Заявки LIKE @search OR
    CAST(Сумма AS VARCHAR) LIKE @search OR
    CAST(Скидка AS VARCHAR) LIKE @search OR
    CAST(Предоплата AS VARCHAR) LIKE @search";

                case 5: // Позиции заявки партнеров
                    return @"
SELECT 
    Id_Позиции,
    Id_Заявки,
    Id_Товара,
    Количество,
    Цена_За_Единицу,
    Итоговая_Цена
FROM dbo.Позиции_Заявки_Партнеров 
WHERE 
    CAST(Id_Позиции AS VARCHAR) LIKE @search OR
    CAST(Id_Заявки AS VARCHAR) LIKE @search OR
    CAST(Id_Товара AS VARCHAR) LIKE @search OR
    CAST(Количество AS VARCHAR) LIKE @search OR
    CAST(Цена_За_Единицу AS VARCHAR) LIKE @search OR
    CAST(Итоговая_Цена AS VARCHAR) LIKE @search";

                default:
                    throw new InvalidOperationException("Неизвестная вкладка.");
            }
        }

        // Загружает данные в зависимости от текущей вкладки
        private void LoadDataForCurrentTab()
        {
            try
            {
                switch (tabControl1.SelectedIndex)
                {
                    case 0:
                        LoadProducts();
                        break;
                    case 1:
                        LoadMaterials();
                        break;
                    case 2:
                        LoadConsumptionNorms();
                        break;
                    case 3:
                        LoadStockReceipts();
                        break;
                    case 4:
                        LoadPartnerRequests();
                        break;
                    case 5:
                        LoadPartnerRequestPositions();
                        break;
                    default:
                        MessageBox.Show("Неверная вкладка.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Методы загрузки данных для каждой таблицы

        private void LoadProducts()
        {
            string query = @"
SELECT 
    Id_Товара,
    Название,
    Описание,
    Цена
FROM dbo.Товары";

            LoadDataToDataGridView(query, dataGridView1);
        }

        private void LoadMaterials()
        {
            string query = @"
SELECT 
    Id_Материала,
    Название,
    Единица_Измерения,
    Минимальный_Остаток,
    Заказано_У_Поставщика
FROM dbo.Материалы";

            LoadDataToDataGridView(query, dataGridView2);
        }

        private void LoadConsumptionNorms()
        {
            string query = @"
SELECT 
    Id_Товара,
    Id_Материала,
    Количество
FROM dbo.Нормы_Расходов";

            LoadDataToDataGridView(query, dataGridView3);
        }

        private void LoadStockReceipts()
        {
            string query = @"
SELECT 
    Id_Поступления,
    Id_Заявки_Поставщику,
    Дата_Поставки,
    Принята,
    Количество_товаров
FROM dbo.Поступления_На_Склад";

            LoadDataToDataGridView(query, dataGridView6);
        }

        private void LoadPartnerRequests()
        {
            string query = @"
SELECT 
    Id_Заявки,
    Id_Партнера,
    Id_Сотрудника,
    Дата_Заявки,
    Дата_Отгрузки,
    Срок_Предоплаты,
    Статус_Заявки,
    Сумма,
    Скидка,
    Предоплата
FROM dbo.Заявки_Партнеров";

            LoadDataToDataGridView(query, dataGridView4);
        }

        private void LoadPartnerRequestPositions()
        {
            string query = @"
SELECT 
    Id_Позиции,
    Id_Заявки,
    Id_Товара,
    Количество,
    Цена_За_Единицу,
    Итоговая_Цена
FROM dbo.Позиции_Заявки_Партнеров";

            LoadDataToDataGridView(query, dataGridView5);
        }

        // Общий метод загрузки данных в DataGridView
        private void LoadDataToDataGridView(string query, DataGridView dataGridView)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView.DataSource = dt;
            }
        }

        // Переключение вкладок
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                switch (tabControl1.SelectedIndex)
                {
                    case 0:
                        LoadProducts();
                        break;
                    case 1:
                        LoadMaterials();
                        break;
                    case 2:
                        LoadConsumptionNorms();
                        break;
                    case 3:
                        LoadStockReceipts();
                        break;
                    case 4:
                        LoadPartnerRequests();
                        break;
                    case 5:
                        LoadPartnerRequestPositions();
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при переключении вкладки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridView6_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var row = dataGridView6.Rows[e.RowIndex];
                textBox28.Text = row.Cells[0].Value?.ToString() ?? "";
                textBox27.Text = row.Cells[1].Value?.ToString() ?? "";
                dateTimePicker2.Value = Convert.ToDateTime(row.Cells[2].Value);
                textBox26.Text = row.Cells[3].Value?.ToString() ?? "";
                textBox25.Text = row.Cells[4].Value?.ToString() ?? "";
            }
        }

        private void ClearFields()
        {
            textBox28.Text = "";
            textBox27.Text = "";
            textBox26.Text = "";
            textBox25.Text = "";
            dateTimePicker2.Value = DateTime.Now;
            textBox28.ReadOnly = false; // Если нужно, чтобы поле было доступно для ввода
            textBox28.ReadOnly = true; // Но обычно оставляем как ReadOnly
        }
        private bool ValidateInput()
        {
            return !string.IsNullOrWhiteSpace(textBox27.Text) &&
                   !string.IsNullOrWhiteSpace(textBox26.Text) &&
                   !string.IsNullOrWhiteSpace(textBox25.Text) &&
                   int.TryParse(textBox27.Text, out _) &&
                   int.TryParse(textBox25.Text, out _) &&
                   !string.IsNullOrWhiteSpace(textBox26.Text);
        }
        private void button7_Click(object sender, EventArgs e) // Добавить
        {
            if (!ValidateInput())
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
INSERT INTO dbo.Поступления_На_Склад 
(Id_Заявки_Поставщику, Дата_Поставки, Принята, Количество_товаров)
VALUES (@idЗаявки, @датаПоставки, @принята, @количествоТоваров)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idЗаявки", int.Parse(textBox27.Text));
                    cmd.Parameters.AddWithValue("@датаПоставки", dateTimePicker2.Value);
                    cmd.Parameters.AddWithValue("@принята", textBox26.Text);
                    cmd.Parameters.AddWithValue("@количествоТоваров", int.Parse(textBox25.Text));

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Запись успешно добавлена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadStockReceipts(); // Обновляем таблицу
                    ClearFields(); // Очищаем поля
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button8_Click(object sender, EventArgs e) // Изменить
        {
            if (string.IsNullOrEmpty(textBox28.Text))
            {
                MessageBox.Show("Выберите запись для редактирования.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput())
            {
                MessageBox.Show("Пожалуйста, заполните все обязательные поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
UPDATE dbo.Поступления_На_Склад 
SET 
    Id_Заявки_Поставщику = @idЗаявки,
    Дата_Поставки = @датаПоставки,
    Принята = @принята,
    Количество_товаров = @количествоТоваров
WHERE Id_Поступления = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", int.Parse(textBox28.Text));
                    cmd.Parameters.AddWithValue("@idЗаявки", int.Parse(textBox27.Text));
                    cmd.Parameters.AddWithValue("@датаПоставки", dateTimePicker2.Value);
                    cmd.Parameters.AddWithValue("@принята", textBox26.Text);
                    cmd.Parameters.AddWithValue("@количествоТоваров", int.Parse(textBox25.Text));

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Запись успешно обновлена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadStockReceipts();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Запись не найдена или не была изменена.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при изменении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}