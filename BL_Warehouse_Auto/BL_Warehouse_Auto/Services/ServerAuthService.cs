using BL_Warehouse_Auto.Data;
using BL_Warehouse_Auto.Entities;
using BL_Warehouse_Auto.Security;
using BL_Warehouse_Auto.Shared.DTOs.Auth;
using BL_Warehouse_Auto.Shared.Enums;
using BL_Warehouse_Auto.Shared.Interfaces;
using BL_Warehouse_Auto.Shared.DTOs.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BL_Warehouse_Auto.Services
{
    public class ServerAuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ServerAuthService(
            AppDbContext context,
            IPasswordHasher passwordHasher,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<AuthResultDto> LoginAsync(LoginRequestDto request)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext is null)
            {
                return new AuthResultDto(false, "HTTP context is unavailable.");
            }

            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);

            if (user is null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                return new AuthResultDto(false, "Invalid email or password.");
            }

            user.LastLogin = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            await SignInUserAsync(httpContext, user, user.Role.Name, request.RememberMe);

            var sessionDto = new UserSessionDto(
                user.Id,
                user.Email,
                user.FirstName,
                user.LastName,
                user.Role.Name,
                user.AssignedLocationId);

            return new AuthResultDto(true, User: sessionDto);
        }


        public async Task<AuthResultDto> RegisterAsync(RegisterRequestDto request)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext is null)
            {
                return new AuthResultDto(false, "HTTP context is unavailable.");
            }

            var normalizedEmail = request.Email.Trim().ToLowerInvariant();

            // Check if email already exists (including soft-deleted users to keep unique index intact)
            var emailExists = await _context.Users
                .IgnoreQueryFilters()
                .AnyAsync(u => u.Email.ToLower() == normalizedEmail);

            if (emailExists)
            {
                return new AuthResultDto(false, "An account with this email already exists.");
            }

            // Security check: Only an authenticated Admin can assign Admin or WarehouseManager roles
            var isCurrentUserAdmin = httpContext.User.IsInRole(nameof(RoleType.Admin));
            var targetRoleName = isCurrentUserAdmin
                ? request.Role.ToString()
                : nameof(RoleType.StoreManager);

            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == targetRoleName);
            if (role is null)
            {
                return new AuthResultDto(false, $"Role '{targetRoleName}' was not found.");
            }

            if (request.AssignedLocationId.HasValue)
            {
                var locationExists = await _context.Locations
                    .AnyAsync(l => l.Id == request.AssignedLocationId.Value && l.IsActive);

                if (!locationExists)
                {
                    return new AuthResultDto(false, "Assigned location does not exist or is inactive.");
                }
            }

            var newUser = new User
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = normalizedEmail,
                PasswordHash = _passwordHasher.HashPassword(request.Password),
                Street = request.Street?.Trim(),
                HouseNumber = request.HouseNumber?.Trim(),
                PostalCode = request.PostalCode?.Trim(),
                City = request.City?.Trim(),
                RoleId = role.Id,
                AssignedLocationId = request.AssignedLocationId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            var sessionDto = new UserSessionDto(
                newUser.Id,
                newUser.Email,
                newUser.FirstName,
                newUser.LastName,
                role.Name,
                newUser.AssignedLocationId);

            // If self-registering (not logged in as Admin), sign the new user in immediately
            if (!isCurrentUserAdmin)
            {
                await SignInUserAsync(httpContext, newUser, role.Name, isPersistent: true);
            }

            return new AuthResultDto(true, User: sessionDto);
        }

        public async Task LogoutAsync()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext is not null)
            {
                await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            }
        }

        // Helper method shared between LoginAsync and RegisterAsync
        private static async Task SignInUserAsync(HttpContext httpContext, User user, string roleName, bool isPersistent)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}".Trim()),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.GivenName, user.FirstName),
                new(ClaimTypes.Surname, user.LastName),
                new(ClaimTypes.Role, roleName)
            };

            if (user.AssignedLocationId.HasValue)
            {
                claims.Add(new Claim("AssignedLocationId", user.AssignedLocationId.Value.ToString()));
            }

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme,
                ClaimTypes.Name,
                ClaimTypes.Role);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = isPersistent,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(12)
            };

            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                authProperties);
        }
                
    }
}  
