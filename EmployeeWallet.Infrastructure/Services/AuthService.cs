namespace EmployeeWallet.Infrastructure.Services;
using EmployeeWallet.Core.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using EmployeeWallet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using EmployeeWallet.Core.Interface;
public class AuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly AppDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(IConfiguration configuration, AppDbContext dbContext, IPasswordHasher passwordHasher)
    {
        _configuration = configuration;
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive);

        if(user == null)
        {
            return null;
        }

        bool isPasswordValid = _passwordHasher.VerifyPassword(request.Password, user.PasswordHash);

        if(!isPasswordValid)
        {
            return null;
        }

        var jwtToken = _configuration.GetSection("Jwt");

        var key = new SymmetricSecurityKey(Convert.FromBase64String(jwtToken["Key"]));

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        int expiresInMinutes = int.Parse(jwtToken["ExpiresInMinutes"]);

        var expireAt = DateTime.UtcNow.AddMinutes(expiresInMinutes);

        var token = new JwtSecurityToken(
            issuer: jwtToken["Issuer"],
            audience: jwtToken["Audience"],
            claims: claims,
            expires: expireAt,
            signingCredentials: credentials
        );

        return new LoginResponse
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
            ExpireAt = expireAt,
            Email = user.Email,
            Role = user.Role.ToString()
        };
    }
}