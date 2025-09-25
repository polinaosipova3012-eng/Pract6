using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практика
{
    internal class Calculator
    {
        private static string connectionString = @"Data Source=localhost\SQLEXPRESS01;Initial Catalog=Practica;Integrated Security=True";

        /// <summary>
        /// Рассчитывает количество материала, необходимого для производства продукции с учётом брака.
        /// </summary>
        /// <param name="idProductType">ID типа продукции (товара)</param>
        /// <param name="idMaterialType">ID типа материала</param>
        /// <param name="productCount">Количество продукции (целое, > 0)</param>
        /// <param name="param1">Параметр 1 продукции (> 0)</param>
        /// <param name="param2">Параметр 2 продукции (> 0)</param>
        /// <returns>Целое количество материала или -1 при ошибке</returns>
        public static int CalculateRequiredMaterial(
            int idProductType,
            int idMaterialType,
            int productCount,
            double param1,
            double param2)
        {
            // === 1. Валидация входных данных ===
            if (productCount <= 0 || param1 <= 0 || param2 <= 0)
                return -1;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // === 2. Получаем коэффициент типа продукции из таблицы Товары ===
                    string productQuery = "SELECT Коэффициент_Типа FROM dbo.Товары WHERE Id_Товара = @id";
                    decimal productCoeff;
                    using (var cmd = new SqlCommand(productQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", idProductType);
                        var result = cmd.ExecuteScalar();
                        if (result == null || result == DBNull.Value)
                            return -1; // Товар не найден
                        productCoeff = Convert.ToDecimal(result);
                    }

                    // === 3. Получаем процент брака из таблицы Материалы ===
                    string materialQuery = "SELECT Процент_Брака FROM dbo.Материалы WHERE Id_Материала = @id";
                    decimal wastePercent;
                    using (var cmd = new SqlCommand(materialQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", idMaterialType);
                        var result = cmd.ExecuteScalar();
                        if (result == null || result == DBNull.Value)
                            return -1; // Материал не найден
                        wastePercent = Convert.ToDecimal(result);
                    }

                    // === 4. Проверка корректности процента брака ===
                    if (wastePercent >= 100)
                        return -1; // Невозможно произвести при 100% браке

                    // === 5. Расчёт ===
                    double baseMaterial = productCount * param1 * param2 * (double)productCoeff;
                    double totalMaterial = baseMaterial / (1.0 - (double)wastePercent / 100.0);

                    // === 6. Округление вверх до целого ===
                    return (int)Math.Ceiling(totalMaterial);
                }
            }
            catch
            {
                return -1;
            }
        }
    }

}

