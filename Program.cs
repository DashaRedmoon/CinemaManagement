using System;
using CinemaManagement.Helpers;

namespace CinemaManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Проверка безопасного ввода ===");
            Console.WriteLine("Попробуй ввести 'абракадабру' вместо числа — программа должна попросить повторить ввод.");
            Console.WriteLine();

            string movieTitle = InputHelper.ReadNonEmptyString("Название фильма: ");
            int duration = InputHelper.ReadInt("Длительность в минутах (от 30 до 300): ", 30, 300);
            decimal price = InputHelper.ReadDecimal("Базовая цена билета (руб.): ", 1);
            DateTime startTime = InputHelper.ReadDateTime("Дата и время сеанса (например, 25.12.2025 18:30): ");

            Console.WriteLine();
            Console.WriteLine("Вы ввели:");
            Console.WriteLine($"Фильм: {movieTitle}");
            Console.WriteLine($"Длительность: {duration} мин");
            Console.WriteLine($"Цена: {price} руб.");
            Console.WriteLine($"Сеанс: {startTime:dd.MM.yyyy HH:mm}");
        }
    }
}