using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ProductInventory.Api.Data;
using ProductInventory.Api.Dtos;
using ProductInventory.Api.Models;

namespace ProductInventory.Api.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _db;
        private readonly IMemoryCache _cache;
        private readonly MemoryCacheEntryOptions _cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
        };

        public ProductService(AppDbContext db, IMemoryCache cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task<ProductListDto[]> ListAsync(string? categoryFilter = null)
        {
            var cacheKey = $"products_{categoryFilter}";
            if (_cache.TryGetValue(cacheKey, out ProductListDto[]? cached)) return cached!;

            var query = _db.Products.Include(p => p.ProductCategories).ThenInclude(pc => pc.Category).AsQueryable();

            if (!string.IsNullOrEmpty(categoryFilter))
            {
                query = query.Where(p => p.ProductCategories.Any(pc => pc.Category.Name == categoryFilter));
            }

            var list = await query.Select(p => new ProductListDto(
                p.ProductId,
                p.Name,
                p.Sku,
                p.Price,
                p.ProductCategories.Select(pc => pc.Category!.Name).ToArray()
            )).ToArrayAsync();

            _cache.Set(cacheKey, list, _cacheOptions);
            return list;
        }

        public async Task<ProductListDto?> GetAsync(int productId)
        {
            var p = await _db.Products.Include(p => p.ProductCategories).ThenInclude(pc => pc.Category)
                .SingleOrDefaultAsync(x => x.ProductId == productId);
            if (p == null) return null;
            return new ProductListDto(p.ProductId, p.Name, p.Sku, p.Price, p.ProductCategories.Select(pc => pc.Category!.Name).ToArray());
        }

        public async Task<ProductListDto> CreateAsync(ProductCreateDto dto)
        {
            if (await _db.Products.AnyAsync(x => x.Sku == dto.Sku))
                throw new InvalidOperationException("SKU must be unique");

            var p = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Sku = dto.Sku,
                CreatedDate = DateTime.UtcNow
            };
            _db.Products.Add(p);

            if (dto.CategoryIds?.Any() == true)
            {
                foreach (var cid in dto.CategoryIds)
                {
                    _db.ProductCategories.Add(new ProductCategory { Product = p, CategoryId = cid });
                }
            }

            await _db.SaveChangesAsync();
            // Clear caches
            _cache.Remove("products_");
            return new ProductListDto(p.ProductId, p.Name, p.Sku, p.Price, p.ProductCategories.Select(pc => pc.Category!.Name).ToArray());
        }

        public async Task<ProductListDto> UpdateAsync(ProductUpdateDto dto)
        {
            var p = await _db.Products.Include(x => x.ProductCategories).SingleOrDefaultAsync(x => x.ProductId == dto.ProductId);
            if (p == null) throw new KeyNotFoundException("Product not found");

            if (p.Sku != dto.Sku && await _db.Products.AnyAsync(x => x.Sku == dto.Sku))
                throw new InvalidOperationException("SKU must be unique");

            p.Name = dto.Name;
            p.Description = dto.Description;
            p.Price = dto.Price;
            p.Sku = dto.Sku;

            // Update categories
            p.ProductCategories.Clear();
            if (dto.CategoryIds?.Any() == true)
            {
                foreach (var cid in dto.CategoryIds)
                {
                    p.ProductCategories.Add(new ProductCategory { ProductId = p.ProductId, CategoryId = cid });
                }
            }

            await _db.SaveChangesAsync();
            _cache.Remove("products_");
            return new ProductListDto(p.ProductId, p.Name, p.Sku, p.Price, p.ProductCategories.Select(pc => pc.Category!.Name).ToArray());
        }

        public async Task<bool> BulkAdjustPriceAsync(int[] productIds, decimal amount, bool isPercentage)
        {
            var products = await _db.Products.Where(p => productIds.Contains(p.ProductId)).ToListAsync();
            foreach (var p in products)
            {
                decimal newPrice = isPercentage ? p.Price * (1 - amount / 100m) : p.Price - amount;
                if (newPrice < 0) throw new InvalidOperationException($"Resulting price would be negative for SKU {p.Sku}");
                p.Price = Math.Round(newPrice, 2);
            }
            await _db.SaveChangesAsync();
            _cache.Remove("products_");
            return true;
        }
    }
}
