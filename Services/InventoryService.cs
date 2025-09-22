using Microsoft.EntityFrameworkCore;
using ProductInventory.Api.Data;
using ProductInventory.Api.Models;

namespace ProductInventory.Api.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly AppDbContext _db;
        public InventoryService(AppDbContext db) { _db = db; }

        public async Task AdjustInventoryAsync(int productId, int quantityChange, string reason, string performedBy)
        {
            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                var inv = await _db.Inventories.SingleOrDefaultAsync(i => i.ProductId == productId);
                if (inv == null)
                {
                    inv = new Inventory { ProductId = productId, Quantity = 0, WarehouseLocation = "Default" };
                    _db.Inventories.Add(inv);
                }

                inv.Quantity += quantityChange;
                _db.InventoryTransactions.Add(new InventoryTransaction
                {
                    ProductId = productId,
                    QuantityChange = quantityChange,
                    Reason = reason,
                    PerformedBy = performedBy,
                    TimeStamp = DateTime.UtcNow
                });

                await _db.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<int> GetQuantityAsync(int productId)
        {
            var inv = await _db.Inventories.SingleOrDefaultAsync(i => i.ProductId == productId);
            return inv?.Quantity ?? 0;
        }

        public async Task AuditInventoryAsync(int productId, int newQuantity, string reason, string performedBy)
        {
            // Only admins should call this (enforced at controller level)
            using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                var inv = await _db.Inventories.SingleOrDefaultAsync(i => i.ProductId == productId);
                if (inv == null)
                {
                    inv = new Inventory { ProductId = productId, Quantity = newQuantity, WarehouseLocation = "Default" };
                    _db.Inventories.Add(inv);
                    _db.InventoryTransactions.Add(new InventoryTransaction
                    {
                        ProductId = productId,
                        QuantityChange = newQuantity,
                        Reason = "Audit - " + reason,
                        PerformedBy = performedBy,
                        TimeStamp = DateTime.UtcNow
                    });
                }
                else
                {
                    var delta = newQuantity - inv.Quantity;
                    inv.Quantity = newQuantity;
                    _db.InventoryTransactions.Add(new InventoryTransaction
                    {
                        ProductId = productId,
                        QuantityChange = delta,
                        Reason = "Audit - " + reason,
                        PerformedBy = performedBy,
                        TimeStamp = DateTime.UtcNow
                    });
                }
                await _db.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<ProductInventoryLevelDto[]> LowInventoryAsync(int threshold)
        {
            var q = await _db.Inventories.Include(i => i.Product)
                .Where(i => i.Quantity <= threshold)
                .Select(i => new ProductInventoryLevelDto(i.ProductId, i.Product!.Sku, i.Product.Name, i.Quantity))
                .ToArrayAsync();
            return q;
        }
    }
}
