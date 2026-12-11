using BL_Warehouse_Auto.Shared.DTOs.Location;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.Interfaces
{
    public interface ILocationService
    {
        Task<List<LocationDto>> GetAllLocationsAsync();
        Task<LocationDto?> GetLocationByIdAsync(int id);
        Task<(bool Succeeded, string? ErrorMessage)> CreateLocationAsync(LocationDto dto);
        Task<(bool Succeeded, string? ErrorMessage)> UpdateLocationAsync(LocationDto dto);
        Task<(bool Succeeded, string? ErrorMessage)> ToggleLocationStatusAsync(int id);
    }
}
