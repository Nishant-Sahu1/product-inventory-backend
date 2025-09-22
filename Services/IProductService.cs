using ProductInventory.Api.Dtos;

namespace ProductInventory.Api.Services
{
    public interface IProductService
    {
        Task<ProductListDto[]> ListAsync(string? categoryFilter = null);
        Task<ProductListDto?> GetAsync(int productId);
        Task<ProductListDto> CreateAsync(ProductCreateDto dto);
        Task<ProductListDto> UpdateAsync(ProductUpdateDto dto);
        Task<bool> BulkAdjustPriceAsync(int[] productIds, decimal amount, bool isPercentage);
    }
}
