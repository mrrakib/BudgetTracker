using BudgetTracker.Application.DTOs.Auth;
using BudgetTracker.Shared.Models;

namespace BudgetTracker.Application.Services.Interfaces;

public interface IAuthService
{
    Task<CommonResponse<LoginResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
    Task<CommonResponse<LoginResponse>> LoginAsync(LoginRequest request, string? ipAddress = null, CancellationToken cancellationToken = default);
    Task<CommonResponse<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request, string? ipAddress = null, CancellationToken cancellationToken = default);
    Task<CommonResponse<bool>> LogoutAsync(long userId, CancellationToken cancellationToken = default);
    Task<CommonResponse<bool>> ChangePasswordAsync(long userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);
    Task<CommonResponse<string>> ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default);
}
