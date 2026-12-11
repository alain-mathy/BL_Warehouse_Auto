using BL_Warehouse_Auto.Shared.DTOs.Location;
using BL_Warehouse_Auto.Shared.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.Interfaces
{
    public interface IUserService
    {
        Task<List<UserListDto>> GetAllUsersAsync();
        Task<UpdateUserDto?> GetUserForEditAsync(int id);
        Task<List<LocationLookupDto>> GetActiveLocationsLookupAsync();
        Task<(bool Succeeded, string? ErrorMessage)> UpdateUserAsync(UpdateUserDto dto);
        Task<(bool Succeeded, string? ErrorMessage)> DeleteUserAsync(int id, int currentAdminUserId);
    }
}
