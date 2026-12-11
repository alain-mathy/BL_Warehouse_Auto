using BL_Warehouse_Auto.Shared.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResultDto> LoginAsync(LoginRequestDto request);
        Task<AuthResultDto> RegisterAsync(RegisterRequestDto request);
        Task LogoutAsync();
    }
}
