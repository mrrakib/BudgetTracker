using System.Security.Claims;
using BudgetTracker.Domain.Entities;

namespace BudgetTracker.Application.Services.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
