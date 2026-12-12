using BL_Warehouse_Auto.Shared.DTOs.Stock;
using BL_Warehouse_Auto.Shared.Enums;
using BL_Warehouse_Auto.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BL_Warehouse_Auto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StocksController : ControllerBase
    {
        private readonly IStockService _stockService;

        public StocksController(IStockService stockService)
        {
            _stockService = stockService;
        }

        [HttpGet]
        public async Task<ActionResult<List<LocationStockDto>>> GetStockLevels([FromQuery] int? locationId = null, [FromQuery] bool lowStockOnly = false)
        {
            var stocks = await _stockService.GetStockLevelsAsync(locationId, lowStockOnly);
            return Ok(stocks);
        }

        [HttpGet("movements")]
        public async Task<ActionResult<List<StockMovementDto>>> GetMovements(
            [FromQuery] int? locationId = null,
            [FromQuery] int? productId = null,
            [FromQuery] MovementType? type = null)
        {
            var movements = await _stockService.GetMovementsAsync(locationId, productId, type);
            return Ok(movements);
        }

        [HttpPost("movements")]
        public async Task<IActionResult> RecordMovement([FromBody] RecordStockMovementDto dto)
        {
            // Only Admin and WarehouseManager can record SupplierReceipts or Adjustments
            if (dto.Type == MovementType.SupplierReceipt &&
                !User.IsInRole(nameof(RoleType.Admin)) &&
                !User.IsInRole(nameof(RoleType.WarehouseManager)))
            {
                return Forbid();
            }

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var (succeeded, errorMessage) = await _stockService.RecordMovementAsync(dto, userId);
            if (!succeeded) return BadRequest(errorMessage);

            return Ok();
        }

        [HttpPost("supplier-receipts")]
        [Authorize(Roles = $"{nameof(RoleType.Admin)},{nameof(RoleType.WarehouseManager)}")]
        public async Task<IActionResult> RecordSupplierReceiptBatch([FromBody] SupplierReceiptBatchDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized();
            }

            var (succeeded, errorMessage) = await _stockService.RecordSupplierReceiptBatchAsync(dto, userId);
            if (!succeeded) return BadRequest(errorMessage);

            return Ok();
        }

    }
}
