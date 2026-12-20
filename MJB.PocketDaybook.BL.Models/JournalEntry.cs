namespace MJB.PocketDaybook.BL.Models
{
    public class JournalEntry
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid? MerchantId { get; set; }
        public DateTime EntryDate { get; set; }

        [DisplayName("Memo")]
        public string Memo { get; set; } = string.Empty;
    }
}
