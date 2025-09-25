using System;
using System.Data.SqlClient;

namespace Практика
{
    public class AuthService
    {
        private readonly string _connectionString;

        public AuthService(string connectionString)
        {
            _connectionString = connectionString;
        }

        public AuthResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return new AuthResult { Success = false, ErrorMessage = "Заполните все поля!" };

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    const string query = @"
                        SELECT 
                            s.Id_Сотрудника, 
                            s.ФИО, 
                            s.Email, 
                            r.Название as Роль
                        FROM Сотрудники s 
                        JOIN Роли r ON s.Id_Роли = r.Id_Роли 
                        WHERE s.Email = @email AND s.[Пароль] = @password";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@password", password);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new AuthResult
                                {
                                    Success = true,
                                    EmployeeId = Convert.ToInt32(reader["Id_Сотрудника"]),
                                    EmployeeName = reader["ФИО"].ToString(),
                                    Role = reader["Роль"].ToString()
                                };
                            }
                            else
                            {
                                return new AuthResult { Success = false, ErrorMessage = "Неверный логин или пароль!" };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return new AuthResult { Success = false, ErrorMessage = $"Ошибка подключения к БД: {ex.Message}" };
            }
        }
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Role { get; set; }
        public string ErrorMessage { get; set; }
    }
}