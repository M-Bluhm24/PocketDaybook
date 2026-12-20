namespace MJB.PocketDaybook.BL.Models
{
    public class Item
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        [DisplayName("Item Name")]
        public string Name { get; set; } = string.Empty;

        [DisplayName("Item Description")]
        public string Description { get; set; } = string.Empty;

    }
}
