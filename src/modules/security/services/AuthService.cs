using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ModularCommerceApi.infrastructure.database;
using ModularCommerceApi.modules.security.models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ModularCommerceApi.modules.security.services;

public sealed class AuthService(
    AppDbContext dbContext, 
    IPasswordHasher<User> passwordHasher, 
    IConfiguration configuration,
    IHttpContextAccessor httpContextAccessor) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var isExists = await dbContext.Set<User>()
            .AnyAsync(u => u.Username == request.Username || u.Email == request.Email);

        if (isExists)
            throw new InvalidOperationException("Username atau Email sudah terdaftar.");

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            Role = "User"
        };

        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        dbContext.Set<User>().Add(user);
        await dbContext.SaveChangesAsync();

        return new AuthResponse(GenerateJwtToken(user), user.Username, user.Email);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await dbContext.Set<User>()
            .FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user == null || passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            throw new UnauthorizedAccessException("Username atau Password salah.");

        return new AuthResponse(GenerateJwtToken(user), user.Username, user.Email);
    }

    public async Task LogoutAsync()
    {
        // Logic: Invalidate token/session
        await Task.CompletedTask;
    }

    public async Task ChangePasswordAsync(ChangePasswordRequest request)
    {
        var userIdClaim = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim)) 
            throw new UnauthorizedAccessException("User tidak teridentifikasi.");

        var user = await dbContext.Set<User>().FindAsync(Guid.Parse(userIdClaim));
        if (user == null) 
            throw new KeyNotFoundException("User tidak ditemukan.");

        var verificationResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword);
        if (verificationResult == PasswordVerificationResult.Failed)
            throw new InvalidOperationException("Password lama salah.");

        user.PasswordHash = passwordHasher.HashPassword(user, request.NewPassword);
        dbContext.Set<User>().Update(user);
        await dbContext.SaveChangesAsync();
    }

    public SecuritySummary GetSummary()
    {
        return new SecuritySummary("security", "Modul keamanan untuk otentikasi dan otorisasi.", 
            new[] { "Registration", "Login", "Logout", "Password Management" });
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = configuration.GetSection("JwtSettings");
        var key = Encoding.ASCII.GetBytes(jwtSettings["Key"] ?? "SecretKeyYangSangatPanjangDanAman12345");

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
    }
}