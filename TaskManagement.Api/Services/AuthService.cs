using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.DTOs.Auth;
using TaskManagement.Api.Exceptions;
using TaskManagement.Api.Models;
using TaskManagement.Api.Services.Interfaces;

namespace TaskManagement.Api.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(
        AppDbContext context,
        ITokenService tokenService,
        IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserDto> SignupAsync(SignupDto dto)
    {
        var username = dto.Username.Trim();
        var email = dto.Email.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ApiException("Username is required.");
        }

        if (await _context.Users.AnyAsync(x => x.Email == email))
        {
            throw new ApiException("Email already exists.");
        }

        var normalizedUsername = username.ToUpperInvariant();

        if (await _context.Users.AnyAsync(
            x => x.Username.ToUpper() == normalizedUsername))
        {
            throw new ApiException("Username already exists.");
        }

        var user = new User
        {
            Username = username,
            Email = email
        };

        user.HashedPassword = _passwordHasher.HashPassword(
            user,
            dto.Password);

        _context.Users.Add(user);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sqlEx
                && (sqlEx.Number == 2601 ||
                    sqlEx.Number == 2627))
        {
            throw new ApiException(
                "Email or username already exists.");
        }

        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email
        };
    }

    public async Task<TokenDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Email == email);

        if (user == null)
        {
            throw new ApiException(
                "Invalid email or password.", 401);
        }

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.HashedPassword,
            dto.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            throw new ApiException(
                "Invalid email or password.", 401);
        }

        if (result ==
            PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.HashedPassword = _passwordHasher.HashPassword(
                user,
                dto.Password);

            await _context.SaveChangesAsync();
        }

        return _tokenService.GenerateToken(user);
    }
}