using System;
using System.Globalization;

namespace CinemaManagement.Helpers
{
    /// <summary>
    /// Безопасный ввод данных из консоли: если пользователь введёт не то,
    /// программа не упадёт, а попросит повторить ввод.
    /// Класс статический: объект создавать не нужно, методы вызываются
    /// напрямую, как Math.Round или Console.WriteLine.
    /// </summary>
    public static class InputHelper
    {
        /// <summary>
        /// Читает целое число в диапазоне от min до max.
        /// </summary>
        public static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out int value))
                {
                    if (value >= min && value <= max)
                    {
                        return value;
                    }
                    Console.WriteLine($"Число должно быть от {min} до {max}. Попробуйте ещё раз.");
                }
                else
                {
                    Console.WriteLine("Нужно ввести целое число. Попробуйте ещё раз.");
                }
            }
        }

        /// <summary>
        /// Читает денежную сумму не меньше min.
        /// Понимает и запятую (250,50), и точку (250.50) — см. комментарий ниже.
        /// </summary>
        public static decimal ReadDecimal(string prompt, decimal min)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                // TryParse зависит от языка Windows: на русском он ждёт запятую,
                // а на английском — точку. Пробуем оба варианта, чтобы работало всегда.
                if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal value) ||
                    decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out value))
                {
                    if (value >= min)
                    {
                        return value;
                    }
                    Console.WriteLine($"Число должно быть не меньше {min}. Попробуйте ещё раз.");
                }
                else
                {
                    Console.WriteLine("Нужно ввести число, например 250 или 250,50. Попробуйте ещё раз.");
                }
            }
        }

        /// <summary>
        /// Читает дату и время сеанса.
        /// </summary>
        public static DateTime ReadDateTime(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (DateTime.TryParse(input, out DateTime value))
                {
                    return value;
                }
                Console.WriteLine("Не удалось распознать дату. Пример: 25.12.2025 18:30. Попробуйте ещё раз.");
            }
        }

        /// <summary>
        /// Читает непустую строку (лишние пробелы по краям убирает).
        /// </summary>
        public static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Строка не может быть пустой. Попробуйте ещё раз.");
            }
        }
    }
}