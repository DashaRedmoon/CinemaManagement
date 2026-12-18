namespace CinemaManagement.Models
{
    /// <summary>
    /// Фильм: название, жанр, описание и длительность.
    /// </summary>
    public class Movie
    {
        private int _id;
        private string _title = "";
        private string _genre = "";
        private string _description = "";
        private int _durationMinutes;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        public string Genre
        {
            get { return _genre; }
            set { _genre = value; }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public int DurationMinutes
        {
            get { return _durationMinutes; }
            set { _durationMinutes = value; }
        }

        public override string ToString()
        {
            return $"{Id}. {Title} ({Genre}, {DurationMinutes} мин)";
        }
    }
}