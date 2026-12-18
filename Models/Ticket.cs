namespace CinemaManagement.Models
{
    /// <summary>
    /// Статус билета: сначала место бронируют, затем выкупают.
    /// </summary>
    public enum TicketStatus
    {
        Booked,
        Sold
    }

    /// <summary>
    /// Билет: место в зале на конкретный сеанс, цена и статус.
    /// </summary>
    public class Ticket
    {
        private int _id;
        private int _sessionId;
        private int _row;
        private int _seat;
        private decimal _price;
        private TicketStatus _status;
        private string _buyerName = "";
        private DateTime _issuedAt;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public int SessionId
        {
            get { return _sessionId; }
            set { _sessionId = value; }
        }

        public int Row
        {
            get { return _row; }
            set { _row = value; }
        }

        public int Seat
        {
            get { return _seat; }
            set { _seat = value; }
        }

        public decimal Price
        {
            get { return _price; }
            set { _price = value; }
        }

        public TicketStatus Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public string BuyerName
        {
            get { return _buyerName; }
            set { _buyerName = value; }
        }

        public DateTime IssuedAt
        {
            get { return _issuedAt; }
            set { _issuedAt = value; }
        }

        public override string ToString()
        {
            string statusText = _status == TicketStatus.Sold ? "ПРОДАН" : "БРОНЬ";
            return $"{Id}. [{statusText}] сеанс #{SessionId}: ряд {Row}, место {Seat}, цена {Price:0.##} руб., {_buyerName}";
        }
    }
}