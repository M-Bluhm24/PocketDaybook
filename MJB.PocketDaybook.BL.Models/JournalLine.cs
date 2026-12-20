namespace MJB.PocketDaybook.BL.Models
{
    public class JournalLine
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid ItemId { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }

        [DisplayName("Memo")]
        public string Memo { get; set; }
    }
}
