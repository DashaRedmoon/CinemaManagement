namespace CinemaManagement.Models
{
    /// <summary>
    /// Ночной сеанс: билеты дешевле базовой цены на 20%.
    /// </summary>
    public class NightSession : Session
    {
        public override string TypeName
        {
            get { return "Ночной"; }
        }

        public override decimal PriceMultiplier
        {
            get { return 0.8m; }
        }
    }
}