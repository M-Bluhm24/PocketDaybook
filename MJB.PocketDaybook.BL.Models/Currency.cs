namespace MJB.PocketDaybook.BL.Models
{
    public class Currency
    {
        public Guid Id { get; set; }

        [DisplayName("Currency Name")]
        public string Name { get; set; }

        [DisplayName("Currency Code")]
        public string Code { get; set; }

        [DisplayName("Currency Symbol")]
        public string Symbol { get; set; }
        public int DecimalPlaces { get; set; }  
    }
}
