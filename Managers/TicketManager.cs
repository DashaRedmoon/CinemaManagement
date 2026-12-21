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

        // Покупка или бронь билета.
        // Возвращает null, если место занято — тогда билет не создаётся.
        public Ticket? Add(int sessionId, int row, int seat, decimal price, TicketStatus status, string buyerName)
        {
            // Последняя линия защиты: даже если интерфейс пропустил занятое место,
            // менеджер сам не даст создать второй билет на одно место.
            if (IsSeatTaken(sessionId, row, seat))
            {
                return null;
            }

            Ticket ticket = new Ticket();
            ticket.Id = GetNextId();
            ticket.SessionId = sessionId;
            ticket.Row = row;
            ticket.Seat = seat;
            ticket.Price = price;
            ticket.Status = status;
            ticket.BuyerName = buyerName;
            ticket.IssuedAt = DateTime.Now;

            _data.Tickets.Add(ticket);
            _storage.Save(_data);

            return ticket;
        }

        // Выкуп брони: находим билет и меняем статус на «продан».
        // Возвращает null, если брони с таким Id нет (или она уже выкуплена).
        public Ticket? ConfirmBooking(int ticketId)
        {
            foreach (Ticket ticket in _data.Tickets)
            {
                if (ticket.Id == ticketId && ticket.Status == TicketStatus.Booked)
                {
                    ticket.Status = TicketStatus.Sold;
                    _storage.Save(_data);
                    return ticket;
                }
            }
            return null;
        }

        // Возвращает максимальный из существующих Id + 1.
        private int GetNextId()
        {
            int maxId = 0;
            foreach (Ticket ticket in _data.Tickets)
            {
                if (ticket.Id > maxId)
                {
                    maxId = ticket.Id;
                }
            }
            return maxId + 1;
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