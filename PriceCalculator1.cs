using System.Globalization;

namespace Практика
{
    public static class PriceCalculator1
    {
        /// <summary>
        /// Рассчитывает итоговую сумму = Количество × Цена за единицу.
        /// Всегда использует точку как десятичный разделитель (InvariantCulture).
        /// Возвращает "0.00" при ошибке или недопустимых значениях.
        /// </summary>
        public static string CalculateTotal1(string quantityText, string priceText)
        {
            if (decimal.TryParse(quantityText, NumberStyles.Float, CultureInfo.InvariantCulture, out var qty) &&
                decimal.TryParse(priceText, NumberStyles.Float, CultureInfo.InvariantCulture, out var price))
            {
                // Дополнительно: по бизнес-логике количество и цена должны быть > 0
                if (qty > 0 && price > 0)
                {
                    return (qty * price).ToString("F2", CultureInfo.InvariantCulture);
                }
            }
            return "0.00";
        }
    }
}