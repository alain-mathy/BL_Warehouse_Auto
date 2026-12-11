using BL_Warehouse_Auto.Shared.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.DTOs.Auth
{
    public record AuthResultDto(
    bool Succeeded,
    string? ErrorMessage = null,
    UserSessionDto? User = null);
}
