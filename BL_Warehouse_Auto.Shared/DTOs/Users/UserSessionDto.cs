using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.DTOs.Users
{
    public record UserSessionDto(
    int UserId,
    string Email,
    string FirstName,
    string LastName,
    string Role,
    int? AssignedLocationId)
    {
        public const string PersistenceKey = "AuthenticationStateInfo";
        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
