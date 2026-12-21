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
            var sessionManager = new SessionManager(data, storage);
            var ticketManager = new TicketManager(data, storage);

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
                        SessionsMenu(sessionManager, movieManager, hallManager, ticketManager);
                        break;
                    case 4:
                        TicketsMenu(ticketManager, sessionManager, hallManager);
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
                int choice = InputHelper.ReadInt("Выберите действие: ", 0, 2);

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

        static void SessionsMenu(SessionManager sessionManager, MovieManager movieManager, HallManager hallManager, TicketManager ticketManager)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("--- Сеансы ---");
                Console.WriteLine("1. Показать расписание");
                Console.WriteLine("2. Добавить сеанс");
                Console.WriteLine("3. Найти сеансы фильма");
                Console.WriteLine("4. Схема мест сеанса");
                Console.WriteLine("0. Назад");
                int choice = InputHelper.ReadInt("Выберите действие: ", 0, 4);

                if (choice == 0)
                {
                    return;
                }
                else if (choice == 1)
                {
                    ShowSchedule(sessionManager);
                }
                else if (choice == 2)
                {
                    AddSession(sessionManager, movieManager, hallManager);
                }
                else if (choice == 3)
                {
                    FindSessionsByMovie(sessionManager, movieManager);
                }
                else if (choice == 4)
                {
                    ShowSeatMap(sessionManager, hallManager, ticketManager);
                }
            }
        }

        static void ShowSchedule(SessionManager sessionManager)
        {
            List<Session> sessions = sessionManager.GetSortedSchedule();

            Console.WriteLine();
            if (sessions.Count == 0)
            {
                Console.WriteLine("Сеансов пока нет. Добавьте первый сеанс!");
                return;
            }

            Console.WriteLine("Расписание (по времени начала):");
            foreach (Session session in sessions)
            {
                Console.WriteLine(sessionManager.GetDisplayString(session));
            }
        }

        static void AddSession(SessionManager sessionManager, MovieManager movieManager, HallManager hallManager)
        {
            Console.WriteLine();
            Console.WriteLine("--- Добавление сеанса ---");

            // Выбор фильма: список на экран, номер проверяем до тех пор,
            // пока пользователь не введёт номер существующего фильма
            List<Movie> movies = movieManager.GetAll();
            if (movies.Count == 0)
            {
                Console.WriteLine("Сначала добавьте хотя бы один фильм (раздел «Фильмы»).");
                return;
            }
            Console.WriteLine("Доступные фильмы:");
            foreach (Movie movie in movies)
            {
                Console.WriteLine(movie);
            }

            Movie? selectedMovie = null;
            while (selectedMovie == null)
            {
                int movieId = InputHelper.ReadInt("Номер фильма: ", 1, 999999);
                selectedMovie = movieManager.GetById(movieId);
                if (selectedMovie == null)
                {
                    Console.WriteLine("Фильма с таким номером нет. Попробуйте ещё раз.");
                }
            }

            // Выбор зала — так же, с проверкой
            List<Hall> halls = hallManager.GetAll();
            if (halls.Count == 0)
            {
                Console.WriteLine("Сначала добавьте хотя бы один зал (раздел «Залы»).");
                return;
            }
            Console.WriteLine("Доступные залы:");
            foreach (Hall hall in halls)
            {
                Console.WriteLine(hall);
            }

            Hall? selectedHall = null;
            while (selectedHall == null)
            {
                int hallId = InputHelper.ReadInt("Номер зала: ", 1, 999999);
                selectedHall = hallManager.GetById(hallId);
                if (selectedHall == null)
                {
                    Console.WriteLine("Зала с таким номером нет. Попробуйте ещё раз.");
                }
            }

            // Выбор вида сеанса — здесь рождается полиморфизм:
            // в переменной типа Session окажется StandardSession или NightSession
            Console.WriteLine("Вид сеанса:");
            Console.WriteLine("1. Обычный (цена как задана)");
            Console.WriteLine("2. Ночной (на 20% дешевле)");
            int typeChoice = InputHelper.ReadInt("Выберите вид: ", 1, 2);

            DateTime startTime = InputHelper.ReadDateTime("Дата и время сеанса (например, 25.12.2026 18:30): ");
            decimal basePrice = InputHelper.ReadDecimal("Базовая цена билета (руб.): ", 1);

            Session session;
            if (typeChoice == 1)
            {
                session = new StandardSession();
            }
            else
            {
                session = new NightSession();
            }

            session.MovieId = selectedMovie.Id;
            session.HallId = selectedHall.Id;
            session.StartTime = startTime;
            session.BasePrice = basePrice;

            sessionManager.Add(session);

            Console.WriteLine("Сеанс добавлен:");
            Console.WriteLine(sessionManager.GetDisplayString(session));
        }

        static void FindSessionsByMovie(SessionManager sessionManager, MovieManager movieManager)
        {
            Console.WriteLine();
            List<Movie> movies = movieManager.GetAll();
            if (movies.Count == 0)
            {
                Console.WriteLine("Фильмов пока нет.");
                return;
            }
            Console.WriteLine("По какому фильму искать сеансы?");
            foreach (Movie movie in movies)
            {
                Console.WriteLine(movie);
            }

            Movie? selectedMovie = null;
            while (selectedMovie == null)
            {
                int movieId = InputHelper.ReadInt("Номер фильма: ", 1, 999999);
                selectedMovie = movieManager.GetById(movieId);
                if (selectedMovie == null)
                {
                    Console.WriteLine("Фильма с таким номером нет. Попробуйте ещё раз.");
                }
            }

            List<Session> sessions = sessionManager.SortByTime(sessionManager.GetByMovie(selectedMovie.Id));

            Console.WriteLine();
            if (sessions.Count == 0)
            {
                Console.WriteLine($"У фильма «{selectedMovie.Title}» сеансов пока нет.");
                return;
            }
            Console.WriteLine($"Сеансы фильма «{selectedMovie.Title}»:");
            foreach (Session session in sessions)
            {
                Console.WriteLine(sessionManager.GetDisplayString(session));
            }
        }

        static void ShowSeatMap(SessionManager sessionManager, HallManager hallManager, TicketManager ticketManager)
        {
            List<Session> sessions = sessionManager.GetSortedSchedule();
            Console.WriteLine();
            if (sessions.Count == 0)
            {
                Console.WriteLine("Сеансов пока нет — схема недоступна.");
                return;
            }

            Console.WriteLine("Для какого сеанса показать схему мест?");
            foreach (Session session in sessions)
            {
                Console.WriteLine(sessionManager.GetDisplayString(session));
            }

            Session? selectedSession = null;
            while (selectedSession == null)
            {
                int sessionId = InputHelper.ReadInt("Номер сеанса: ", 1, 999999);
                selectedSession = sessionManager.GetById(sessionId);
                if (selectedSession == null)
                {
                    Console.WriteLine("Сеанса с таким номером нет. Попробуйте ещё раз.");
                }
            }

            Hall? hall = hallManager.GetById(selectedSession.HallId);
            if (hall == null)
            {
                Console.WriteLine("Ошибка данных: зал этого сеанса не найден.");
                return;
            }

            ticketManager.RenderSeatMap(selectedSession, hall);
        }

        static void TicketsMenu(TicketManager ticketManager, SessionManager sessionManager, HallManager hallManager)
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("--- Билеты ---");
                Console.WriteLine("1. Купить билет");
                Console.WriteLine("2. Забронировать билет");
                Console.WriteLine("3. Выкупить бронь");
                Console.WriteLine("4. Показать все билеты");
                Console.WriteLine("5. Проданные билеты (выручка)");
                Console.WriteLine("0. Назад");
                int choice = InputHelper.ReadInt("Выберите действие: ", 0, 5);

                if (choice == 0)
                {
                    return;
                }
                else if (choice == 1)
                {
                    IssueTicket(ticketManager, sessionManager, hallManager, TicketStatus.Sold);
                }
                else if (choice == 2)
                {
                    IssueTicket(ticketManager, sessionManager, hallManager, TicketStatus.Booked);
                }
                else if (choice == 3)
                {
                    ConfirmBooking(ticketManager);
                }
                else if (choice == 4)
                {
                    ShowAllTickets(ticketManager);
                }
                else if (choice == 5)
                {
                    ShowSoldTickets(ticketManager);
                }
            }
        }

        // Общая процедура продажи и брони: различается только итоговый статус билета.
        static void IssueTicket(TicketManager ticketManager, SessionManager sessionManager, HallManager hallManager, TicketStatus status)
        {
            Console.WriteLine();
            if (status == TicketStatus.Sold)
            {
                Console.WriteLine("--- Продажа билета ---");
            }
            else
            {
                Console.WriteLine("--- Бронирование билета ---");
            }

            // Выбор сеанса из расписания
            List<Session> sessions = sessionManager.GetSortedSchedule();
            if (sessions.Count == 0)
            {
                Console.WriteLine("Сеансов пока нет — сначала создайте сеанс (раздел «Сеансы»).");
                return;
            }
            Console.WriteLine("На какой сеанс билет?");
            foreach (Session session in sessions)
            {
                Console.WriteLine(sessionManager.GetDisplayString(session));
            }

            Session? selectedSession = null;
            while (selectedSession == null)
            {
                int sessionId = InputHelper.ReadInt("Номер сеанса: ", 1, 999999);
                selectedSession = sessionManager.GetById(sessionId);
                if (selectedSession == null)
                {
                    Console.WriteLine("Сеанса с таким номером нет. Попробуйте ещё раз.");
                }
            }

            // Нужен зал, чтобы знать границы рядов и мест
            Hall? hall = hallManager.GetById(selectedSession.HallId);
            if (hall == null)
            {
                Console.WriteLine("Ошибка данных: зал этого сеанса не найден.");
                return;
            }

            // Показываем схему мест перед выбором
            ticketManager.RenderSeatMap(selectedSession, hall);

            int row = InputHelper.ReadInt("Ряд (от 1 до " + hall.Rows + "): ", 1, hall.Rows);
            int seat = InputHelper.ReadInt("Место (от 1 до " + hall.SeatsPerRow + "): ", 1, hall.SeatsPerRow);

            // Проверка занятости
            if (ticketManager.IsSeatTaken(selectedSession.Id, row, seat))
            {
                Console.WriteLine("Это место уже занято! Выберите другое.");
                return;
            }

            string buyerName = InputHelper.ReadNonEmptyString("Имя покупателя: ");

            // Расчёт стоимости: цену берём у сеанса,
            // ночной сеанс сам даёт скидку 20% (полиморфизм GetTicketPrice).
            decimal price = selectedSession.GetTicketPrice();

            Ticket? ticket = ticketManager.Add(selectedSession.Id, row, seat, price, status, buyerName);
            if (ticket == null)
            {
                Console.WriteLine("Место только что занято. Билет не выдан.");
                return;
            }

            if (ticket.Status == TicketStatus.Sold)
            {
                Console.WriteLine("Билет продан!");
            }
            else
            {
                Console.WriteLine("Бронь оформлена!");
            }
            Console.WriteLine(ticket);
        }

        static void ConfirmBooking(TicketManager ticketManager)
        {
            Console.WriteLine();
            Console.WriteLine("--- Выкуп брони ---");

            // Показываем только активные брони
            List<Ticket> bookings = new List<Ticket>();
            foreach (Ticket ticket in ticketManager.GetAll())
            {
                if (ticket.Status == TicketStatus.Booked)
                {
                    bookings.Add(ticket);
                }
            }

            if (bookings.Count == 0)
            {
                Console.WriteLine("Активных броней нет.");
                return;
            }

            Console.WriteLine("Активные брони:");
            foreach (Ticket booking in bookings)
            {
                Console.WriteLine(booking);
            }

            int ticketId = InputHelper.ReadInt("Номер брони: ", 1, 999999);
            Ticket? confirmed = ticketManager.ConfirmBooking(ticketId);
            if (confirmed == null)
            {
                Console.WriteLine("Брони с таким номером нет (или она уже выкуплена).");
                return;
            }

            Console.WriteLine("Бронь выкуплена:");
            Console.WriteLine(confirmed);
        }

        static void ShowAllTickets(TicketManager ticketManager)
        {
            List<Ticket> tickets = ticketManager.GetAll();

            Console.WriteLine();
            if (tickets.Count == 0)
            {
                Console.WriteLine("Билетов пока нет.");
                return;
            }

            Console.WriteLine("Все билеты:");
            foreach (Ticket ticket in tickets)
            {
                Console.WriteLine(ticket);
            }
            Console.WriteLine("Всего билетов: " + tickets.Count);
        }

        static void ShowSoldTickets(TicketManager ticketManager)
        {
            // Собираем только проданные билеты (брони не считаются)
            List<Ticket> sold = new List<Ticket>();
            foreach (Ticket ticket in ticketManager.GetAll())
            {
                if (ticket.Status == TicketStatus.Sold)
                {
                    sold.Add(ticket);
                }
            }

            Console.WriteLine();
            if (sold.Count == 0)
            {
                Console.WriteLine("Проданных билетов пока нет.");
                return;
            }

            Console.WriteLine("Проданные билеты:");
            foreach (Ticket ticket in sold)
            {
                Console.WriteLine(ticket);
            }

            // Суммарная выручка по проданным билетам
            decimal total = 0;
            foreach (Ticket ticket in sold)
            {
                total = total + ticket.Price;
            }

            Console.WriteLine("Всего продано билетов: " + sold.Count);
            Console.WriteLine("Общая выручка: " + total.ToString("0.##") + " руб.");
        }
    }
}