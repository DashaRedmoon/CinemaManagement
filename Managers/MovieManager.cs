using System;
using System.Collections.Generic;
using CinemaManagement.Models;
using CinemaManagement.Storage;

namespace CinemaManagement.Managers
{
    /// <summary>
    /// Управляет фильмами: показывает список и добавляет новые фильмы.
    /// После каждого изменения все данные сохраняются в JSON.
    /// </summary>
    public class MovieManager
    {
        private readonly AppData _data;
        private readonly DataStorage _storage;

        public MovieManager(AppData data, DataStorage storage)
        {
            _data = data;
            _storage = storage;
        }

        /// <summary>
        /// Весь список фильмов.
        /// </summary>
        public List<Movie> GetAll()
        {
            return _data.Movies;
        }

        /// <summary>
        /// Поиск фильма по номеру. Пригодится для сеансов и билетов.
        /// Если фильма с таким номером нет — вернёт null.
        /// </summary>
        public Movie GetById(int id)
        {
            foreach (Movie movie in _data.Movies)
            {
                if (movie.Id == id)
                {
                    return movie;
                }
            }
            return null;
        }

        /// <summary>
        /// Добавляет новый фильм и сохраняет данные в файл.
        /// </summary>
        public Movie Add(string title, string genre, string description, int durationMinutes)
        {
            var movie = new Movie
            {
                Id = GetNextId(),
                Title = title,
                Genre = genre,
                Description = description,
                DurationMinutes = durationMinutes
            };

            _data.Movies.Add(movie);
            _storage.Save(_data);
            return movie;
        }

        /// <summary>
        /// Следующий номер: на 1 больше самого большого существующего.
        /// Тогда номера не повторяются.
        /// </summary>
        private int GetNextId()
        {
            int maxId = 0;
            foreach (Movie movie in _data.Movies)
            {
                if (movie.Id > maxId)
                {
                    maxId = movie.Id;
                }
            }
            return maxId + 1;
        }
    }
}