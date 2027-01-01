using TaskManagement.Api.DTOs.Auth;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Services.Interfaces;

public interface ITokenService
{
    TokenDto GenerateToken(User user);
}