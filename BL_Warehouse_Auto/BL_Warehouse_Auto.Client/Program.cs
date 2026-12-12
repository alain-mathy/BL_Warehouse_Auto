using BL_Warehouse_Auto.Client.Security;
using BL_Warehouse_Auto.Client.Services;
using BL_Warehouse_Auto.Shared.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddSingleton<AuthenticationStateProvider, PersistentClientAuthenticationStateProvider>();

builder.Services.AddScoped<IAuthService, ClientAuthService>();
builder.Services.AddScoped<ToastService>();
builder.Services.AddScoped<IAddressService, ClientAddressService>();
builder.Services.AddScoped<IUserService, ClientUserService>();
builder.Services.AddScoped<ILocationService, ClientLocationService>();
builder.Services.AddScoped<IProductService, ClientProductService>();
builder.Services.AddScoped<IStockService, ClientStockService>();
builder.Services.AddScoped<ITransferService, ClientTransferService>();
builder.Services.AddScoped<IDashboardService, ClientDashboardService>();

await builder.Build().RunAsync();
