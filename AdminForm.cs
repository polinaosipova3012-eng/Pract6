using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Diagnostics;

namespace Практика
{
    public partial class AdminForm : Form
    {
        private string connectionString = @"Data Source=localhost\SQLEXPRESS01;Initial Catalog=Practica;Integrated Security=True";

        public AdminForm()
        {
            InitializeComponent();
            SetupEventHandlers();
            InitializeStatusComboBoxForSuppliers();
            LoadRoles(); // Загружаем первую вкладку
            LoadEmployees();
            LoadProducts();
            LoadSuppliers();
            LoadStockReceipts();
            LoadSupplierRequestPositions();
            LoadPartners();
            LoadPartnerRequestPositions();
            LoadPartnerRequests();
            LoadSupplierRequests();
            InitializeUnitComboBox();
            LoadMaterials(); 
        }

        private void SetupEventHandlers()
        {
            // Роли
            button1.Click += button1_Click;
            button2.Click += button2_Click;
            button3.Click += button3_Click;
            button4.Click += button4_Click;
            dataGridView1.CellClick += dataGridView1_CellClick;

            // Сотрудники
            button8.Click += button8_Click;
            button7.Click += button7_Click;
            button6.Click += button6_Click;
            button5.Click += button5_Click;
            dataGridView2.CellClick += dataGridView2_CellClick;

            // Товары
            button12.Click += button12_Click;
            button11.Click += button11_Click;
            button10.Click += button10_Click;
            button9.Click += button9_Click;
            dataGridView3.CellClick += dataGridView3_CellClick;

            // Поставщики
            button16.Click += button16_Click;
            button15.Click += button15_Click;
            button14.Click += button14_Click;
            button13.Click += button13_Click;
            dataGridView4.CellClick += dataGridView4_CellClick;

            // Поступления на склад
            button20.Click += button20_Click;
            button19.Click += button19_Click;
            button18.Click += button18_Click;
            button17.Click += button17_Click;
            dataGridView5.CellClick += dataGridView5_CellClick;

            // Позиции заявок поставщикам
            button24.Click += button24_Click;
            button23.Click += button23_Click;
            button22.Click += button22_Click;
            button21.Click += button21_Click;
            dataGridView6.CellClick += dataGridView6_CellClick;

            // Партнеры
            button28.Click += button28_Click;
            button27.Click += button27_Click;
            button26.Click += button26_Click;
            button25.Click += button25_Click;
            dataGridView7.CellClick += dataGridView7_CellClick;

            // Позиции заявок партнеров
            button32.Click += button32_Click; // Поиск
            button31.Click += button31_Click; // Добавить
            button30.Click += button30_Click; // Изменить
            button29.Click += button29_Click; // Удалить
            dataGridView8.CellClick += dataGridView8_CellClick;
            // Заявки партнеров
            button36.Click += button36_Click; // Поиск
            button35.Click += button35_Click; // Добавить
            button34.Click += button34_Click; // Изменить
            button33.Click += button33_Click; // Удалить
            dataGridView9.CellClick += dataGridView9_CellClick;
            dataGridView10.CellClick += dataGridView10_CellClick;
            dataGridView11.CellClick += dataGridView11_CellClick;
            dataGridView12.CellClick += dataGridView12_CellClick;


            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView3.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView4.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView5.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView6.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView7.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView8.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView9.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView10.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView11.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView12.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            InitializeStatusComboBox();

            // Переключение вкладок
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                switch (tabControl1.SelectedIndex)
                {
                    case 0:
                        LoadRoles();
                        break;
                    case 1:
                        LoadEmployees();
                        break;
                    case 2:
                        LoadProducts();
                        break;
                    case 3:
                        LoadSuppliers();
                        break;
                    case 4:
                        LoadStockReceipts();
                        break;
                    case 5:
                        LoadSupplierRequestPositions();
                        break;
                    case 6:
                        LoadPartners();
                        break;
                    case 7:
                        LoadPartnerRequestPositions(); // <-- Загрузка для "Позиции заявок партнеров"
                        break;
                    case 8:
                        LoadPartnerRequests();
                        break;
                    case 9:
                        LoadSupplierRequests();
                        break;
                    case 10:
                        LoadMaterials();
                        break;
                    case 11:
                        LoadConsumptionNorms();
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

        #region === Загрузка данных для каждой таблицы ===

        private void LoadRoles()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id_Роли, Название FROM dbo.Роли";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;

                    FormatRolesGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки ролей: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatRolesGrid()
        {
            if (dataGridView1.Columns["Id_Роли"] != null)
                dataGridView1.Columns["Id_Роли"].HeaderText = "ID";
            if (dataGridView1.Columns["Название"] != null)
                dataGridView1.Columns["Название"].HeaderText = "Название роли";
        }

        private void LoadEmployees()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            s.Id_Сотрудника,
                            s.ФИО,
                            s.Email,
                            s.Телефон,
                            s.Пароль,
                            s.Дата_Создания,
                            r.Название AS Роль
                        FROM dbo.Сотрудники s
                        INNER JOIN dbo.Роли r ON s.Id_Роли = r.Id_Роли";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView2.DataSource = dt;

                    FormatEmployeesGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки сотрудников: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatEmployeesGrid()
        {
            if (dataGridView2.Columns["Id_Сотрудника"] != null)
                dataGridView2.Columns["Id_Сотрудника"].HeaderText = "ID";
            if (dataGridView2.Columns["ФИО"] != null)
                dataGridView2.Columns["ФИО"].HeaderText = "ФИО";
            if (dataGridView2.Columns["Email"] != null)
                dataGridView2.Columns["Email"].HeaderText = "Email";
            if (dataGridView2.Columns["Телефон"] != null)
                dataGridView2.Columns["Телефон"].HeaderText = "Телефон";
            if (dataGridView2.Columns["Пароль"] != null)
                dataGridView2.Columns["Пароль"].HeaderText = "Пароль";
            if (dataGridView2.Columns["Дата_Создания"] != null)
                dataGridView2.Columns["Дата_Создания"].HeaderText = "Дата создания";
            if (dataGridView2.Columns["Роль"] != null)
                dataGridView2.Columns["Роль"].HeaderText = "Роль";
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id_Товара, Название, Описание, Цена FROM dbo.Товары";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView3.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSuppliers()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            Id_Поставщика,
                            Название_Компании,
                            Контактное_Лицо,
                            Email,
                            Телефон,
                            Адрес
                        FROM dbo.Поставщики";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView4.DataSource = dt;

                    FormatSuppliersGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки поставщиков: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatSuppliersGrid()
        {
            if (dataGridView4.Columns["Id_Поставщика"] != null)
                dataGridView4.Columns["Id_Поставщика"].HeaderText = "ID";
            if (dataGridView4.Columns["Название_Компании"] != null)
                dataGridView4.Columns["Название_Компании"].HeaderText = "Название компании";
            if (dataGridView4.Columns["Контактное_Лицо"] != null)
                dataGridView4.Columns["Контактное_Лицо"].HeaderText = "Контактное лицо";
            if (dataGridView4.Columns["Email"] != null)
                dataGridView4.Columns["Email"].HeaderText = "Email";
            if (dataGridView4.Columns["Телефон"] != null)
                dataGridView4.Columns["Телефон"].HeaderText = "Телефон";
            if (dataGridView4.Columns["Адрес"] != null)
                dataGridView4.Columns["Адрес"].HeaderText = "Адрес";
        }

        private void LoadStockReceipts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            Id_Поступления,
                            Id_Заявки_Поставщику,
                            Дата_Поставки,
                            Принята,
                            Количество_товаров
                        FROM dbo.Поступления_На_Склад";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView5.DataSource = dt;

                    FormatStockReceiptsGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки поступлений на склад: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatStockReceiptsGrid()
        {
            if (dataGridView5.Columns["Id_Поступления"] != null)
                dataGridView5.Columns["Id_Поступления"].HeaderText = "ID";
            if (dataGridView5.Columns["Id_Заявки_Поставщику"] != null)
                dataGridView5.Columns["Id_Заявки_Поставщику"].HeaderText = "ID заявки";
            if (dataGridView5.Columns["Дата_Поставки"] != null)
                dataGridView5.Columns["Дата_Поставки"].HeaderText = "Дата поставки";
            if (dataGridView5.Columns["Принята"] != null)
                dataGridView5.Columns["Принята"].HeaderText = "Принята";
            if (dataGridView5.Columns["Количество_товаров"] != null)
                dataGridView5.Columns["Количество_товаров"].HeaderText = "Количество товаров";
        }

        private void LoadSupplierRequestPositions()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            Id_Позиции,
                            Id_Заявки_Поставщику,
                            Id_Товара,
                            Количество,
                            Цена_За_Единицу,
                            Итоговая_Цена
                        FROM dbo.Позиции_Заявки_Поставщикам";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView6.DataSource = dt;

                    FormatSupplierRequestPositionsGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки позиций заявок поставщикам: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatSupplierRequestPositionsGrid()
        {
            if (dataGridView6.Columns["Id_Позиции"] != null)
                dataGridView6.Columns["Id_Позиции"].HeaderText = "ID";
            if (dataGridView6.Columns["Id_Заявки_Поставщику"] != null)
                dataGridView6.Columns["Id_Заявки_Поставщику"].HeaderText = "ID Заявки";
            if (dataGridView6.Columns["Id_Товара"] != null)
                dataGridView6.Columns["Id_Товара"].HeaderText = "ID Товара";
            if (dataGridView6.Columns["Количество"] != null)
                dataGridView6.Columns["Количество"].HeaderText = "Количество";
            if (dataGridView6.Columns["Цена_За_Единицу"] != null)
                dataGridView6.Columns["Цена_За_Единицу"].HeaderText = "Цена за единицу";
            if (dataGridView6.Columns["Итоговая_Цена"] != null)
                dataGridView6.Columns["Итоговая_Цена"].HeaderText = "Итоговая цена";
        }

        private void LoadPartners()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            Id_Партнера,
                            Название_Компании,
                            Контактное_Лицо,
                            Телефон,
                            Email,
                            ИНН,
                            Сумма_Продаж,
                            Процент_Скидки
                        FROM dbo.Партнеры";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView7.DataSource = dt;

                    FormatPartnersGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки партнеров: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatPartnersGrid()
        {
            if (dataGridView7.Columns["Id_Партнера"] != null)
                dataGridView7.Columns["Id_Партнера"].HeaderText = "ID";
            if (dataGridView7.Columns["Название_Компании"] != null)
                dataGridView7.Columns["Название_Компании"].HeaderText = "Название компании";
            if (dataGridView7.Columns["Контактное_Лицо"] != null)
                dataGridView7.Columns["Контактное_Лицо"].HeaderText = "Контактное лицо";
            if (dataGridView7.Columns["Телефон"] != null)
                dataGridView7.Columns["Телефон"].HeaderText = "Телефон";
            if (dataGridView7.Columns["Email"] != null)
                dataGridView7.Columns["Email"].HeaderText = "Email";
            if (dataGridView7.Columns["ИНН"] != null)
                dataGridView7.Columns["ИНН"].HeaderText = "ИНН";
            if (dataGridView7.Columns["Сумма_Продаж"] != null)
                dataGridView7.Columns["Сумма_Продаж"].HeaderText = "Сумма продаж";
            if (dataGridView7.Columns["Процент_Скидки"] != null)
                dataGridView7.Columns["Процент_Скидки"].HeaderText = "Процент скидки";
        }

        private void LoadPartnerRequestPositions()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            Id_Позиции,
                            Id_Заявки,
                            Id_Товара,
                            Количество,
                            Цена_За_Единицу,
                            Итоговая_Цена
                        FROM dbo.Позиции_Заявки_Партнеров";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView8.DataSource = dt;

                    FormatPartnerRequestPositionsGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки позиций заявок партнеров: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatPartnerRequestPositionsGrid()
        {
            if (dataGridView8.Columns["Id_Позиции"] != null)
                dataGridView8.Columns["Id_Позиции"].HeaderText = "ID";
            if (dataGridView8.Columns["Id_Заявки"] != null)
                dataGridView8.Columns["Id_Заявки"].HeaderText = "ID Заявки";
            if (dataGridView8.Columns["Id_Товара"] != null)
                dataGridView8.Columns["Id_Товара"].HeaderText = "ID Товара";
            if (dataGridView8.Columns["Количество"] != null)
                dataGridView8.Columns["Количество"].HeaderText = "Количество";
            if (dataGridView8.Columns["Цена_За_Единицу"] != null)
                dataGridView8.Columns["Цена_За_Единицу"].HeaderText = "Цена за единицу";
            if (dataGridView8.Columns["Итоговая_Цена"] != null)
                dataGridView8.Columns["Итоговая_Цена"].HeaderText = "Итоговая цена";
        }

        private void LoadPartnerRequests()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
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

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView9.DataSource = dt;

                    FormatPartnerRequestsGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявок партнеров: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatPartnerRequestsGrid()
        {
            if (dataGridView9.Columns["Id_Заявки"] != null)
                dataGridView9.Columns["Id_Заявки"].HeaderText = "ID заявки";
            if (dataGridView9.Columns["Id_Партнера"] != null)
                dataGridView9.Columns["Id_Партнера"].HeaderText = "ID партнера";
            if (dataGridView9.Columns["Id_Сотрудника"] != null)
                dataGridView9.Columns["Id_Сотрудника"].HeaderText = "ID сотрудника";
            if (dataGridView9.Columns["Дата_Заявки"] != null)
                dataGridView9.Columns["Дата_Заявки"].HeaderText = "Дата заявки";
            if (dataGridView9.Columns["Дата_Отгрузки"] != null)
                dataGridView9.Columns["Дата_Отгрузки"].HeaderText = "Дата отгрузки";
            if (dataGridView9.Columns["Срок_Предоплаты"] != null)
                dataGridView9.Columns["Срок_Предоплаты"].HeaderText = "Срок предоплаты";
            if (dataGridView9.Columns["Статус_Заявки"] != null)
                dataGridView9.Columns["Статус_Заявки"].HeaderText = "Статус";
            if (dataGridView9.Columns["Сумма"] != null)
                dataGridView9.Columns["Сумма"].HeaderText = "Сумма";
            if (dataGridView9.Columns["Скидка"] != null)
                dataGridView9.Columns["Скидка"].HeaderText = "Скидка";
            if (dataGridView9.Columns["Предоплата"] != null)
                dataGridView9.Columns["Предоплата"].HeaderText = "Предоплата";
        }
        private void LoadSupplierRequests()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
        SELECT 
            Id_Заявки_Поставщику,
            Id_Поставщика,
            Id_Сотрудника,
            Дата_Заявки,
            Дата_Приемки,
            Статус_Заявки,
            Сумма,
            Предоплата
        FROM dbo.Заявки_Поставщикам";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView10.DataSource = dt;

                    FormatSupplierRequestsGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заявок поставщикам: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatSupplierRequestsGrid()
        {
            if (dataGridView10.Columns["Id_Заявки"] != null)
                dataGridView10.Columns["Id_Заявки"].HeaderText = "ID заявки";

            if (dataGridView10.Columns["Id_Поставщика"] != null)
                dataGridView10.Columns["Id_Поставщика"].HeaderText = "ID поставщика";

            if (dataGridView10.Columns["Id_Сотрудника"] != null)
                dataGridView10.Columns["Id_Сотрудника"].HeaderText = "ID сотрудника";

            if (dataGridView10.Columns["Дата_Заявки"] != null)
                dataGridView10.Columns["Дата_Заявки"].HeaderText = "Дата заявки";

            if (dataGridView10.Columns["Дата_Приемки"] != null)
                dataGridView10.Columns["Дата_Приемки"].HeaderText = "Дата приемки";

            if (dataGridView10.Columns["Статус_Заявки"] != null)
                dataGridView10.Columns["Статус_Заявки"].HeaderText = "Статус заявки";

            if (dataGridView10.Columns["Сумма"] != null)
                dataGridView10.Columns["Сумма"].HeaderText = "Сумма";

            if (dataGridView10.Columns["Предоплата"] != null)
                dataGridView10.Columns["Предоплата"].HeaderText = "Предоплата";
        }

        private void LoadMaterials()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
        SELECT 
            Id_Материала,
            Название,
            Единица_Измерения,
            Минимальный_Остаток,
            Заказано_У_Поставщика
        FROM dbo.Материалы";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView11.DataSource = dt;

                    FormatMaterialsGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки материалов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatMaterialsGrid()
        {
            if (dataGridView11.Columns["Id_Материала"] != null)
                dataGridView11.Columns["Id_Материала"].HeaderText = "ID материала";

            if (dataGridView11.Columns["Название"] != null)
                dataGridView11.Columns["Название"].HeaderText = "Название";

            if (dataGridView11.Columns["Единица_Измерения"] != null)
                dataGridView11.Columns["Единица_Измерения"].HeaderText = "Единица измерения";

            if (dataGridView11.Columns["Минимальный_Остаток"] != null)
                dataGridView11.Columns["Минимальный_Остаток"].HeaderText = "Минимальный остаток";

            if (dataGridView11.Columns["Заказано_У_Поставщика"] != null)
                dataGridView11.Columns["Заказано_У_Поставщика"].HeaderText = "Заказано у поставщика";
        }

        private void LoadConsumptionNorms()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
SELECT 
    [Id_товара] AS IdTovara,
    [Id_Материала] AS IdMateriala,
    [Количество] AS Kolichestvo
FROM [dbo].[Нормы_Расходов];";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Убедимся, что колонки генерируются автоматически
                    dataGridView12.AutoGenerateColumns = true;
                    dataGridView12.DataSource = dt;

                    FormatConsumptionNormsGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки норм расходов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatConsumptionNormsGrid()
        {
            // Безопасно проверяем наличие колонок по их алиасам (IdTovara, IdMateriala, Kolichestvo)
            if (dataGridView12.Columns["IdTovara"] != null)
                dataGridView12.Columns["IdTovara"].HeaderText = "ID товара";

            if (dataGridView12.Columns["IdMateriala"] != null)
                dataGridView12.Columns["IdMateriala"].HeaderText = "ID материала";

            if (dataGridView12.Columns["Kolichestvo"] != null)
                dataGridView12.Columns["Kolichestvo"].HeaderText = "Количество";

            dataGridView12.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataGridView12.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        #endregion

        #region === Обработка кнопок для Позиций заявок партнеров ===

        private void button32_Click(object sender, EventArgs e) // Поиск
        {
            string search = textBox50.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadPartnerRequestPositions();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            Id_Позиции,
                            Id_Заявки,
                            Id_Товара,
                            Количество,
                            Цена_За_Единицу,
                            Итоговая_Цена
                        FROM dbo.Позиции_Заявки_Партнеров 
                        WHERE Id_Позиции LIKE @search";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView8.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button31_Click(object sender, EventArgs e) // Добавить
        {
            int idRequest;
            int idProduct;
            int quantity;
            decimal pricePerUnit;
            decimal totalCost;

            if (!int.TryParse(textBox47.Text, out idRequest) || idRequest <= 0)
            {
                MessageBox.Show("Введите корректный ID заявки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox46.Text, out idProduct) || idProduct <= 0)
            {
                MessageBox.Show("Введите корректный ID товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox48.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество должно быть положительным числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBox45.Text, out pricePerUnit) || pricePerUnit < 0)
            {
                MessageBox.Show("Цена за единицу должна быть неотрицательной.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            totalCost = quantity * pricePerUnit;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO dbo.Позиции_Заявки_Партнеров 
                        (Id_Заявки, Id_Товара, Количество, Цена_За_Единицу, Итоговая_Цена) 
                        VALUES (@idRequest, @idProduct, @quantity, @pricePerUnit, @totalCost)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idRequest", idRequest);
                    cmd.Parameters.AddWithValue("@idProduct", idProduct);
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.Parameters.AddWithValue("@pricePerUnit", pricePerUnit);
                    cmd.Parameters.AddWithValue("@totalCost", totalCost);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Позиция успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPartnerRequestPositions();
                        ClearPartnerRequestPositionFields();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить позицию.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Позиция с такими параметрами уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button30_Click(object sender, EventArgs e) // Изменить
        {
            if (dataGridView8.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите позицию для изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            if (!int.TryParse(textBox49.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID позиции.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int idRequest;
            int idProduct;
            int quantity;
            decimal pricePerUnit;
            decimal totalCost;

            if (!int.TryParse(textBox47.Text, out idRequest) || idRequest <= 0)
            {
                MessageBox.Show("Введите корректный ID заявки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox46.Text, out idProduct) || idProduct <= 0)
            {
                MessageBox.Show("Введите корректный ID товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox48.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество должно быть положительным числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBox45.Text, out pricePerUnit) || pricePerUnit < 0)
            {
                MessageBox.Show("Цена за единицу должна быть неотрицательной.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            totalCost = quantity * pricePerUnit;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE dbo.Позиции_Заявки_Партнеров 
                        SET 
                            Id_Заявки = @idRequest,
                            Id_Товара = @idProduct,
                            Количество = @quantity,
                            Цена_За_Единицу = @pricePerUnit,
                            Итоговая_Цена = @totalCost
                        WHERE Id_Позиции = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idRequest", idRequest);
                    cmd.Parameters.AddWithValue("@idProduct", idProduct);
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.Parameters.AddWithValue("@pricePerUnit", pricePerUnit);
                    cmd.Parameters.AddWithValue("@totalCost", totalCost);
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Позиция изменена успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPartnerRequestPositions();
                        ClearPartnerRequestPositionFields();
                    }
                    else
                    {
                        MessageBox.Show("Позиция не найдена или не изменена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Позиция с такими параметрами уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button29_Click(object sender, EventArgs e) // Удалить
        {
            if (dataGridView8.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите позицию для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить эту позицию?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int id;
            if (!int.TryParse(textBox49.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID позиции.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM dbo.Позиции_Заявки_Партнеров WHERE Id_Позиции = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Позиция удалена успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPartnerRequestPositions();
                        ClearPartnerRequestPositionFields();
                    }
                    else
                    {
                        MessageBox.Show("Позиция не найдена или не удалена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("Нельзя удалить позицию, так как она используется в других таблицах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView8_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView8.Rows.Count)
            {
                DataGridViewRow row = dataGridView8.Rows[e.RowIndex];
                textBox49.Text = row.Cells["Id_Позиции"].Value?.ToString() ?? "";
                textBox47.Text = row.Cells["Id_Заявки"].Value?.ToString() ?? "";
                textBox46.Text = row.Cells["Id_Товара"].Value?.ToString() ?? "";
                textBox48.Text = row.Cells["Количество"].Value?.ToString() ?? "";
                textBox45.Text = row.Cells["Цена_За_Единицу"].Value?.ToString() ?? "";
                textBox44.Text = row.Cells["Итоговая_Цена"].Value?.ToString() ?? "";
            }
        }

        private void ClearPartnerRequestPositionFields()
        {
            textBox49.Clear();
            textBox47.Clear();
            textBox46.Clear();
            textBox48.Clear();
            textBox45.Clear();
            textBox44.Clear();
            textBox50.Clear();
            dataGridView8.ClearSelection();
        }

        #endregion

        #region === Обработка кнопок для Ролей ===

        private void button1_Click(object sender, EventArgs e) // Поиск
        {
            string search = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadRoles();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id_Роли, Название FROM dbo.Роли WHERE Название LIKE @search";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView1.DataSource = dt;

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("Роли по вашему запросу не найдены.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e) // Добавить
        {
            string name = textBox3.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название роли.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO dbo.Роли (Название) VALUES (@name)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Роль успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRoles();
                        ClearRoleFields();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить роль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Роль с таким названием уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e) // Изменить
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите роль для изменения.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            if (!int.TryParse(textBox2.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID роли.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string name = textBox3.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название роли.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE dbo.Роли SET Название = @name WHERE Id_Роли = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Роль успешно изменена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRoles();
                        ClearRoleFields();
                    }
                    else
                    {
                        MessageBox.Show("Роль не найдена или не изменена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Роль с таким названием уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e) // Удалить
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите роль для удаления.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить выбранную роль?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int id;
            if (!int.TryParse(textBox2.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID роли.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM dbo.Роли WHERE Id_Роли = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Роль успешно удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRoles();
                        ClearRoleFields();
                    }
                    else
                    {
                        MessageBox.Show("Роль не найдена или не удалена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("Нельзя удалить роль, так как она используется другими записями (например, сотрудниками).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox2.Text = row.Cells["Id_Роли"].Value?.ToString() ?? "";
                textBox3.Text = row.Cells["Название"].Value?.ToString() ?? "";
            }
        }

        private void ClearRoleFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            dataGridView1.ClearSelection();
        }

        #endregion

        #region === Обработка кнопок для Сотрудников ===

        private void button8_Click(object sender, EventArgs e) // Поиск
        {
            string search = textBox6.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadEmployees();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            s.Id_Сотрудника,
                            s.ФИО,
                            s.Email,
                            s.Телефон,
                            s.Пароль,
                            s.Дата_Создания,
                            r.Название AS Роль
                        FROM dbo.Сотрудники s
                        INNER JOIN dbo.Роли r ON s.Id_Роли = r.Id_Роли
                        WHERE s.ФИО LIKE @search OR s.Email LIKE @search OR s.Телефон LIKE @search";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView2.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button7_Click(object sender, EventArgs e) // Добавить
        {
            string fio = textBox4.Text.Trim();
            string email = textBox7.Text.Trim();
            string phone = textBox8.Text.Trim();
            string password = textBox10.Text.Trim();
            string roleID = textBox11.Text.Trim();

            if (string.IsNullOrEmpty(fio) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(roleID))
            {
                MessageBox.Show("Заполните обязательные поля: ФИО, Email, Пароль, ID Роли.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(roleID, out int idRole))
            {
                MessageBox.Show("ID Роли должен быть числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO dbo.Сотрудники (ФИО, Email, Телефон, Пароль, Id_Роли, Дата_Создания)
                        VALUES (@fio, @email, @phone, @password, @idRole, GETDATE())";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@fio", fio);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@idRole", idRole);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Сотрудник добавлен успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEmployees();
                    ClearEmployeeFields();
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Сотрудник с таким email уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object sender, EventArgs e) // Изменить
        {
            if (dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника для изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["Id_Сотрудника"].Value);
            string fio = textBox4.Text.Trim();
            string email = textBox7.Text.Trim();
            string phone = textBox8.Text.Trim();
            string password = textBox10.Text.Trim();
            string roleID = textBox11.Text.Trim();

            if (string.IsNullOrEmpty(fio) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(roleID))
            {
                MessageBox.Show("Заполните обязательные поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(roleID, out int idRole))
            {
                MessageBox.Show("ID Роли должен быть числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE dbo.Сотрудники 
                        SET ФИО = @fio, Email = @email, Телефон = @phone, Пароль = @password, Id_Роли = @idRole
                        WHERE Id_Сотрудника = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@fio", fio);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@phone", phone);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@idRole", idRole);
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Сотрудник изменён успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEmployees();
                        ClearEmployeeFields();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось обновить запись.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Сотрудник с таким email уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e) // Удалить
        {
            if (dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить этого сотрудника?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int id = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["Id_Сотрудника"].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM dbo.Сотрудники WHERE Id_Сотрудника = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Сотрудник удалён успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadEmployees();
                        ClearEmployeeFields();
                    }
                    else
                    {
                        MessageBox.Show("Сотрудник не найден или не удалён.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("Нельзя удалить сотрудника, так как он используется в других таблицах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView2.Rows.Count)
            {
                DataGridViewRow row = dataGridView2.Rows[e.RowIndex];
                textBox5.Text = row.Cells["Id_Сотрудника"].Value?.ToString() ?? "";
                textBox4.Text = row.Cells["ФИО"].Value?.ToString() ?? "";
                textBox7.Text = row.Cells["Email"].Value?.ToString() ?? "";
                textBox8.Text = row.Cells["Телефон"].Value?.ToString() ?? "";
                textBox10.Text = row.Cells["Пароль"].Value?.ToString() ?? "";
                textBox11.Text = row.Cells["Роль"].Value?.ToString() ?? "";

                // Безопасное присвоение даты
                if (row.Cells["Дата_Создания"].Value != null && row.Cells["Дата_Создания"].Value != DBNull.Value)
                {
                    dateTimePicker1.Value = Convert.ToDateTime(row.Cells["Дата_Создания"].Value);
                }
                else
                {
                    dateTimePicker1.Value = DateTime.Now;
                }
            }
        }

        private void ClearEmployeeFields()
        {
            textBox5.Clear();
            textBox4.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox10.Clear();
            textBox11.Clear();
            dateTimePicker1.Value = DateTime.Now;
            dataGridView2.ClearSelection();
        }

        #endregion

        #region === Обработка кнопок для Товаров ===

        private void button12_Click(object sender, EventArgs e) // Поиск
        {
            string search = textBox17.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadProducts();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id_Товара, Название, Описание, Цена FROM dbo.Товары WHERE Название LIKE @search";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView3.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button11_Click(object sender, EventArgs e) // Добавить
        {
            string name = textBox15.Text.Trim();
            string description = textBox14.Text.Trim();
            decimal price;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBox12.Text, out price))
            {
                MessageBox.Show("Введите корректную цену (число).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO dbo.Товары (Название, Описание, Цена) VALUES (@name, @desc, @price)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@desc", description);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Товар добавлен успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadProducts();
                    ClearProductFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button10_Click(object sender, EventArgs e) // Изменить
        {
            if (dataGridView3.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар для изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            if (!int.TryParse(textBox16.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string name = textBox15.Text.Trim();
            string description = textBox14.Text.Trim();
            decimal price;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBox12.Text, out price))
            {
                MessageBox.Show("Введите корректную цену (число).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE dbo.Товары SET Название = @name, Описание = @desc, Цена = @price WHERE Id_Товара = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@desc", description);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Товар изменён успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadProducts();
                        ClearProductFields();
                    }
                    else
                    {
                        MessageBox.Show("Товар не найден или не изменён.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button9_Click(object sender, EventArgs e) // Удалить
        {
            if (dataGridView3.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите товар для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить выбранный товар?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            int id;
            if (!int.TryParse(textBox16.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM dbo.Товары WHERE Id_Товара = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Товар удалён успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadProducts();
                        ClearProductFields();
                    }
                    else
                    {
                        MessageBox.Show("Товар не найден или не удалён.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("Нельзя удалить товар, так как он используется в других таблицах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView3.Rows.Count)
            {
                DataGridViewRow row = dataGridView3.Rows[e.RowIndex];
                textBox16.Text = row.Cells["Id_Товара"].Value?.ToString() ?? "";
                textBox15.Text = row.Cells["Название"].Value?.ToString() ?? "";
                textBox14.Text = row.Cells["Описание"].Value?.ToString() ?? "";
                textBox12.Text = row.Cells["Цена"].Value?.ToString() ?? "";
            }
        }

        private void ClearProductFields()
        {
            textBox16.Clear();
            textBox15.Clear();
            textBox14.Clear();
            textBox12.Clear();
            textBox17.Clear();
            dataGridView3.ClearSelection();
        }

        #endregion

        #region === Обработка кнопок для Поставщиков ===

        private void button16_Click(object sender, EventArgs e) // Поиск
        {
            string search = textBox22.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadSuppliers();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            Id_Поставщика,
                            Название_Компании,
                            Контактное_Лицо,
                            Email,
                            Телефон,
                            Адрес
                        FROM dbo.Поставщики 
                        WHERE Название_Компании LIKE @search";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView4.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button15_Click(object sender, EventArgs e) // Добавить
        {
            string companyName = textBox20.Text.Trim();
            string contactPerson = textBox19.Text.Trim();
            string email = textBox13.Text.Trim();
            string phone = textBox18.Text.Trim();
            string address = textBox9.Text.Trim();

            if (string.IsNullOrEmpty(companyName))
            {
                MessageBox.Show("Введите название компании.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO dbo.Поставщики 
                        (Название_Компании, Контактное_Лицо, Email, Телефон, Адрес) 
                        VALUES (@companyName, @contactPerson, @email, @phone, @address)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@companyName", companyName);
                    cmd.Parameters.AddWithValue("@contactPerson", contactPerson ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@email", email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@phone", phone ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@address", address ?? (object)DBNull.Value);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Поставщик добавлен успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSuppliers();
                        ClearSupplierFields();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить поставщика.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Поставщик с таким названием уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button14_Click(object sender, EventArgs e) // Изменить
        {
            if (dataGridView4.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите поставщика для изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            if (!int.TryParse(textBox21.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID поставщика.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string companyName = textBox20.Text.Trim();
            string contactPerson = textBox19.Text.Trim();
            string email = textBox13.Text.Trim();
            string phone = textBox18.Text.Trim();
            string address = textBox9.Text.Trim();

            if (string.IsNullOrEmpty(companyName))
            {
                MessageBox.Show("Введите название компании.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE dbo.Поставщики 
                        SET 
                            Название_Компании = @companyName,
                            Контактное_Лицо = @contactPerson,
                            Email = @email,
                            Телефон = @phone,
                            Адрес = @address
                        WHERE Id_Поставщика = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@companyName", companyName);
                    cmd.Parameters.AddWithValue("@contactPerson", contactPerson ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@email", email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@phone", phone ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@address", address ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Поставщик изменён успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSuppliers();
                        ClearSupplierFields();
                    }
                    else
                    {
                        MessageBox.Show("Поставщик не найден или не изменён.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Поставщик с таким названием уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button13_Click(object sender, EventArgs e) // Удалить
        {
            if (dataGridView4.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите поставщика для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить выбранного поставщика?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            int id;
            if (!int.TryParse(textBox21.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID поставщика.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM dbo.Поставщики WHERE Id_Поставщика = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Поставщик удалён успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSuppliers();
                        ClearSupplierFields();
                    }
                    else
                    {
                        MessageBox.Show("Поставщик не найден или не удалён.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("Нельзя удалить поставщика, так как он используется в других таблицах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView4_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView4.Rows.Count)
            {
                DataGridViewRow row = dataGridView4.Rows[e.RowIndex];
                textBox21.Text = row.Cells["Id_Поставщика"].Value?.ToString() ?? "";
                textBox20.Text = row.Cells["Название_Компании"].Value?.ToString() ?? "";
                textBox19.Text = row.Cells["Контактное_Лицо"].Value?.ToString() ?? "";
                textBox13.Text = row.Cells["Email"].Value?.ToString() ?? "";
                textBox18.Text = row.Cells["Телефон"].Value?.ToString() ?? "";
                textBox9.Text = row.Cells["Адрес"].Value?.ToString() ?? "";
            }
        }

        private void ClearSupplierFields()
        {
            textBox21.Clear();
            textBox20.Clear();
            textBox19.Clear();
            textBox13.Clear();
            textBox18.Clear();
            textBox9.Clear();
            textBox22.Clear();
            dataGridView4.ClearSelection();
        }

        #endregion

        #region === Обработка кнопок для Поступлений на склад ===

        private void button20_Click(object sender, EventArgs e) // Поиск
        {
            string search = textBox29.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadStockReceipts();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            Id_Поступления,
                            Id_Заявки_Поставщику,
                            Дата_Поставки,
                            Принята,
                            Количество_товаров
                        FROM dbo.Поступления_На_Склад 
                        WHERE Id_Заявки_Поставщику LIKE @search";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView5.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button19_Click(object sender, EventArgs e) // Добавить
        {
            int idRequest;
            DateTime? date = null;
            int? quantity = null;
            string accepted = textBox26.Text.Trim();

            if (!int.TryParse(textBox27.Text, out idRequest) || idRequest <= 0)
            {
                MessageBox.Show("Введите корректный ID заявки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dateTimePicker2.Value != DateTime.MinValue)
                date = dateTimePicker2.Value;

            if (!string.IsNullOrEmpty(textBox25.Text))
            {
                if (!int.TryParse(textBox25.Text, out int q))
                {
                    MessageBox.Show("Количество товаров должно быть числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                quantity = q;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO dbo.Поступления_На_Склад 
                        (Id_Заявки_Поставщику, Дата_Поставки, Принята, Количество_товаров) 
                        VALUES (@idRequest, @date, @accepted, @quantity)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idRequest", idRequest);
                    cmd.Parameters.AddWithValue("@date", date ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@accepted", accepted ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@quantity", quantity ?? (object)DBNull.Value);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Поступление успешно добавлено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadStockReceipts();
                        ClearStockReceiptFields();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить поступление.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Поступление с такой заявкой уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button18_Click(object sender, EventArgs e) // Изменить
        {
            if (dataGridView5.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите поступление для изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            if (!int.TryParse(textBox28.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID поступления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int idRequest;
            DateTime? date = null;
            int? quantity = null;
            string accepted = textBox26.Text.Trim();

            if (!int.TryParse(textBox27.Text, out idRequest) || idRequest <= 0)
            {
                MessageBox.Show("Введите корректный ID заявки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dateTimePicker2.Value != DateTime.MinValue)
                date = dateTimePicker2.Value;

            if (!string.IsNullOrEmpty(textBox25.Text))
            {
                if (!int.TryParse(textBox25.Text, out int q))
                {
                    MessageBox.Show("Количество товаров должно быть числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                quantity = q;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE dbo.Поступления_На_Склад 
                        SET 
                            Id_Заявки_Поставщику = @idRequest,
                            Дата_Поставки = @date,
                            Принята = @accepted,
                            Количество_товаров = @quantity
                        WHERE Id_Поступления = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idRequest", idRequest);
                    cmd.Parameters.AddWithValue("@date", date ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@accepted", accepted ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@quantity", quantity ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Поступление изменено успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadStockReceipts();
                        ClearStockReceiptFields();
                    }
                    else
                    {
                        MessageBox.Show("Поступление не найдено или не изменено.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Поступление с такой заявкой уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button17_Click(object sender, EventArgs e) // Удалить
        {
            if (dataGridView5.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите поступление для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить это поступление?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int id;
            if (!int.TryParse(textBox28.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID поступления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM dbo.Поступления_На_Склад WHERE Id_Поступления = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Поступление удалено успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadStockReceipts();
                        ClearStockReceiptFields();
                    }
                    else
                    {
                        MessageBox.Show("Поступление не найдено или не удалено.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("Нельзя удалить поступление, так как оно используется в других таблицах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView5_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView5.Rows.Count)
            {
                DataGridViewRow row = dataGridView5.Rows[e.RowIndex];
                textBox28.Text = row.Cells["Id_Поступления"].Value?.ToString() ?? "";
                textBox27.Text = row.Cells["Id_Заявки_Поставщику"].Value?.ToString() ?? "";
                textBox26.Text = row.Cells["Принята"].Value?.ToString() ?? "";
                textBox25.Text = row.Cells["Количество_товаров"].Value?.ToString() ?? "";

                // Дата поставки
                if (row.Cells["Дата_Поставки"].Value != null && row.Cells["Дата_Поставки"].Value != DBNull.Value)
                {
                    dateTimePicker2.Value = Convert.ToDateTime(row.Cells["Дата_Поставки"].Value);
                }
                else
                {
                    dateTimePicker2.Value = DateTime.Now;
                }
            }
        }

        private void ClearStockReceiptFields()
        {
            textBox28.Clear();
            textBox27.Clear();
            textBox26.Clear();
            textBox25.Clear();
            textBox29.Clear();
            dateTimePicker2.Value = DateTime.Now;
            dataGridView5.ClearSelection();
        }

        #endregion

        #region === Обработка кнопок для Позиций заявок поставщикам ===

        private void button24_Click(object sender, EventArgs e) // Поиск
        {
            string search = textBox34.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadSupplierRequestPositions();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            Id_Позиции,
                            Id_Заявки_Поставщику,
                            Id_Товара,
                            Количество,
                            Цена_За_Единицу,
                            Итоговая_Цена
                        FROM dbo.Позиции_Заявки_Поставщикам 
                        WHERE Id_Позиции LIKE @search";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView6.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button23_Click(object sender, EventArgs e) // Добавить
        {
            int idRequest;
            int idProduct;
            int quantity;
            decimal pricePerUnit;
            decimal totalCost;

            if (!int.TryParse(textBox31.Text, out idRequest) || idRequest <= 0)
            {
                MessageBox.Show("Введите корректный ID заявки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox30.Text, out idProduct) || idProduct <= 0)
            {
                MessageBox.Show("Введите корректный ID товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox32.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество должно быть положительным числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBox24.Text, out pricePerUnit) || pricePerUnit < 0)
            {
                MessageBox.Show("Цена за единицу должна быть неотрицательной.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            totalCost = quantity * pricePerUnit;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO dbo.Позиции_Заявки_Поставщикам 
                        (Id_Заявки_Поставщику, Id_Товара, Количество, Цена_За_Единицу, Итоговая_Цена) 
                        VALUES (@idRequest, @idProduct, @quantity, @pricePerUnit, @totalCost)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idRequest", idRequest);
                    cmd.Parameters.AddWithValue("@idProduct", idProduct);
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.Parameters.AddWithValue("@pricePerUnit", pricePerUnit);
                    cmd.Parameters.AddWithValue("@totalCost", totalCost);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Позиция успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSupplierRequestPositions();
                        ClearSupplierRequestPositionFields();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить позицию.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Позиция с такими параметрами уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button22_Click(object sender, EventArgs e) // Изменить
        {
            if (dataGridView6.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите позицию для изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            if (!int.TryParse(textBox33.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID позиции.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int idRequest;
            int idProduct;
            int quantity;
            decimal pricePerUnit;
            decimal totalCost;

            if (!int.TryParse(textBox31.Text, out idRequest) || idRequest <= 0)
            {
                MessageBox.Show("Введите корректный ID заявки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox30.Text, out idProduct) || idProduct <= 0)
            {
                MessageBox.Show("Введите корректный ID товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox32.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество должно быть положительным числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBox24.Text, out pricePerUnit) || pricePerUnit < 0)
            {
                MessageBox.Show("Цена за единицу должна быть неотрицательной.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            totalCost = quantity * pricePerUnit;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE dbo.Позиции_Заявки_Поставщикам 
                        SET 
                            Id_Заявки_Поставщику = @idRequest,
                            Id_Товара = @idProduct,
                            Количество = @quantity,
                            Цена_За_Единицу = @pricePerUnit,
                            Итоговая_Цена = @totalCost
                        WHERE Id_Позиции = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idRequest", idRequest);
                    cmd.Parameters.AddWithValue("@idProduct", idProduct);
                    cmd.Parameters.AddWithValue("@quantity", quantity);
                    cmd.Parameters.AddWithValue("@pricePerUnit", pricePerUnit);
                    cmd.Parameters.AddWithValue("@totalCost", totalCost);
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Позиция изменена успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSupplierRequestPositions();
                        ClearSupplierRequestPositionFields();
                    }
                    else
                    {
                        MessageBox.Show("Позиция не найдена или не изменена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Позиция с такими параметрами уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button21_Click(object sender, EventArgs e) // Удалить
        {
            if (dataGridView6.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите позицию для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить эту позицию?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int id;
            if (!int.TryParse(textBox33.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID позиции.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM dbo.Позиции_Заявки_Поставщикам WHERE Id_Позиции = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Позиция удалена успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSupplierRequestPositions();
                        ClearSupplierRequestPositionFields();
                    }
                    else
                    {
                        MessageBox.Show("Позиция не найдена или не удалена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("Нельзя удалить позицию, так как она используется в других таблицах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView6_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView6.Rows.Count)
            {
                DataGridViewRow row = dataGridView6.Rows[e.RowIndex];
                textBox33.Text = row.Cells["Id_Позиции"].Value?.ToString() ?? "";
                textBox31.Text = row.Cells["Id_Заявки_Поставщику"].Value?.ToString() ?? "";
                textBox30.Text = row.Cells["Id_Товара"].Value?.ToString() ?? "";
                textBox32.Text = row.Cells["Количество"].Value?.ToString() ?? "";
                textBox24.Text = row.Cells["Цена_За_Единицу"].Value?.ToString() ?? "";
                textBox23.Text = row.Cells["Итоговая_Цена"].Value?.ToString() ?? "";
            }
        }

        private void ClearSupplierRequestPositionFields()
        {
            textBox33.Clear();
            textBox31.Clear();
            textBox30.Clear();
            textBox32.Clear();
            textBox24.Clear();
            textBox23.Clear();
            textBox34.Clear();
            dataGridView6.ClearSelection();
        }

        #endregion

        #region === Обработка кнопок для Партнеров ===

        private void button28_Click(object sender, EventArgs e) // Поиск
        {
            string search = textBox41.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadPartners();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            Id_Партнера,
                            Название_Компании,
                            Контактное_Лицо,
                            Телефон,
                            Email,
                            ИНН,
                            Сумма_Продаж,
                            Процент_Скидки
                        FROM dbo.Партнеры 
                        WHERE Название_Компании LIKE @search OR Id_Партнера LIKE @search";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView7.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button27_Click(object sender, EventArgs e) // Добавить
        {
            string companyName = textBox39.Text.Trim();
            string contactPerson = textBox35.Text.Trim();
            string phone = textBox37.Text.Trim();
            string email = textBox36.Text.Trim();
            string inn = textBox40.Text.Trim();
            decimal? salesAmount = null;
            decimal? discountPercent = null;

            if (string.IsNullOrEmpty(companyName))
            {
                MessageBox.Show("Введите название компании.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(inn))
            {
                MessageBox.Show("Введите ИНН.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(textBox42.Text))
            {
                if (!decimal.TryParse(textBox42.Text, out decimal sa) || sa < 0)
                {
                    MessageBox.Show("Сумма продаж должна быть неотрицательной.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                salesAmount = sa;
            }

            if (!string.IsNullOrEmpty(textBox43.Text))
            {
                if (!decimal.TryParse(textBox43.Text, out decimal dp) || dp < 0 || dp > 100)
                {
                    MessageBox.Show("Процент скидки должен быть от 0 до 100.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                discountPercent = dp;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO dbo.Партнеры 
                        (Название_Компании, Контактное_Лицо, Телефон, Email, ИНН, Сумма_Продаж, Процент_Скидки) 
                        VALUES (@companyName, @contactPerson, @phone, @email, @inn, @salesAmount, @discountPercent)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@companyName", companyName);
                    cmd.Parameters.AddWithValue("@contactPerson", contactPerson ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@phone", phone ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@email", email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@inn", inn);
                    cmd.Parameters.AddWithValue("@salesAmount", salesAmount ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@discountPercent", discountPercent ?? (object)DBNull.Value);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Партнер добавлен успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPartners();
                        ClearPartnerFields();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить партнера.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Партнер с таким ИНН уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button26_Click(object sender, EventArgs e) // Изменить
        {
            if (dataGridView7.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите партнера для изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            if (!int.TryParse(textBox40.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID партнера.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string companyName = textBox39.Text.Trim();
            string contactPerson = textBox35.Text.Trim();
            string phone = textBox37.Text.Trim();
            string email = textBox36.Text.Trim();
            string inn = textBox40.Text.Trim();
            decimal? salesAmount = null;
            decimal? discountPercent = null;

            if (string.IsNullOrEmpty(companyName))
            {
                MessageBox.Show("Введите название компании.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(inn))
            {
                MessageBox.Show("Введите ИНН.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(textBox42.Text))
            {
                if (!decimal.TryParse(textBox42.Text, out decimal sa) || sa < 0)
                {
                    MessageBox.Show("Сумма продаж должна быть неотрицательной.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                salesAmount = sa;
            }

            if (!string.IsNullOrEmpty(textBox43.Text))
            {
                if (!decimal.TryParse(textBox43.Text, out decimal dp) || dp < 0 || dp > 100)
                {
                    MessageBox.Show("Процент скидки должен быть от 0 до 100.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                discountPercent = dp;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE dbo.Партнеры 
                        SET 
                            Название_Компании = @companyName,
                            Контактное_Лицо = @contactPerson,
                            Телефон = @phone,
                            Email = @email,
                            ИНН = @inn,
                            Сумма_Продаж = @salesAmount,
                            Процент_Скидки = @discountPercent
                        WHERE Id_Партнера = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@companyName", companyName);
                    cmd.Parameters.AddWithValue("@contactPerson", contactPerson ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@phone", phone ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@email", email ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@inn", inn);
                    cmd.Parameters.AddWithValue("@salesAmount", salesAmount ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@discountPercent", discountPercent ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Партнер изменён успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPartners();
                        ClearPartnerFields();
                    }
                    else
                    {
                        MessageBox.Show("Партнер не найден или не изменён.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Партнер с таким ИНН уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button25_Click(object sender, EventArgs e) // Удалить
        {
            if (dataGridView7.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите партнера для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить этого партнера?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int id;
            if (!int.TryParse(textBox40.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID партнера.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM dbo.Партнеры WHERE Id_Партнера = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Партнер удалён успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPartners();
                        ClearPartnerFields();
                    }
                    else
                    {
                        MessageBox.Show("Партнер не найден или не удалён.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("Нельзя удалить партнера, так как он используется в других таблицах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView7_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView7.Rows.Count)
            {
                DataGridViewRow row = dataGridView7.Rows[e.RowIndex];
                textBox40.Text = row.Cells["Id_Партнера"].Value?.ToString() ?? "";
                textBox39.Text = row.Cells["Название_Компании"].Value?.ToString() ?? "";
                textBox35.Text = row.Cells["Контактное_Лицо"].Value?.ToString() ?? "";
                textBox37.Text = row.Cells["Телефон"].Value?.ToString() ?? "";
                textBox36.Text = row.Cells["Email"].Value?.ToString() ?? "";
                textBox42.Text = row.Cells["Сумма_Продаж"].Value?.ToString() ?? "";
                textBox43.Text = row.Cells["Процент_Скидки"].Value?.ToString() ?? "";
            }
        }

        private void ClearPartnerFields()
        {
            textBox40.Clear();
            textBox39.Clear();
            textBox35.Clear();
            textBox37.Clear();
            textBox36.Clear();
            textBox42.Clear();
            textBox43.Clear();
            textBox41.Clear();
            dataGridView7.ClearSelection();
        }

        #endregion


        #region === Обработка кнопок для "Заявки партнеров" ===

        private void button36_Click(object sender, EventArgs e) // Поиск
        {
            string search = textBox57.Text.Trim(); // Используем textBox57 вместо textBox55
            if (string.IsNullOrEmpty(search))
            {
                LoadPartnerRequests();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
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
        FROM dbo.Заявки_Партнеров 
        WHERE Id_Заявки LIKE @search";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView9.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button35_Click(object sender, EventArgs e) // Добавить
        {
            int idPartner;
            int idEmployee;
            DateTime dateRequest;
            DateTime? dateShipment = null;
            DateTime? prepaymentDeadline = null;
            string status = comboBox1.SelectedItem?.ToString() ?? "Новая"; // Получаем из ComboBox
            decimal? amount = null;
            decimal? discount = null;
            bool prepayment = false;

            if (!int.TryParse(textBox53.Text, out idPartner) || idPartner <= 0)
            {
                MessageBox.Show("Введите корректный ID партнера.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox54.Text, out idEmployee) || idEmployee <= 0)
            {
                MessageBox.Show("Введите корректный ID сотрудника.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dateRequest = dateTimePicker3.Value;

            if (dateTimePicker4.Value != DateTime.MinValue)
                dateShipment = dateTimePicker4.Value;

            if (dateTimePicker5.Value != DateTime.MinValue)
                prepaymentDeadline = dateTimePicker5.Value;

            if (!string.IsNullOrEmpty(textBox59.Text))
            {
                if (!decimal.TryParse(textBox59.Text, out decimal a) || a < 0)
                {
                    MessageBox.Show("Сумма должна быть неотрицательной.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                amount = a;
            }

            if (!string.IsNullOrEmpty(textBox58.Text))
            {
                if (!decimal.TryParse(textBox58.Text, out decimal d) || d < 0)
                {
                    MessageBox.Show("Скидка должна быть неотрицательной.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                discount = d;
            }

            if (!string.IsNullOrEmpty(textBox60.Text))
            {
                prepayment = textBox60.Text.Trim().ToLower() == "да" || textBox60.Text.Trim() == "1" || textBox60.Text.Trim() == "true";
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
        INSERT INTO dbo.Заявки_Партнеров 
        (Id_Партнера, Id_Сотрудника, Дата_Заявки, Дата_Отгрузки, Срок_Предоплаты, Статус_Заявки, Сумма, Скидка, Предоплата) 
        VALUES (@idPartner, @idEmployee, @dateRequest, @dateShipment, @prepaymentDeadline, @status, @amount, @discount, @prepayment)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idPartner", idPartner);
                    cmd.Parameters.AddWithValue("@idEmployee", idEmployee);
                    cmd.Parameters.AddWithValue("@dateRequest", dateRequest);
                    cmd.Parameters.AddWithValue("@dateShipment", dateShipment ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@prepaymentDeadline", prepaymentDeadline ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@amount", amount ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@discount", discount ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@prepayment", prepayment);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Заявка добавлена успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPartnerRequests();
                        ClearPartnerRequestFields();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить заявку.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button34_Click(object sender, EventArgs e) // Изменить
        {
            if (dataGridView9.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку для изменения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            if (!int.TryParse(textBox56.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID заявки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int idPartner;
            int idEmployee;
            DateTime dateRequest;
            DateTime? dateShipment = null;
            DateTime? prepaymentDeadline = null;
            string status = comboBox1.SelectedItem?.ToString() ?? "Новая";
            decimal? amount = null;
            decimal? discount = null;
            bool prepayment = false;

            if (!int.TryParse(textBox53.Text, out idPartner) || idPartner <= 0)
            {
                MessageBox.Show("Введите корректный ID партнера.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox54.Text, out idEmployee) || idEmployee <= 0)
            {
                MessageBox.Show("Введите корректный ID сотрудника.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dateRequest = dateTimePicker3.Value;

            if (dateTimePicker4.Value != DateTime.MinValue)
                dateShipment = dateTimePicker4.Value;

            if (dateTimePicker5.Value != DateTime.MinValue)
                prepaymentDeadline = dateTimePicker5.Value;

            if (!string.IsNullOrEmpty(textBox59.Text))
            {
                if (!decimal.TryParse(textBox59.Text, out decimal a) || a < 0)
                {
                    MessageBox.Show("Сумма должна быть неотрицательной.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                amount = a;
            }

            if (!string.IsNullOrEmpty(textBox58.Text))
            {
                if (!decimal.TryParse(textBox58.Text, out decimal d) || d < 0)
                {
                    MessageBox.Show("Скидка должна быть неотрицательной.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                discount = d;
            }

            if (!string.IsNullOrEmpty(textBox60.Text))
            {
                prepayment = textBox60.Text.Trim().ToLower() == "да" || textBox60.Text.Trim() == "1" || textBox60.Text.Trim() == "true";
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
        UPDATE dbo.Заявки_Партнеров 
        SET 
            Id_Партнера = @idPartner,
            Id_Сотрудника = @idEmployee,
            Дата_Заявки = @dateRequest,
            Дата_Отгрузки = @dateShipment,
            Срок_Предоплаты = @prepaymentDeadline,
            Статус_Заявки = @status,
            Сумма = @amount,
            Скидка = @discount,
            Предоплата = @prepayment
        WHERE Id_Заявки = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idPartner", idPartner);
                    cmd.Parameters.AddWithValue("@idEmployee", idEmployee);
                    cmd.Parameters.AddWithValue("@dateRequest", dateRequest);
                    cmd.Parameters.AddWithValue("@dateShipment", dateShipment ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@prepaymentDeadline", prepaymentDeadline ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@amount", amount ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@discount", discount ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@prepayment", prepayment);
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Заявка изменена успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPartnerRequests();
                        ClearPartnerRequestFields();
                    }
                    else
                    {
                        MessageBox.Show("Заявка не найдена или не изменена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button33_Click(object sender, EventArgs e) // Удалить
        {
            if (dataGridView9.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить эту заявку?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int id;
            if (!int.TryParse(textBox56.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID заявки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM dbo.Заявки_Партнеров WHERE Id_Заявки = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Заявка удалена успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPartnerRequests();
                        ClearPartnerRequestFields();
                    }
                    else
                    {
                        MessageBox.Show("Заявка не найдена или не удалена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("Нельзя удалить заявку, так как она используется в других таблицах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView9_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView9.Rows.Count)
            {
                DataGridViewRow row = dataGridView9.Rows[e.RowIndex];
                textBox56.Text = row.Cells["Id_Заявки"].Value?.ToString() ?? "";
                textBox53.Text = row.Cells["Id_Партнера"].Value?.ToString() ?? "";
                textBox54.Text = row.Cells["Id_Сотрудника"].Value?.ToString() ?? "";

                // Дата заявки
                if (row.Cells["Дата_Заявки"].Value != null && row.Cells["Дата_Заявки"].Value != DBNull.Value)
                {
                    dateTimePicker3.Value = Convert.ToDateTime(row.Cells["Дата_Заявки"].Value);
                }
                else
                {
                    dateTimePicker3.Value = DateTime.Now;
                }

                // Дата отгрузки
                if (row.Cells["Дата_Отгрузки"].Value != null && row.Cells["Дата_Отгрузки"].Value != DBNull.Value)
                {
                    dateTimePicker4.Value = Convert.ToDateTime(row.Cells["Дата_Отгрузки"].Value);
                }
                else
                {
                    dateTimePicker4.Value = DateTime.Now;
                }

                // Срок предоплаты
                if (row.Cells["Срок_Предоплаты"].Value != null && row.Cells["Срок_Предоплаты"].Value != DBNull.Value)
                {
                    dateTimePicker5.Value = Convert.ToDateTime(row.Cells["Срок_Предоплаты"].Value);
                }
                else
                {
                    dateTimePicker5.Value = DateTime.Now;
                }

                // Статус заявки
                comboBox1.SelectedItem = row.Cells["Статус_Заявки"].Value?.ToString();

                // Сумма
                textBox59.Text = row.Cells["Сумма"].Value?.ToString() ?? "";

                textBox58.Text = row.Cells["Скидка"].Value?.ToString() ?? "";

                if (row.Cells["Предоплата"].Value != null && row.Cells["Предоплата"].Value != DBNull.Value)
                {
                    bool isPrepaid = Convert.ToBoolean(row.Cells["Предоплата"].Value);
                    textBox60.Text = isPrepaid ? "Да" : "Нет";
                }
                else
                {
                    textBox60.Text = "Нет";
                }
            }
        }

        private void ClearPartnerRequestFields()
        {
            textBox56.Clear();
            textBox53.Clear();
            textBox54.Clear();
            textBox59.Clear();
            textBox58.Clear();
            textBox60.Clear();
            textBox57.Clear(); // Поле поиска
            dateTimePicker3.Value = DateTime.Now;
            dateTimePicker4.Value = DateTime.Now;
            dateTimePicker5.Value = DateTime.Now;
            comboBox1.SelectedIndex = -1; // Сбрасываем ComboBox
            dataGridView9.ClearSelection();
        }

        // Заполнение ComboBox при загрузке формы
        private void InitializeStatusComboBox()
        {
            comboBox1.Items.AddRange(new[] { "Новая", "Принята", "Отклонена", "В работе", "Завершена" });
            comboBox1.SelectedIndex = 0; // По умолчанию "Новая"
        }


        #endregion

        #region === Обработка кнопок для "Заявки поставщикам" ===

        private void button40_Click(object sender, EventArgs e) // Поиск
        {
            string search = textBox64.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadSupplierRequests();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
        SELECT 
            Id_Заявки_Поставщику,
            Id_Поставщика,
            Id_Сотрудника,
            Дата_Заявки,
            Дата_Приемки,
            Статус_Заявки,
            Сумма,
            Предоплата
        FROM dbo.Заявки_Поставщикам 
        WHERE Id_Заявки LIKE @search";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView10.DataSource = dt;

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("Заявки по вашему запросу не найдены.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button39_Click(object sender, EventArgs e) // Добавить
        {
            int idSupplier;
            int idEmployee;
            DateTime dateRequest = dateTimePicker6.Value;
            DateTime? dateReceipt = dateTimePicker8.Value != DateTime.MinValue ? dateTimePicker8.Value : (DateTime?)null;
            string status = comboBox2.SelectedItem?.ToString() ?? "Новая";
            decimal? amount = null;
            bool prepayment = false;

            if (!int.TryParse(textBox61.Text, out idSupplier) || idSupplier <= 0)
            {
                MessageBox.Show("Введите корректный ID поставщика.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox62.Text, out idEmployee) || idEmployee <= 0)
            {
                MessageBox.Show("Введите корректный ID сотрудника.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(textBox52.Text))
            {
                if (!decimal.TryParse(textBox52.Text, out decimal a) || a < 0)
                {
                    MessageBox.Show("Сумма должна быть неотрицательной.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                amount = a;
            }

            if (!string.IsNullOrEmpty(textBox51.Text))
            {
                string prepaidText = textBox51.Text.Trim().ToLower();
                prepayment = prepaidText == "да" || prepaidText == "1" || prepaidText == "true";
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
        INSERT INTO dbo.Заявки_Поставщикам 
        (Id_Поставщика, Id_Сотрудника, Дата_Заявки, Дата_Приемки, Статус_Заявки, Сумма, Предоплата) 
        VALUES (@idSupplier, @idEmployee, @dateRequest, @dateReceipt, @status, @amount, @prepayment)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idSupplier", idSupplier);
                    cmd.Parameters.AddWithValue("@idEmployee", idEmployee);
                    cmd.Parameters.AddWithValue("@dateRequest", dateRequest);
                    cmd.Parameters.AddWithValue("@dateReceipt", dateReceipt ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@amount", amount ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@prepayment", prepayment);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Заявка успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSupplierRequests();
                        ClearSupplierRequestFields();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить заявку.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button38_Click(object sender, EventArgs e) // Изменить
        {
            if (dataGridView10.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку для изменения.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            if (!int.TryParse(textBox63.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID заявки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int idSupplier;
            int idEmployee;
            DateTime dateRequest = dateTimePicker6.Value;
            DateTime? dateReceipt = dateTimePicker8.Value != DateTime.MinValue ? dateTimePicker8.Value : (DateTime?)null;
            string status = comboBox2.SelectedItem?.ToString() ?? "Новая";
            decimal? amount = null;
            bool prepayment = false;

            if (!int.TryParse(textBox61.Text, out idSupplier) || idSupplier <= 0)
            {
                MessageBox.Show("Введите корректный ID поставщика.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox62.Text, out idEmployee) || idEmployee <= 0)
            {
                MessageBox.Show("Введите корректный ID сотрудника.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(textBox52.Text))
            {
                if (!decimal.TryParse(textBox52.Text, out decimal a) || a < 0)
                {
                    MessageBox.Show("Сумма должна быть неотрицательной.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                amount = a;
            }

            if (!string.IsNullOrEmpty(textBox51.Text))
            {
                string prepaidText = textBox51.Text.Trim().ToLower();
                prepayment = prepaidText == "да" || prepaidText == "1" || prepaidText == "true";
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
        UPDATE dbo.Заявки_Поставщикам 
        SET 
            Id_Поставщика = @idSupplier,
            Id_Сотрудника = @idEmployee,
            Дата_Заявки = @dateRequest,
            Дата_Приемки = @dateReceipt,
            Статус_Заявки = @status,
            Сумма = @amount,
            Предоплата = @prepayment
        WHERE Id_Заявки = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idSupplier", idSupplier);
                    cmd.Parameters.AddWithValue("@idEmployee", idEmployee);
                    cmd.Parameters.AddWithValue("@dateRequest", dateRequest);
                    cmd.Parameters.AddWithValue("@dateReceipt", dateReceipt ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@status", status);
                    cmd.Parameters.AddWithValue("@amount", amount ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@prepayment", prepayment);
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Заявка успешно изменена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSupplierRequests();
                        ClearSupplierRequestFields();
                    }
                    else
                    {
                        MessageBox.Show("Заявка не найдена или не изменена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button37_Click(object sender, EventArgs e) // Удалить
        {
            if (dataGridView10.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите заявку для удаления.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить выбранную заявку?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int id;
            if (!int.TryParse(textBox63.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID заявки.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM dbo.Заявки_Поставщикам WHERE Id_Заявки_Поставщику = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Заявка успешно удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSupplierRequests();
                        ClearSupplierRequestFields();
                    }
                    else
                    {
                        MessageBox.Show("Заявка не найдена или не удалена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("Нельзя удалить заявку, так как она используется в других таблицах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView10_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView10.Rows.Count)
            {
                DataGridViewRow row = dataGridView10.Rows[e.RowIndex];
                textBox63.Text = row.Cells["Id_Заявки_Поставщику"].Value?.ToString() ?? "";
                textBox61.Text = row.Cells["Id_Поставщика"].Value?.ToString() ?? "";
                textBox62.Text = row.Cells["Id_Сотрудника"].Value?.ToString() ?? "";

                if (row.Cells["Дата_Заявки"].Value != null && row.Cells["Дата_Заявки"].Value != DBNull.Value)
                    dateTimePicker6.Value = Convert.ToDateTime(row.Cells["Дата_Заявки"].Value);
                else
                    dateTimePicker6.Value = DateTime.Now;

                if (row.Cells["Дата_Приемки"].Value != null && row.Cells["Дата_Приемки"].Value != DBNull.Value)
                    dateTimePicker8.Value = Convert.ToDateTime(row.Cells["Дата_Приемки"].Value);
                else
                    dateTimePicker8.Value = DateTime.Now;

                comboBox2.SelectedItem = row.Cells["Статус_Заявки"].Value?.ToString();

                textBox52.Text = row.Cells["Сумма"].Value?.ToString() ?? "";

                if (row.Cells["Предоплата"].Value != null && row.Cells["Предоплата"].Value != DBNull.Value)
                {
                    bool isPrepaid = Convert.ToBoolean(row.Cells["Предоплата"].Value);
                    textBox51.Text = isPrepaid ? "Да" : "Нет";
                }
                else
                {
                    textBox51.Text = "Нет";
                }
            }
        }

        private void ClearSupplierRequestFields()
        {
            textBox63.Clear();
            textBox61.Clear();
            textBox62.Clear();
            textBox52.Clear();
            textBox51.Clear();
            textBox64.Clear(); // Поле поиска
            dateTimePicker6.Value = DateTime.Now;
            dateTimePicker8.Value = DateTime.Now;
            comboBox2.SelectedIndex = -1;
            dataGridView10.ClearSelection();
        }

        // Инициализация ComboBox со статусами
        private void InitializeStatusComboBoxForSuppliers()
        {
            comboBox2.Items.AddRange(new[] { "Новая", "Принята", "Отклонена", "В работе", "Завершена" });
            comboBox2.SelectedIndex = 0;
        }

        #endregion

        #region === Обработка кнопок для "Материалы" ===

        private void button44_Click(object sender, EventArgs e) // Поиск
        {
            string search = textBox70.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadMaterials();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
        SELECT 
            Id_Материала,
            Название,
            Единица_Измерения,
            Минимальный_Остаток,
            Заказано_У_Поставщика
        FROM dbo.Материалы 
        WHERE Id_Материала LIKE @search OR Название LIKE @search";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridView11.DataSource = dt;

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("Материалы по вашему запросу не найдены.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button43_Click(object sender, EventArgs e) // Добавить
        {
            string name = textBox68.Text.Trim();
            string unit = comboBox3.SelectedItem?.ToString() ?? "";
            int? minStock = null;
            bool? ordered = null;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название материала.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(unit))
            {
                MessageBox.Show("Выберите единицу измерения.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(textBox67.Text))
            {
                if (!int.TryParse(textBox67.Text, out int m) || m < 0)
                {
                    MessageBox.Show("Минимальный остаток должен быть неотрицательным.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                minStock = m;
            }

            if (!string.IsNullOrEmpty(textBox66.Text))
            {
                string val = textBox66.Text.Trim().ToLower();
                ordered = val == "да" || val == "1" || val == "true";
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
        INSERT INTO dbo.Материалы 
        (Название, Единица_Измерения, Минимальный_Остаток, Заказано_У_Поставщика) 
        VALUES (@name, @unit, @minStock, @ordered)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@unit", unit);
                    cmd.Parameters.AddWithValue("@minStock", minStock ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ordered", ordered ?? (object)DBNull.Value);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Материал успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMaterials();
                        ClearMaterialFields();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить материал.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Материал с таким названием уже существует.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button42_Click(object sender, EventArgs e) // Изменить
        {
            if (dataGridView11.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите материал для изменения.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id;
            if (!int.TryParse(textBox69.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID материала.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string name = textBox68.Text.Trim();
            string unit = comboBox3.SelectedItem?.ToString() ?? "";
            int? minStock = null;
            bool? ordered = null;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название материала.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(unit))
            {
                MessageBox.Show("Выберите единицу измерения.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(textBox67.Text))
            {
                if (!int.TryParse(textBox67.Text, out int m) || m < 0)
                {
                    MessageBox.Show("Минимальный остаток должен быть неотрицательным.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                minStock = m;
            }

            if (!string.IsNullOrEmpty(textBox66.Text))
            {
                string val = textBox66.Text.Trim().ToLower();
                ordered = val == "да" || val == "1" || val == "true";
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
        UPDATE dbo.Материалы 
        SET 
            Название = @name,
            Единица_Измерения = @unit,
            Минимальный_Остаток = @minStock,
            Заказано_У_Поставщика = @ordered
        WHERE Id_Материала = @id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@unit", unit);
                    cmd.Parameters.AddWithValue("@minStock", minStock ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@ordered", ordered ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Материал успешно изменен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMaterials();
                        ClearMaterialFields();
                    }
                    else
                    {
                        MessageBox.Show("Материал не найден или не изменен.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button41_Click(object sender, EventArgs e) // Удалить
        {
            if (dataGridView11.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите материал для удаления.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить этот материал?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int id;
            if (!int.TryParse(textBox69.Text, out id) || id <= 0)
            {
                MessageBox.Show("Некорректный ID материала.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM dbo.Материалы WHERE Id_Материала = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Материал успешно удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadMaterials();
                        ClearMaterialFields();
                    }
                    else
                    {
                        MessageBox.Show("Материал не найден или не удален.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("Нельзя удалить материал, так как он используется в других таблицах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView11_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView11.Rows.Count)
            {
                DataGridViewRow row = dataGridView11.Rows[e.RowIndex];
                textBox69.Text = row.Cells["Id_Материала"].Value?.ToString() ?? "";
                textBox68.Text = row.Cells["Название"].Value?.ToString() ?? "";
                comboBox3.SelectedItem = row.Cells["Единица_Измерения"].Value?.ToString();
                textBox67.Text = row.Cells["Минимальный_Остаток"].Value?.ToString() ?? "";
                textBox66.Text = row.Cells["Заказано_У_Поставщика"].Value?.ToString() ?? "";

                if (row.Cells["Заказано_У_Поставщика"].Value != null && row.Cells["Заказано_У_Поставщика"].Value != DBNull.Value)
                {
                    bool isOrdered = Convert.ToBoolean(row.Cells["Заказано_У_Поставщика"].Value);
                    textBox66.Text = isOrdered ? "Да" : "Нет";
                }
                else
                {
                    textBox66.Text = "Нет";
                }
            }
        }

        private void ClearMaterialFields()
        {
            textBox69.Clear();
            textBox68.Clear();
            textBox67.Clear();
            textBox66.Clear();
            textBox70.Clear(); // Поле поиска
            comboBox3.SelectedIndex = -1; // Сбрасываем ComboBox
            dataGridView11.ClearSelection();
        }

        // Инициализация ComboBox для единиц измерения
        private void InitializeUnitComboBox()
        {
            comboBox3.Items.AddRange(new[] { "шт", "кг", "м", "л", "м²", "м³", "комплект" });
            comboBox3.SelectedIndex = 0; // По умолчанию "шт"
        }


        #endregion

        #region === Обработка кнопок для "Нормы расходов" ===

        private void button48_Click(object sender, EventArgs e) // Поиск
        {
            string search = textBox73.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                LoadConsumptionNorms();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Приводим числовые поля к NVARCHAR для LIKE, чтобы не ломаться на int/decimal
                    string query = @"
SELECT 
    [Id_товара] AS IdTovara,
    [Id_Материала] AS IdMateriala,
    [Количество] AS Kolichestvo
FROM [dbo].[Нормы_Расходов]
WHERE CAST([Id_товара] AS NVARCHAR(50)) LIKE @search
   OR CAST([Id_Материала] AS NVARCHAR(50)) LIKE @search
   OR CAST([Количество] AS NVARCHAR(50)) LIKE @search;";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView12.AutoGenerateColumns = true;
                    dataGridView12.DataSource = dt;

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("Нормы расходов по вашему запросу не найдены.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button47_Click(object sender, EventArgs e) // Добавить
        {
            int idTovara;
            int idMateriala;
            decimal kolichestvo;

            if (!int.TryParse(textBox72.Text, out idTovara) || idTovara <= 0)
            {
                MessageBox.Show("Введите корректный ID товара.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(textBox71.Text, out idMateriala) || idMateriala <= 0)
            {
                MessageBox.Show("Введите корректный ID материала.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(textBox55.Text, out kolichestvo) || kolichestvo < 0)
            {
                MessageBox.Show("Количество должно быть неотрицательным числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
INSERT INTO [dbo].[Нормы_Расходов] ( [Id_товара], [Id_Материала], [Количество] ) 
VALUES (@idTovara, @idMateriala, @kolichestvo);";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idTovara", idTovara);
                    cmd.Parameters.AddWithValue("@idMateriala", idMateriala);
                    cmd.Parameters.AddWithValue("@kolichestvo", kolichestvo);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Норма расхода успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadConsumptionNorms();
                        ClearConsumptionNormFields();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить норму расхода.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 2627 || sqlEx.Number == 2601)
            {
                MessageBox.Show("Такая запись уже существует (дубликат составного ключа).", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button46_Click(object sender, EventArgs e) // Изменить
        {
            if (dataGridView12.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для изменения.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idTovara;
            int idMateriala;
            decimal kolichestvo;

            if (!int.TryParse(textBox72.Text, out idTovara) || idTovara <= 0)
            {
                MessageBox.Show("Введите корректный ID товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(textBox71.Text, out idMateriala) || idMateriala <= 0)
            {
                MessageBox.Show("Введите корректный ID материала.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(textBox55.Text, out kolichestvo) || kolichestvo < 0)
            {
                MessageBox.Show("Количество должно быть неотрицательным числом.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
UPDATE [dbo].[Нормы_Расходов]
SET [Количество] = @kolichestvo
WHERE [Id_товара] = @idTovara AND [Id_Материала] = @idMateriala;";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@kolichestvo", kolichestvo);
                    cmd.Parameters.AddWithValue("@idTovara", idTovara);
                    cmd.Parameters.AddWithValue("@idMateriala", idMateriala);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Норма расхода успешно изменена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadConsumptionNorms();
                        ClearConsumptionNormFields();
                    }
                    else
                    {
                        MessageBox.Show("Запись не найдена или не изменена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button45_Click(object sender, EventArgs e) // Удалить
        {
            if (dataGridView12.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запись для удаления.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить эту норму расхода?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            int idTovara;
            int idMateriala;

            if (!int.TryParse(textBox72.Text, out idTovara) || idTovara <= 0)
            {
                MessageBox.Show("Некорректный ID товара.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(textBox71.Text, out idMateriala) || idMateriala <= 0)
            {
                MessageBox.Show("Некорректный ID материала.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
DELETE FROM [dbo].[Нормы_Расходов]
WHERE [Id_товара] = @idTovara AND [Id_Материала] = @idMateriala;";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@idTovara", idTovara);
                    cmd.Parameters.AddWithValue("@idMateriala", idMateriala);
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Норма расхода успешно удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadConsumptionNorms();
                        ClearConsumptionNormFields();
                    }
                    else
                    {
                        MessageBox.Show("Запись не найдена или не удалена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("Нельзя удалить норму расхода, так как она используется в других таблицах.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView12_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView12.Rows.Count)
            {
                DataGridViewRow row = dataGridView12.Rows[e.RowIndex];
                // Используем алиасы (IdTovara, IdMateriala, Kolichestvo), которые мы задали в SELECT
                textBox72.Text = row.Cells["IdTovara"].Value?.ToString() ?? "";
                textBox71.Text = row.Cells["IdMateriala"].Value?.ToString() ?? "";
                textBox55.Text = row.Cells["Kolichestvo"].Value?.ToString() ?? "";
            }
        }
        private void ClearConsumptionNormFields()
        {
            // Очистка полей ввода для «Нормы расходов»
            textBox72?.Clear(); // ID товара
            textBox71?.Clear(); // ID материала
            textBox55?.Clear(); // Количество
            textBox73?.Clear(); // Поле поиска

            // Снять выделение в гриде (если грид инициализирован)
            if (dataGridView12 != null)
                dataGridView12.ClearSelection();
        }


        #endregion

        private void textBox71_TextChanged(object sender, EventArgs e)
        {

        }
    }
}