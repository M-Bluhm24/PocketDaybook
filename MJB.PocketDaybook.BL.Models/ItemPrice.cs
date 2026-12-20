namespace MJB.PocketDaybook.BL.Models
{
    public class ItemPrice
    {
        public Guid Id { get; set; }
        public Guid ItemId { get; set; }
        public Guid MerchantId { get; set; }
        public Guid UserId { get; set; }
        public Guid TransactionId { get; set; }
        public decimal Price { get; set; }
        public DateTime PurchaseDate { get; set; }
    }
}
