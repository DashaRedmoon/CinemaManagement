using System.Text.Json.Serialization;

namespace CinemaManagement.Models
{
    /// <summary>
    /// Киносеанс: какой фильм, в каком зале, когда, и базовая цена билета.
    /// Класс абстрактный: напрямую его создавать нельзя,
    /// только конкретные виды сеансов (обычный, ночной) ниже.
    /// </summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(StandardSession), "standard")]
    [JsonDerivedType(typeof(NightSession), "night")]
    public abstract class Session
    {
        private int _id;
        private int _movieId;
        private int _hallId;
        private DateTime _startTime;
        private decimal _basePrice;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public int MovieId
        {
            get { return _movieId; }
            set { _movieId = value; }
        }

        public int HallId
        {
            get { return _hallId; }
            set { _hallId = value; }
        }

        public DateTime StartTime
        {
            get { return _startTime; }
            set { _startTime = value; }
        }

        public decimal BasePrice
        {
            get { return _basePrice; }
            set { _basePrice = value; }
        }

        /// <summary>
        /// Название вида сеанса (для меню и списков).
        /// </summary>
        public abstract string TypeName { get; }

        /// <summary>
        /// Множитель базовой цены: каждый вид сеанса задаёт свой.
        /// </summary>
        public abstract decimal PriceMultiplier { get; }

        /// <summary>
        /// Цена билета на этот сеанс с учётом вида сеанса.
        /// </summary>
        public decimal GetTicketPrice()
        {
            return Math.Round(_basePrice * PriceMultiplier, 2);
        }

        public override string ToString()
        {
            return $"{Id}. [{TypeName}] фильм #{MovieId}, зал #{HallId}, {StartTime:dd.MM.yyyy HH:mm}, цена {GetTicketPrice():0.##} руб.";
        }
    }
}