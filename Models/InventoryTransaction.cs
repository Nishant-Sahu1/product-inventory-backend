namespace ProductInventory.Api.Models
{
    public class InventoryTransaction
    {
        public int InventoryTransactionId { get; set; }
        public int ProductId { get; set; }
        public int QuantityChange { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string PerformedBy { get; set; } = string.Empty;
        public DateTime TimeStamp { get; set; }
    }
}
