namespace MJB.PocketDaybook.BL.Models
{
    public class Budget
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        [DisplayName("Budget Name")]
        public string Name { get; set; } = string.Empty;

        [DisplayName("Budget Description")]
        public string Description { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }   
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        [DisplayName("Is Active")]
        public bool IsActive { get; set; }
    }
}
