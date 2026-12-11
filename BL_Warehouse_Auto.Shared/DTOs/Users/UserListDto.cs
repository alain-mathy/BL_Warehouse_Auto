using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Warehouse_Auto.Shared.DTOs.Users
{
    public class UserListDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public int? AssignedLocationId { get; set; }
        public string? AssignedLocationName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLogin { get; set; }

        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
