using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EmsApi.Dtos;
using EmsApi.Exceptions;
using EmsApi.Models;
using EmsApi.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace EmsApi.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) Create(AppUser user);
}

public class TokenService : ITokenService
{
    private readonly IConfiguration _config;
    public TokenService(IConfiguration config) => _config = config;

    public (string Token, DateTime ExpiresAt) Create(AppUser user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var expires = DateTime.UtcNow.AddMinutes(double.Parse(_config["Jwt:ExpiryMinutes"] ?? "60"));
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };
        var jwt = new JwtSecurityToken(_config["Jwt:Issuer"], _config["Jwt:Audience"], claims,
            expires: expires, signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return (new JwtSecurityTokenHandler().WriteToken(jwt), expires);
    }
}

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginDto dto);
    Task RegisterAsync(RegisterDto dto);
}

public class AuthService : IAuthService
{
    private readonly IRepository<AppUser> _users;
    private readonly ITokenService _tokens;
    private readonly ILogger<AuthService> _log;

    public AuthService(IRepository<AppUser> users, ITokenService tokens, ILogger<AuthService> log)
    {
        _users = users;
        _tokens = tokens;
        _log = log;
    }

    public async Task<LoginResponse> LoginAsync(LoginDto dto)
    {
        var user = (await _users.FindAsync(u => u.Username == dto.Username)).FirstOrDefault();
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            _log.LogWarning("Failed login attempt");
            throw new UnauthorizedException("Invalid username or password.");
        }
        var (token, expires) = _tokens.Create(user);
        _log.LogInformation("User {UserId} logged in", user.Id);
        return new LoginResponse(token, user.Username, user.Role, expires);
    }

    public async Task RegisterAsync(RegisterDto dto)
    {
        if ((await _users.FindAsync(u => u.Username == dto.Username)).Any())
            throw new ConflictException("Username already exists.");
        await _users.AddAsync(new AppUser
        {
            Username = dto.Username.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role
        });
        await _users.SaveAsync();
    }
}
