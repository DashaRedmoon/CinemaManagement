using System.Collections.Generic;
using CinemaManagement.Models;

namespace CinemaManagement.Storage
{
    /// <summary>
    /// Все данные программы в одном контейнере — то, что целиком
    /// сохраняется в JSON и целиком загружается обратно.
    /// </summary>
    public class AppData
    {
        public List<Movie> Movies { get; set; }
        public List<Hall> Halls { get; set; }
        public List<Session> Sessions { get; set; }
        public List<Ticket> Tickets { get; set; }

        public AppData()
        {
            Movies = new List<Movie>();
            Halls = new List<Hall>();
            Sessions = new List<Session>();
            Tickets = new List<Ticket>();
        }
    }
}