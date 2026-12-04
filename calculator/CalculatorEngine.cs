using System;
using System.Data;

namespace calculator
{
    public class CalculatorEngine
    {
        public string Calculate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression)) return "0";

            try
            {
                // Заменяем запятую на точку для правильного парсинга
                string formattedExpr = expression.Replace(',', '.');

                // Проверка на явное деление на ноль перед вычислением
                if (formattedExpr.Contains("/0") || formattedExpr.Contains("/ 0"))
                {
                    return "Ошибка: деление на ноль";
                }

                // Вычисляем с помощью встроенного математического движка .NET (DataTable)
                // Он отлично соблюдает приоритет операций: 2 + 2 * 2 = 6
                var result = new DataTable().Compute(formattedExpr, null);
                double doubleResult = Convert.ToDouble(result);

                // Если результат ушел в бесконечность (например, при очень малом делении)
                if (double.IsInfinity(doubleResult) || double.IsNaN(doubleResult))
                    return "Ошибка: деление на ноль";

                // Возвращаем результат, убирая лишние нули и меняя точку обратно на запятую
                return doubleResult.ToString("G15").Replace('.', ',');
            }
            catch (DivideByZeroException)
            {
                return "Ошибка: деление на ноль";
            }
            catch (Exception)
            {
                return "Ошибка";
            }
        }

        public string SquareRoot(string value)
        {
            if (double.TryParse(value, out double num))
            {
                if (num < 0) return "Ошибка";
                return Math.Sqrt(num).ToString("G15").Replace('.', ',');
            }
            return "Ошибка";
        }

        public string Square(string value)
        {
            if (double.TryParse(value, out double num))
            {
                return (num * num).ToString("G15").Replace('.', ',');
            }
            return "Ошибка";
        }

        public string Percent(string value)
        {
            if (double.TryParse(value, out double num))
            {
                return (num / 100).ToString("G15").Replace('.', ',');
            }
            return "Ошибка";
        }
    }
}