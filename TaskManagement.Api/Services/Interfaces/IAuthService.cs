using TaskManagement.Api.DTOs.Auth;

namespace TaskManagement.Api.Services.Interfaces;

public interface IAuthService
{
    Task<UserDto> SignupAsync(SignupDto dto);

    Task<TokenDto> LoginAsync(LoginDto dto);
}