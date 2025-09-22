using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductInventory.Api.Services;

namespace ProductInventory.Api.Controllers
{
    [ApiController]
    [Route("api/v1/inventory")]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _svc;
        public InventoryController(IInventoryService svc) { _svc = svc; }

        [HttpPost("adjust")]
        [Authorize(Policy = "UserOrAdmin")]
        public async Task<IActionResult> Adjust([FromQuery] int productId, [FromQuery] int qty, [FromQuery] string reason)
        {
            var user = User.Identity?.Name ?? "anonymous";
            await _svc.AdjustInventoryAsync(productId, qty, reason, user);
            return Ok();
        }

        [HttpGet("{productId}")]
        [Authorize(Policy = "UserOrAdmin")]
        public async Task<IActionResult> GetQty(int productId)
        {
            var q = await _svc.GetQuantityAsync(productId);
            return Ok(new { productId, quantity = q });
        }

        [HttpPost("audit")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Audit([FromQuery] int productId, [FromQuery] int newQuantity, [FromQuery] string reason)
        {
            var user = User.Identity?.Name ?? "anonymous";
            await _svc.AuditInventoryAsync(productId, newQuantity, reason, user);
            return Ok();
        }

        [HttpGet("low")]
        [Authorize(Policy = "UserOrAdmin")]
        public async Task<IActionResult> Low([FromQuery] int threshold = 5)
        {
            var list = await _svc.LowInventoryAsync(threshold);
            return Ok(list);
        }
    }
}
