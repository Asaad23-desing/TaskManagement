namespace TaskManagement.Api.DTOs.Auth;

public class TokenDto
{
    public string Token { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public UserDto User { get; set; } = null!;
}