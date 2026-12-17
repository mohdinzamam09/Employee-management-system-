using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using EmsApi.Dtos;
using EmsApi.Exceptions;
using EmsApi.Models;
using EmsApi.Repositories;
using EmsApi.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EmsApi.Tests;

public class AuthTests
{
    private static IConfiguration Config() => new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
    {
        ["Jwt:Key"] = "UnitTestSecretKey_AtLeast32Characters_Long!",
        ["Jwt:Issuer"] = "test",
        ["Jwt:Audience"] = "test",
        ["Jwt:ExpiryMinutes"] = "5"
    }).Build();

    private static AuthService BuildAuth(List<AppUser> users)
    {
        var repo = new Mock<IRepository<AppUser>>();
        repo.Setup(r => r.FindAsync(It.IsAny<Expression<Func<AppUser, bool>>>(), It.IsAny<Expression<Func<AppUser, object?>>[]>()))
            .ReturnsAsync(users);
        return new AuthService(repo.Object, new TokenService(Config()), NullLogger<AuthService>.Instance);
    }

    private static AppUser User() => new()
    {
        Id = 1, Username = "admin", Role = UserRole.Admin,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123")
    };

    [Fact]
    public async Task Login_ValidCredentials_ReturnsTokenWithRole()
    {
        var result = await BuildAuth(new() { User() }).LoginAsync(new LoginDto("admin", "Admin@123"));
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(result.Token);
        Assert.Equal(UserRole.Admin, result.Role);
        Assert.Contains(jwt.Claims, c => c.Type == "role" && c.Value == "Admin");
    }

    [Fact]
    public async Task Login_WrongPassword_ThrowsUnauthorized() =>
        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            BuildAuth(new() { User() }).LoginAsync(new LoginDto("admin", "wrong")));

    [Fact]
    public async Task Login_UnknownUser_ThrowsUnauthorized() =>
        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            BuildAuth(new()).LoginAsync(new LoginDto("nobody", "x")));
}
