namespace ProductInventory.Api.Dtos
{
    public record ProductCreateDto(string Name, string? Description, string Sku, decimal Price, int[] CategoryIds);
    public record ProductUpdateDto(int ProductId, string Name, string? Description, string Sku, decimal Price, int[] CategoryIds);
    public record ProductListDto(int ProductId, string Name, string Sku, decimal Price, string[] Categories);
}
