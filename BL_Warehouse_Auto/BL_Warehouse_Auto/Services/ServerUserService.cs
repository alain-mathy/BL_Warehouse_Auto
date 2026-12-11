using BL_Warehouse_Auto.Data;
using BL_Warehouse_Auto.Shared.DTOs.Location;
using BL_Warehouse_Auto.Shared.DTOs.Users;
using BL_Warehouse_Auto.Shared.Enums;
using BL_Warehouse_Auto.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Warehouse_Auto.Services
{
    public class ServerUserService : IUserService
    {
        private readonly AppDbContext _context;

        public ServerUserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserListDto>> GetAllUsersAsync()
        {
            return await _context.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .Include(u => u.AssignedLocation)
                .OrderBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .Select(u => new UserListDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    RoleId = u.RoleId,
                    RoleName = u.Role.Name,
                    AssignedLocationId = u.AssignedLocationId,
                    AssignedLocationName = u.AssignedLocation != null
                        ? $"[{u.AssignedLocation.Code}] {u.AssignedLocation.Name}"
                        : null,
                    CreatedAt = u.CreatedAt,
                    LastLogin = u.LastLogin
                })
                .ToListAsync();
        }

        public async Task<UpdateUserDto?> GetUserForEditAsync(int id)
        {
            var user = await _context.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user is null) return null;

            Enum.TryParse<RoleType>(user.Role.Name, out var roleEnum);

            return new UpdateUserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Street = user.Street,
                HouseNumber = user.HouseNumber,
                PostalCode = user.PostalCode,
                City = user.City,
                Role = roleEnum,
                AssignedLocationId = user.AssignedLocationId
            };
        }

        public async Task<List<LocationLookupDto>> GetActiveLocationsLookupAsync()
        {
            return await _context.Locations
                .AsNoTracking()
                .Where(l => l.IsActive)
                .OrderBy(l => l.Type)
                .ThenBy(l => l.Name)
                .Select(l => new LocationLookupDto
                {
                    Id = l.Id,
                    Code = l.Code,
                    Name = l.Name,
                    Type = l.Type
                })
                .ToListAsync();
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> UpdateUserAsync(UpdateUserDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.Id);
            if (user is null)
            {
                return (false, "User not found.");
            }

            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
            var emailTaken = await _context.Users
                .IgnoreQueryFilters()
                .AnyAsync(u => u.Id != dto.Id && u.Email.ToLower() == normalizedEmail);

            if (emailTaken)
            {
                return (false, "Another account already uses this email address.");
            }

            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == dto.Role.ToString());
            if (role is null)
            {
                return (false, $"Role '{dto.Role}' does not exist.");
            }

            if (dto.AssignedLocationId.HasValue)
            {
                var locationValid = await _context.Locations
                    .AnyAsync(l => l.Id == dto.AssignedLocationId.Value && l.IsActive);

                if (!locationValid)
                {
                    return (false, "Selected location does not exist or is inactive.");
                }
            }

            user.FirstName = dto.FirstName.Trim();
            user.LastName = dto.LastName.Trim();
            user.Email = normalizedEmail;
            user.Street = dto.Street?.Trim();
            user.HouseNumber = dto.HouseNumber?.Trim();
            user.PostalCode = dto.PostalCode?.Trim();
            user.City = dto.City?.Trim();
            user.RoleId = role.Id;
            user.AssignedLocationId = dto.AssignedLocationId;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> DeleteUserAsync(int id, int currentAdminUserId)
        {
            if (id == currentAdminUserId)
            {
                return (false, "You cannot delete your own administrator account.");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user is null)
            {
                return (false, "User not found.");
            }

            user.IsDeleted = true;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return (true, null);
        }
    }
}
