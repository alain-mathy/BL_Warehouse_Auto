using BL_Warehouse_Auto.Data;
using BL_Warehouse_Auto.Entities;
using BL_Warehouse_Auto.Shared.DTOs.Location;
using BL_Warehouse_Auto.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Warehouse_Auto.Services
{
    public class ServerLocationService : ILocationService
    {
        private readonly AppDbContext _context;

        public ServerLocationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<LocationDto>> GetAllLocationsAsync()
        {
            return await _context.Locations
                .AsNoTracking()
                .OrderBy(l => l.Type)
                .ThenBy(l => l.Name)
                .Select(l => new LocationDto
                {
                    Id = l.Id,
                    Code = l.Code,
                    Name = l.Name,
                    Type = l.Type,
                    Address = l.Address,
                    City = l.City,
                    IsActive = l.IsActive
                })
                .ToListAsync();
        }

        public async Task<LocationDto?> GetLocationByIdAsync(int id)
        {
            var location = await _context.Locations
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == id);

            if (location is null) return null;

            return new LocationDto
            {
                Id = location.Id,
                Code = location.Code,
                Name = location.Name,
                Type = location.Type,
                Address = location.Address,
                City = location.City,
                IsActive = location.IsActive
            };
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> CreateLocationAsync(LocationDto dto)
        {
            var normalizedCode = dto.Code.Trim().ToUpperInvariant();

            var codeExists = await _context.Locations
                .AnyAsync(l => l.Code.ToUpper() == normalizedCode);

            if (codeExists)
            {
                return (false, $"Location code '{normalizedCode}' is already in use.");
            }

            var entity = new Location
            {
                Code = normalizedCode,
                Name = dto.Name.Trim(),
                Type = dto.Type,
                Address = dto.Address?.Trim(),
                City = dto.City?.Trim(),
                IsActive = dto.IsActive
            };

            _context.Locations.Add(entity);
            await _context.SaveChangesAsync();

            return (true, null);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> UpdateLocationAsync(LocationDto dto)
        {
            var entity = await _context.Locations.FirstOrDefaultAsync(l => l.Id == dto.Id);
            if (entity is null)
            {
                return (false, "Location not found.");
            }

            var normalizedCode = dto.Code.Trim().ToUpperInvariant();

            var codeTaken = await _context.Locations
                .AnyAsync(l => l.Id != dto.Id && l.Code.ToUpper() == normalizedCode);

            if (codeTaken)
            {
                return (false, $"Another location already uses code '{normalizedCode}'.");
            }

            entity.Code = normalizedCode;
            entity.Name = dto.Name.Trim();
            entity.Type = dto.Type;
            entity.Address = dto.Address?.Trim();
            entity.City = dto.City?.Trim();
            entity.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Succeeded, string? ErrorMessage)> ToggleLocationStatusAsync(int id)
        {
            var entity = await _context.Locations.FirstOrDefaultAsync(l => l.Id == id);
            if (entity is null)
            {
                return (false, "Location not found.");
            }

            if (entity.IsActive)
            {
                var hasStock = await _context.LocationStocks
                    .AnyAsync(ls => ls.LocationId == id && ls.QuantityOnHand > 0);

                if (hasStock)
                {
                    return (false, "Cannot deactivate a location that still holds stock on hand.");
                }
            }

            entity.IsActive = !entity.IsActive;
            await _context.SaveChangesAsync();
            return (true, null);
        }
    }
}
