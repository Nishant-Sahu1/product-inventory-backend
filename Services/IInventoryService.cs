using ProductInventory.Api.Dtos;

namespace ProductInventory.Api.Services
{
    public interface IInventoryService
    {
        Task AdjustInventoryAsync(int productId, int quantityChange, string reason, string performedBy);
        Task<int> GetQuantityAsync(int productId);
        Task AuditInventoryAsync(int productId, int newQuantity, string reason, string performedBy);
        Task<ProductInventoryLevelDto[]> LowInventoryAsync(int threshold);
    }

    public record ProductInventoryLevelDto(int ProductId, string Sku, string Name, int Quantity);
}
