using BL_Warehouse_Auto.Shared.DTOs.Location;
using BL_Warehouse_Auto.Shared.DTOs.Users;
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
    [Authorize(Roles = nameof(RoleType.Admin))]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<ActionResult<List<UserListDto>>> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UpdateUserDto>> GetById(int id)
        {
            var user = await _userService.GetUserForEditAsync(id);
            if (user is null) return NotFound();
            return Ok(user);
        }

        [HttpGet("locations-lookup")]
        [AllowAnonymous]
        public async Task<ActionResult<List<LocationLookupDto>>> GetLocationsLookup()
        {
            var locations = await _userService.GetActiveLocationsLookupAsync();
            return Ok(locations);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
        {
            if (id != dto.Id) return BadRequest("User ID mismatch.");

            var (succeeded, errorMessage) = await _userService.UpdateUserAsync(dto);
            if (!succeeded) return BadRequest(errorMessage);

            return Ok();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(currentUserIdClaim, out var currentAdminId);

            var (succeeded, errorMessage) = await _userService.DeleteUserAsync(id, currentAdminId);
            if (!succeeded) return BadRequest(errorMessage);

            return Ok();
        }
    }
}
