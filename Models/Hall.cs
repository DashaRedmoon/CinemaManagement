namespace CinemaManagement.Models
{
    /// <summary>
    /// Кинозал: название, число рядов и мест в каждом ряду.
    /// </summary>
    public class Hall
    {
        private int _id;
        private string _name = "";
        private int _rows;
        private int _seatsPerRow;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int Rows
        {
            get { return _rows; }
            set { _rows = value; }
        }

        public int SeatsPerRow
        {
            get { return _seatsPerRow; }
            set { _seatsPerRow = value; }
        }

        /// <summary>
        /// Общее количество мест в зале (вычисляемое свойство).
        /// </summary>
        public int TotalSeats
        {
            get { return _rows * _seatsPerRow; }
        }

        public override string ToString()
        {
            return $"{Id}. {Name}: {_rows} рядов по {_seatsPerRow} мест (всего {TotalSeats})";
        }
    }
}