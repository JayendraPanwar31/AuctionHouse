using AuctionHouse.DTOs;
using AuctionHouse.Interfaces;
using AuctionHouse.Models;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace AuctionHouse.Services;

public class PortalUserService : IPortalUserService
{
    private readonly IAppUnitOfWork _unitOfWork;
    private readonly IPasswordHasher<PortalUser> _passwordHasher;
    private readonly IConfiguration _configuration;

    public PortalUserService(IAppUnitOfWork unitOfWork, IConfiguration configuration)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = new PasswordHasher<PortalUser>();
        _configuration = configuration;
    }

    public async Task<UserDto?> RegisterAsync(RegisterDto registerDto)
    {
        var existingUser = await _unitOfWork.PortalUsers.GetByUsernameAsync(registerDto.Username) ??
                           await _unitOfWork.PortalUsers.GetByEmailAsync(registerDto.Email);
        if (existingUser != null) return null;

        var user = new PortalUser
        {
            Username = registerDto.Username,
            Email = registerDto.Email,
            PasswordHash = _passwordHasher.HashPassword(null!, registerDto.Password)
        };

        await _unitOfWork.PortalUsers.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        // Create wallet
        var wallet = new Wallet { UserId = user.Id };
        await _unitOfWork.Wallets.AddAsync(wallet);
        await _unitOfWork.SaveChangesAsync();

        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            WalletBalance = wallet.Balance
        };
    }

    public async Task<string?> LoginAsync(LoginDto loginDto)
    {
        var user = await _unitOfWork.PortalUsers.GetByUsernameAsync(loginDto.Username);
        if (user == null) return null;

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);
        if (result != PasswordVerificationResult.Success) return null;

        return GenerateJwtToken(user);
    }

    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        var user = await _unitOfWork.PortalUsers.GetByIdAsync(id);
        if (user == null) return null;

        var wallet = await _unitOfWork.Wallets.GetByUserIdAsync(id);
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            WalletBalance = wallet?.Balance ?? 0
        };
    }

    private string GenerateJwtToken(PortalUser user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(JwtRegisteredClaimNames.Email, user.Email)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"] ?? "defaultkey"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(1),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}