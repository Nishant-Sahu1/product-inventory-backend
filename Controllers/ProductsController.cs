using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductInventory.Api.Dtos;
using ProductInventory.Api.Services;

namespace ProductInventory.Api.Controllers
{
    [ApiController]
    [Route("api/v1/products")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _svc;
        public ProductsController(IProductService svc) { _svc = svc; }

        [HttpGet]
        [Authorize(Policy = "UserOrAdmin")]
        public async Task<IActionResult> List([FromQuery] string? category)
        {
            var list = await _svc.ListAsync(category);
            return Ok(list);
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "UserOrAdmin")]
        public async Task<IActionResult> Get(int id)
        {
            var p = await _svc.GetAsync(id);
            if (p == null) return NotFound();
            return Ok(p);
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create([FromBody] ProductCreateDto dto)
        {
            try
            {
                var p = await _svc.CreateAsync(dto);
                return CreatedAtAction(nameof(Get), new { id = p.ProductId }, p);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpPut]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update([FromBody] ProductUpdateDto dto)
        {
            try
            {
                var p = await _svc.UpdateAsync(dto);
                return Ok(p);
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpPost("bulk-adjust-price")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> BulkAdjustPrice([FromQuery] bool isPercentage, [FromQuery] decimal amount, [FromBody] int[] productIds)
        {
            try
            {
                var ok = await _svc.BulkAdjustPriceAsync(productIds, amount, isPercentage);
                return Ok(new { success = ok });
            }
            catch (Exception ex) { return BadRequest(new { error = ex.Message }); }
        }
    }
}
