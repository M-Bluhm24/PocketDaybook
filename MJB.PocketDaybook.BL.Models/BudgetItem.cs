namespace MJB.PocketDaybook.BL.Models
{
    public class BudgetItem
    {
        public Guid Id { get; set; }
        public Guid AccountId { get; set; }
        public Guid BudgetId { get; set; }

        [DisplayName("Budget Item Name")]
        public string Name { get; set; } = string.Empty;

        [DisplayName("Budget Item Description")]
        public string Description { get; set; } = string.Empty;

        [DisplayName("Amount")]
        public decimal Amount { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; } 
    }
}
