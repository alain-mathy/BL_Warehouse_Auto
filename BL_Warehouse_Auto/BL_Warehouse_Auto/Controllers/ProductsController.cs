using BL_Warehouse_Auto.Shared.DTOs.Product;
using BL_Warehouse_Auto.Shared.Enums;
using BL_Warehouse_Auto.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_Warehouse_Auto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ProductDto>>> GetAll([FromQuery] string? search = null)
        {
            var products = await _productService.GetAllProductsAsync(search);
            return Ok(products);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDto>> GetById(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product is null) return NotFound();
            return Ok(product);
        }

        [HttpGet("by-ean/{ean}")]
        public async Task<ActionResult<ProductDto>> GetByEan(string ean)
        {
            var product = await _productService.GetProductByEanAsync(ean);
            if (product is null) return NotFound();
            return Ok(product);
        }

        [HttpPost]
        [Authorize(Roles = $"{nameof(RoleType.Admin)},{nameof(RoleType.WarehouseManager)}")]
        public async Task<IActionResult> Create([FromBody] ProductDto dto)
        {
            var (succeeded, errorMessage) = await _productService.CreateProductAsync(dto);
            if (!succeeded) return BadRequest(errorMessage);
            return Ok();
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = $"{nameof(RoleType.Admin)},{nameof(RoleType.WarehouseManager)}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductDto dto)
        {
            if (id != dto.Id) return BadRequest("Product ID mismatch.");

            var (succeeded, errorMessage) = await _productService.UpdateProductAsync(dto);
            if (!succeeded) return BadRequest(errorMessage);
            return Ok();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = $"{nameof(RoleType.Admin)},{nameof(RoleType.WarehouseManager)}")]
        public async Task<IActionResult> Delete(int id)
        {
            var (succeeded, errorMessage) = await _productService.DeleteProductAsync(id);
            if (!succeeded) return BadRequest(errorMessage);
            return Ok();
        }
    }
}
