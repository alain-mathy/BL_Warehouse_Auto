using BL_Warehouse_Auto.Shared.DTOs.Users;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace BL_Warehouse_Auto.Client.Security
{
    public sealed class PersistentClientAuthenticationStateProvider : AuthenticationStateProvider
    {
        private static readonly Task<AuthenticationState> UnauthenticatedTask =
            Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));

        private readonly Task<AuthenticationState> _authenticationStateTask = UnauthenticatedTask;

        public PersistentClientAuthenticationStateProvider(PersistentComponentState state)
        {
            if (!state.TryTakeFromJson<UserSessionDto>(UserSessionDto.PersistenceKey, out var session) || session is null)
            {
                return;
            }

            var displayName = !string.IsNullOrWhiteSpace(session.FullName)
                ? session.FullName
                : session.Email;

            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, session.UserId.ToString()),
            new(ClaimTypes.Name, displayName),
            new(ClaimTypes.Email, session.Email)
        };

            if (!string.IsNullOrWhiteSpace(session.FirstName))
                claims.Add(new Claim(ClaimTypes.GivenName, session.FirstName));

            if (!string.IsNullOrWhiteSpace(session.LastName))
                claims.Add(new Claim(ClaimTypes.Surname, session.LastName));

            if (!string.IsNullOrWhiteSpace(session.Role))
                claims.Add(new Claim(ClaimTypes.Role, session.Role));

            if (session.AssignedLocationId.HasValue)
                claims.Add(new Claim("AssignedLocationId", session.AssignedLocationId.Value.ToString()));

            var identity = new ClaimsIdentity(claims, "CustomCookieAuth", ClaimTypes.Name, ClaimTypes.Role);
            var principal = new ClaimsPrincipal(identity);

            _authenticationStateTask = Task.FromResult(new AuthenticationState(principal));
        }

        public override Task<AuthenticationState> GetAuthenticationStateAsync() => _authenticationStateTask;
    }
}
