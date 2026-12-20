namespace MJB.PocketDaybook.BL.Models
{
    public class Goal
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Guid? AccountId { get; set; }
        public Guid? MerchantId { get; set; }

        [DisplayName("Goal Name")]
        public string Name { get; set; } = string.Empty;

        [DisplayName("Goal Description")]
        public string Description { get; set; } = string.Empty;

        [DisplayName("Goal Target Amount")]
        public decimal TargetAmount { get; set; }

        [DisplayName("Goal Current Amount")]
        public decimal CurrentAmount { get; set; }

        [DisplayName("Goal Target Date")]
        public DateTime TargetDate { get; set; }
    }
}
