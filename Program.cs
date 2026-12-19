using System;
using System.Collections.Generic;
using System.IO;
using CinemaManagement.Helpers;
using CinemaManagement.Managers;
using CinemaManagement.Models;
using CinemaManagement.Storage;

namespace CinemaManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            // Данные храним в профиле пользователя (C:\Users\<имя>\AppData\Roaming\CinemaManagement)
            string dataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "CinemaManagement");
            Directory.CreateDirectory(dataFolder);

            var storage = new DataStorage(Path.Combine(dataFolder, "cinema_data.json"));
            AppData data = storage.Load();

            var movieManager = new MovieManager(data, storage);
            var hallManager = new HallManager(data, storage);

            Console.WriteLine("=== Система управления кинотеатром ===");
            Console.WriteLine("Загружено из файла: фильмов " + data.Movies.Count
                + ", залов " + data.Halls.Count
                + ", сеансов " + data.Sessions.Count);

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine();
                Console.WriteLine("========= ГЛАВНОЕ МЕНЮ =========");
                Console.WriteLine("1. Фильмы");
                Console.WriteLine("2. Залы");
                Console.WriteLine("3. Сеансы");
                Console.WriteLine("4. Билеты");
                Console.WriteLine("0. Выход");
                int choice = InputHelper.ReadInt("Выберите пункт меню: ", 0, 4);

                Console.WriteLine();
                switch (choice)
                {
                    case 1:
                        MoviesMenu(movieManager);
                        break;
                    case 2:
                        HallsMenu(hallManager);
                        break;
                    case 3:
                    case 4:
                        Console.WriteLine("Этот раздел появится в следующих шагах.");
                        break;
                    case 0:
                        exit = true;
                        break;
                }
            }

            Console.WriteLine("До свидания!");
        }

        static void MoviesMenu(MovieManager movieManager)
        {
            bool back = false;
            while (!back)
            {
                Console.WriteLine();
                Console.WriteLine("========= ФИЛЬМЫ =========");
                Console.WriteLine("1. Показать все фильмы");
                Console.WriteLine("2. Добавить фильм");
                Console.WriteLine("0. Назад");
                int choice = InputHelper.ReadInt("Выберите пункт меню: ", 0, 2);

                Console.WriteLine();
                switch (choice)
                {
                    case 1:
                        ShowAllMovies(movieManager);
                        break;
                    case 2:
                        AddMovie(movieManager);
                        break;
                    case 0:
                        back = true;
                        break;
                }
            }
        }

        static void ShowAllMovies(MovieManager movieManager)
        {
            List<Movie> movies = movieManager.GetAll();

            if (movies.Count == 0)
            {
                Console.WriteLine("Фильмов пока нет. Добавьте первый фильм!");
                return;
            }

            Console.WriteLine("Всего фильмов: " + movies.Count);
            foreach (Movie movie in movies)
            {
                Console.WriteLine(movie);
                Console.WriteLine("   Описание: " + movie.Description);
            }
        }

        static void AddMovie(MovieManager movieManager)
        {
            Console.WriteLine("--- Добавление фильма ---");

            string title = InputHelper.ReadNonEmptyString("Название: ");
            string genre = InputHelper.ReadNonEmptyString("Жанр: ");
            string description = InputHelper.ReadNonEmptyString("Описание: ");
            int duration = InputHelper.ReadInt("Длительность в минутах (от 1 до 500): ", 1, 500);

            Movie movie = movieManager.Add(title, genre, description, duration);
            Console.WriteLine("Фильм добавлен: " + movie);
        }

        static void HallsMenu(HallManager hallManager)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("--- Залы ---");
                Console.WriteLine("1. Показать все залы");
                Console.WriteLine("2. Добавить зал");
                Console.WriteLine("0. Назад");
                int choice = InputHelper.ReadInt("Выбери действие: ", 0, 2);

                if (choice == 0)
                {
                    return;
                }
                else if (choice == 1)
                {
                    ShowAllHalls(hallManager);
                }
                else if (choice == 2)
                {
                    AddHall(hallManager);
                }
            }
        }

        static void ShowAllHalls(HallManager hallManager)
        {
            List<Hall> halls = hallManager.GetAll();

            Console.WriteLine();
            if (halls.Count == 0)
            {
                Console.WriteLine("Залов пока нет.");
                return;
            }

            Console.WriteLine("Список залов:");
            foreach (Hall hall in halls)
            {
                Console.WriteLine(hall);
            }
        }

        static void AddHall(HallManager hallManager)
        {
            Console.WriteLine();
            Console.WriteLine("--- Добавление зала ---");

            string name = InputHelper.ReadNonEmptyString("Название зала: ");
            int rows = InputHelper.ReadInt("Количество рядов (от 1 до 30): ", 1, 30);
            int seatsPerRow = InputHelper.ReadInt("Мест в ряду (от 1 до 30): ", 1, 30);

            Hall hall = hallManager.Add(name, rows, seatsPerRow);

            Console.WriteLine("Зал добавлен! Всего мест: " + hall.TotalSeats);
        }
    }
}