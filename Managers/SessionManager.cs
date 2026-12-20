using System;
using System.Collections.Generic;
using CinemaManagement.Models;
using CinemaManagement.Storage;

namespace CinemaManagement.Managers
{
    // Управляет сеансами: расписание, поиск, добавление.
    public class SessionManager
    {
        private readonly AppData _data;
        private readonly DataStorage _storage;

        public SessionManager(AppData data, DataStorage storage)
        {
            _data = data;
            _storage = storage;
        }

        // Возвращает все сеансы.
        public List<Session> GetAll()
        {
            return _data.Sessions;
        }

        // Ищет сеанс по Id. Если не найден — возвращает null.
        public Session GetById(int id)
        {
            foreach (Session session in _data.Sessions)
            {
                if (session.Id == id)
                {
                    return session;
                }
            }
            return null;
        }

        // Фильтр: сеансы конкретного фильма (поиск по фильму).
        public List<Session> GetByMovie(int movieId)
        {
            List<Session> result = new List<Session>();
            foreach (Session session in _data.Sessions)
            {
                if (session.MovieId == movieId)
                {
                    result.Add(session);
                }
            }
            return result;
        }

        // Добавляет готовый сеанс (обычный или ночной) и сохраняет данные.
        public Session Add(Session session)
        {
            session.Id = GetNextId();
            _data.Sessions.Add(session);
            _storage.Save(_data);
            return session;
        }

        // Сортировка списка сеансов по времени начала (по возрастанию).
        // Сортировка выбором: каждый раз находим самый ранний сеанс
        // из оставшихся и ставим его на текущее место.
        public List<Session> SortByTime(List<Session> source)
        {
            List<Session> sorted = new List<Session>(source);

            for (int i = 0; i < sorted.Count - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < sorted.Count; j++)
                {
                    if (sorted[j].StartTime < sorted[minIndex].StartTime)
                    {
                        minIndex = j;
                    }
                }
                // Меняем местами текущий и найденный самый ранний
                Session tmp = sorted[i];
                sorted[i] = sorted[minIndex];
                sorted[minIndex] = tmp;
            }
            return sorted;
        }

        // Расписание целиком, отсортированное по времени.
        public List<Session> GetSortedSchedule()
        {
            return SortByTime(_data.Sessions);
        }

        // Красивая строка про сеанс: вместо "фильм #1, зал #1"
        // подставляем настоящее название фильма и название зала.
        public string GetDisplayString(Session session)
        {
            string movieTitle = "неизвестный фильм";
            string hallName = "неизвестный зал";

            foreach (Movie movie in _data.Movies)
            {
                if (movie.Id == session.MovieId)
                {
                    movieTitle = movie.Title;
                    break;
                }
            }
            foreach (Hall hall in _data.Halls)
            {
                if (hall.Id == session.HallId)
                {
                    hallName = hall.Name;
                    break;
                }
            }

            return $"{session.Id}. [{session.TypeName}] «{movieTitle}», {hallName}, "
                + $"{session.StartTime:dd.MM.yyyy HH:mm}, цена {session.GetTicketPrice():0.##} руб.";
        }

        private int GetNextId()
        {
            int maxId = 0;
            foreach (Session session in _data.Sessions)
            {
                if (session.Id > maxId)
                {
                    maxId = session.Id;
                }
            }
            return maxId + 1;
        }
    }
}