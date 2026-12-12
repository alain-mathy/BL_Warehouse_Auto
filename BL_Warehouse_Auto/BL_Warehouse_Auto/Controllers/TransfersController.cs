using BL_Warehouse_Auto.Services;
using BL_Warehouse_Auto.Shared.DTOs.Transfers;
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
    public class TransfersController : ControllerBase
    {
        private readonly ITransferService _transferService;

        public TransfersController(ITransferService transferService)
        {
            _transferService = transferService;
        }

        [HttpGet]
        public async Task<ActionResult<List<TransferOrderListDto>>> GetAll([FromQuery] TransferStatus? status = null)
        {
            var orders = await _transferService.GetAllTransfersAsync(status);
            return Ok(orders);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransferOrderDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId)) return Unauthorized();

            var (succeeded, errorMessage) = await _transferService.CreateTransferAsync(dto, userId);
            if (!succeeded) return BadRequest(errorMessage);

            return Ok();
        }

        [HttpPost("{id:int}/ship")]
        [Authorize(Roles = $"{nameof(RoleType.Admin)},{nameof(RoleType.WarehouseManager)}")]
        public async Task<IActionResult> Ship(int id)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId)) return Unauthorized();

            var (succeeded, errorMessage) = await _transferService.ShipTransferAsync(id, userId);
            if (!succeeded) return BadRequest(errorMessage);

            return Ok();
        }

        [HttpPost("{id:int}/receive")]
        public async Task<IActionResult> Receive(int id)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var userId)) return Unauthorized();

            var (succeeded, errorMessage) = await _transferService.ReceiveTransferAsync(id, userId);
            if (!succeeded) return BadRequest(errorMessage);

            return Ok();
        }

        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var (succeeded, errorMessage) = await _transferService.CancelTransferAsync(id);
            if (!succeeded) return BadRequest(errorMessage);

            return Ok();
        }

        [HttpGet("{id:int}/pdf")]
        public async Task<IActionResult> DownloadPdf(int id)
        {
            var order = await _transferService.GetTransferByIdAsync(id);
            if (order is null) return NotFound();

            var pdfBytes = TransferPdfGenerator.GenerateTransferSlip(order);
            return File(pdfBytes, "application/pdf", $"{order.OrderNumber}.pdf");
        }
    }
}