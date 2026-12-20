using System;
using System.Collections.Generic;
using CinemaManagement.Models;
using CinemaManagement.Storage;

namespace CinemaManagement.Managers
{
    // Управляет билетами: проверка занятости мест и схема зала.
    public class TicketManager
    {
        private readonly AppData _data;
        private readonly DataStorage _storage;

        public TicketManager(AppData data, DataStorage storage)
        {
            _data = data;
            _storage = storage;
        }

        // Возвращает все билеты.
        public List<Ticket> GetAll()
        {
            return _data.Tickets;
        }

        // Билеты конкретного сеанса.
        public List<Ticket> GetSessionTickets(int sessionId)
        {
            List<Ticket> result = new List<Ticket>();
            foreach (Ticket ticket in _data.Tickets)
            {
                if (ticket.SessionId == sessionId)
                {
                    result.Add(ticket);
                }
            }
            return result;
        }

        // Проверка занятости: место занято, если на него есть билет
        // (бронь или продан) на этот сеанс.
        // Ряд и место храним числами с 1 — как на настоящем билете.
        public bool IsSeatTaken(int sessionId, int row, int seat)
        {
            foreach (Ticket ticket in _data.Tickets)
            {
                if (ticket.SessionId == sessionId
                    && ticket.Row == row
                    && ticket.Seat == seat)
                {
                    return true;
                }
            }
            return false;
        }

        // Рисует схему зала: какие места свободны, какие заняты.
        public void RenderSeatMap(Session session, Hall hall)
        {
            Console.WriteLine();
            Console.WriteLine($"Схема зала «{hall.Name}», сеанс #{session.Id} ({session.TypeName}): "
                + $"{hall.Rows} рядов по {hall.SeatsPerRow} мест");

            // Шапка с номерами мест
            Console.Write("        ");
            for (int s = 1; s <= hall.SeatsPerRow; s++)
            {
                Console.Write($"{s,3} ");
            }
            Console.WriteLine();
            Console.WriteLine("        ========== ЭКРАН ==========");

            for (int r = 1; r <= hall.Rows; r++)
            {
                Console.Write($"Ряд {r,2}: ");
                for (int s = 1; s <= hall.SeatsPerRow; s++)
                {
                    if (IsSeatTaken(session.Id, r, s))
                    {
                        Console.Write("[X] ");
                    }
                    else
                    {
                        Console.Write("[С] ");
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine("Легенда: [С] — свободно, [X] — занято (бронь или продан)");
        }
    }
}