namespace MJB.PocketDaybook.BL.Models
{
    public class TransactionCategory
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        [DisplayName("Transaction Category Name")]
        public string Name { get; set; }

        [DisplayName("Transaction Category Description")]
        public string Description { get; set; }

    }
}
