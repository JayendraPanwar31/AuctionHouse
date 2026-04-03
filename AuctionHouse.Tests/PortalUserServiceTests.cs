using AuctionHouse.Data;
using AuctionHouse.DTOs;
using AuctionHouse.Interfaces;
using AuctionHouse.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Moq;

namespace AuctionHouse.Tests;

public class PortalUserServiceTests
{
    private IAppUnitOfWork GetUnitOfWork()
    {
        var options = new DbContextOptionsBuilder<AuctionHouseDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new AuctionHouseDbContext(options);
        return new AppUnitOfWork(context);
    }

    private IConfiguration GetConfiguration()
    {
        var config = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "TestKey123456789012345678901234567890",
            ["Jwt:Issuer"] = "TestIssuer",
            ["Jwt:Audience"] = "TestAudience"
        };
        return new ConfigurationBuilder().AddInMemoryCollection(config).Build();
    }

    [Fact]
    public async Task RegisterAsync_ValidData_ReturnsUserDto()
    {
        // Arrange
        var unitOfWork = GetUnitOfWork();
        var configuration = GetConfiguration();
        var service = new PortalUserService(unitOfWork, configuration);
        var registerDto = new RegisterDto
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "password123"
        };

        // Act
        var result = await service.RegisterAsync(registerDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("testuser", result.Username);
        Assert.Equal("test@example.com", result.Email);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateUsername_ReturnsNull()
    {
        // Arrange
        var unitOfWork = GetUnitOfWork();
        var configuration = GetConfiguration();
        var service = new PortalUserService(unitOfWork, configuration);
        var registerDto1 = new RegisterDto
        {
            Username = "testuser",
            Email = "test1@example.com",
            Password = "password123"
        };
        var registerDto2 = new RegisterDto
        {
            Username = "testuser",
            Email = "test2@example.com",
            Password = "password123"
        };

        // Act
        await service.RegisterAsync(registerDto1);
        var result = await service.RegisterAsync(registerDto2);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsToken()
    {
        // Arrange
        var unitOfWork = GetUnitOfWork();
        var configuration = GetConfiguration();
        var service = new PortalUserService(unitOfWork, configuration);
        var registerDto = new RegisterDto
        {
            Username = "testuser",
            Email = "test@example.com",
            Password = "password123"
        };
        await service.RegisterAsync(registerDto);

        var loginDto = new LoginDto
        {
            Username = "testuser",
            Password = "password123"
        };

        // Act
        var result = await service.LoginAsync(loginDto);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    public async Task LoginAsync_InvalidCredentials_ReturnsNull()
    {
        // Arrange
        var unitOfWork = GetUnitOfWork();
        var configuration = GetConfiguration();
        var service = new PortalUserService(unitOfWork, configuration);
        var loginDto = new LoginDto
        {
            Username = "nonexistent",
            Password = "wrong"
        };

        // Act
        var result = await service.LoginAsync(loginDto);

        // Assert
        Assert.Null(result);
    }
}