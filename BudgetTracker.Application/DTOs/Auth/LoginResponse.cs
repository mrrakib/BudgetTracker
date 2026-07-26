namespace BudgetTracker.Application.DTOs.Auth;

public class LoginResponse
{
    public AuthResponse TokenInfo { get; set; } = null!;
    public UserDto User { get; set; } = null!;
}
