using BL_Warehouse_Auto.Shared.DTOs.Location;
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
    public class LocationsController : ControllerBase
    {
        private readonly ILocationService _locationService;

        public LocationsController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        [HttpGet]
        public async Task<ActionResult<List<LocationDto>>> GetAll()
        {
            var locations = await _locationService.GetAllLocationsAsync();
            return Ok(locations);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<LocationDto>> GetById(int id)
        {
            var location = await _locationService.GetLocationByIdAsync(id);
            if (location is null) return NotFound();
            return Ok(location);
        }

        [HttpPost]
        [Authorize(Roles = nameof(RoleType.Admin))]
        public async Task<IActionResult> Create([FromBody] LocationDto dto)
        {
            var (succeeded, errorMessage) = await _locationService.CreateLocationAsync(dto);
            if (!succeeded) return BadRequest(errorMessage);
            return Ok();
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = nameof(RoleType.Admin))]
        public async Task<IActionResult> Update(int id, [FromBody] LocationDto dto)
        {
            if (id != dto.Id) return BadRequest("Location ID mismatch.");

            var (succeeded, errorMessage) = await _locationService.UpdateLocationAsync(dto);
            if (!succeeded) return BadRequest(errorMessage);
            return Ok();
        }

        [HttpPatch("{id:int}/toggle-status")]
        [Authorize(Roles = nameof(RoleType.Admin))]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var (succeeded, errorMessage) = await _locationService.ToggleLocationStatusAsync(id);
            if (!succeeded) return BadRequest(errorMessage);
            return Ok();
        }
    }
}
