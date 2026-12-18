namespace CinemaManagement.Models
{
    /// <summary>
    /// Обычный сеанс: цена билета равна базовой.
    /// </summary>
    public class StandardSession : Session
    {
        public override string TypeName
        {
            get { return "Обычный"; }
        }

        public override decimal PriceMultiplier
        {
            get { return 1.0m; }
        }
    }
} 