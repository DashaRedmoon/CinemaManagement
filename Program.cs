using System;
using CinemaManagement.Helpers;
using CinemaManagement.Models;
using CinemaManagement.Storage;
using System.IO;

namespace CinemaManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Проверка сохранения в JSON ===");

            // Данные храним в профиле пользователя: C:\Users\<имя>\AppData\Roaming\CinemaManagement
            // Так они не пропадут при пересборке проекта и не зависят от того, как запущена программа.
            string dataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "CinemaManagement");
            Directory.CreateDirectory(dataFolder); // создаст папку, если её ещё нет

            var storage = new DataStorage(Path.Combine(dataFolder, "cinema_data.json"));

            // 1. Создаём тестовые данные и сохраняем их в файл
            var data = new AppData();
            data.Movies.Add(new Movie { Id = 1, Title = "Мстители: Доктор Дум", Genre = "Фантастика", Description = "Захватывающее продолжение истории", DurationMinutes = 136 });
            data.Halls.Add(new Hall { Id = 1, Name = "Зал 1", Rows = 5, SeatsPerRow = 8 });
            data.Sessions.Add(new StandardSession { Id = 1, MovieId = 1, HallId = 1, StartTime = new DateTime(2026, 12, 25, 18, 30, 0), BasePrice = 300m });
            data.Sessions.Add(new NightSession { Id = 2, MovieId = 1, HallId = 1, StartTime = new DateTime(2026, 12, 25, 23, 45, 0), BasePrice = 300m });

            if (storage.Save(data))
            {
                Console.WriteLine("Данные сохранены в файл cinema_data.json");
            }

            // 2. Загружаем их обратно и печатаем
            AppData loaded = storage.Load();
            Console.WriteLine();
            Console.WriteLine("Загружено из файла:");
            Console.WriteLine("Фильмов: " + loaded.Movies.Count);
            Console.WriteLine("Залов: " + loaded.Halls.Count);
            Console.WriteLine("Сеансов: " + loaded.Sessions.Count);
            foreach (Session session in loaded.Sessions)
            {
                Console.WriteLine(session);
            }
        }
    }
}