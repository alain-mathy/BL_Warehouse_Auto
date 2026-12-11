using BL_Warehouse_Auto.Shared.DTOs.Users;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;
using Microsoft.AspNetCore.Components.Web;
using System.Security.Claims;

namespace BL_Warehouse_Auto.Security
{
    public sealed class PersistingServerAuthenticationStateProvider : ServerAuthenticationStateProvider, IDisposable
    {
        private readonly PersistentComponentState _state;
        private readonly PersistingComponentStateSubscription _subscription;
        private Task<AuthenticationState>? _authenticationStateTask;

        public PersistingServerAuthenticationStateProvider(PersistentComponentState state)
        {
            _state = state;
            AuthenticationStateChanged += OnAuthenticationStateChanged;
            _subscription = _state.RegisterOnPersisting(OnPersistingAsync, RenderMode.InteractiveAuto);
        }

        private void OnAuthenticationStateChanged(Task<AuthenticationState> task)
        {
            _authenticationStateTask = task;
        }

        private async Task OnPersistingAsync()
        {
            if (_authenticationStateTask is null)
            {
                return;
            }

            var authenticationState = await _authenticationStateTask;
            var principal = authenticationState.User;

            if (principal.Identity?.IsAuthenticated == true)
            {
                var userIdRaw = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var email = principal.FindFirst(ClaimTypes.Email)?.Value;
                var firstName = principal.FindFirst(ClaimTypes.GivenName)?.Value ?? string.Empty;
                var lastName = principal.FindFirst(ClaimTypes.Surname)?.Value ?? string.Empty;
                var role = principal.FindFirst(ClaimTypes.Role)?.Value ?? string.Empty;
                var locationIdRaw = principal.FindFirst("AssignedLocationId")?.Value;

                if (int.TryParse(userIdRaw, out var userId) && !string.IsNullOrWhiteSpace(email))
                {
                    int? assignedLocationId = int.TryParse(locationIdRaw, out var locId) ? locId : null;

                    var sessionDto = new UserSessionDto(
                        userId,
                        email,
                        firstName,
                        lastName,
                        role,
                        assignedLocationId);

                    _state.PersistAsJson(UserSessionDto.PersistenceKey, sessionDto);
                }
            }
        }

        public void Dispose()
        {
            _subscription.Dispose();
            AuthenticationStateChanged -= OnAuthenticationStateChanged;
        }
    }
}
