namespace MJB.PocketDaybook.BL.Models
{
    public class Merchant
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        [DisplayName("Merchant Name")]
        public string Name { get; set; } = string.Empty;

        [DisplayName("Merchant Description")]
        public string Description { get; set; } = string.Empty;

        [DisplayName("Merchant Website")]
        public string Website { get; set; } = string.Empty;

    }
}
