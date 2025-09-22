using ProductInventory.Api.Dtos;

namespace ProductInventory.Api.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse?> LoginAsync(LoginRequest request);
        string? ValidateToken(string token);
    }
}
