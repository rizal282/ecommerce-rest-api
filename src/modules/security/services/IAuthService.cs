using ModularCommerceApi.modules.security.models;

namespace ModularCommerceApi.modules.security.services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task LogoutAsync();
    Task ChangePasswordAsync(ChangePasswordRequest request);
    SecuritySummary GetSummary();
}