using System.Globalization;

namespace Практика
{
    public static class PriceCalculator
    {
        public static string CalculateTotal(string quantityText, string priceText)
        {
            if (decimal.TryParse(quantityText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal quantity) &&
                decimal.TryParse(priceText, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
            {
                // Всегда форматируем с точкой, как в англоязычной системе
                return (quantity * price).ToString("F2", CultureInfo.InvariantCulture);
            }
            return "0.00";
        }
    }
}