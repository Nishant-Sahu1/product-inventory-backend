namespace ProductInventory.Api.Models
{
    public class Inventory
    {
        public int InventoryId { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public int Quantity { get; set; }
        public string WarehouseLocation { get; set; } = string.Empty;
    }
}
