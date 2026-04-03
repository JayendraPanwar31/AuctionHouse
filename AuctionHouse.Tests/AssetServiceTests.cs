using AuctionHouse.Data;
using AuctionHouse.DTOs;
using AuctionHouse.Interfaces;
using AuctionHouse.Services;
using Microsoft.EntityFrameworkCore;

namespace AuctionHouse.Tests;

public class AssetServiceTests
{
    private IAppUnitOfWork GetUnitOfWork()
    {
        var options = new DbContextOptionsBuilder<AuctionHouseDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new AuctionHouseDbContext(options);
        return new AppUnitOfWork(context);
    }

    [Fact]
    public async Task CreateAssetAsync_ValidData_ReturnsAssetDto()
    {
        // Arrange
        var unitOfWork = GetUnitOfWork();
        var service = new AssetService(unitOfWork);
        var createAssetDto = new CreateAssetDto
        {
            Name = "Test Asset",
            Description = "Test Description"
        };
        int ownerId = 1;

        // Act
        var result = await service.CreateAssetAsync(ownerId, createAssetDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Asset", result.Name);
        Assert.Equal("Test Description", result.Description);
        Assert.Equal(ownerId, result.OwnerId);
        Assert.Equal("Available", result.Status);
    }

    [Fact]
    public async Task GetAssetByIdAsync_ExistingAsset_ReturnsAssetDto()
    {
        // Arrange
        var unitOfWork = GetUnitOfWork();
        var service = new AssetService(unitOfWork);
        var createAssetDto = new CreateAssetDto
        {
            Name = "Test Asset",
            Description = "Test Description"
        };
        var created = await service.CreateAssetAsync(1, createAssetDto);

        // Act
        var result = await service.GetAssetByIdAsync(created!.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(created.Id, result.Id);
    }

    [Fact]
    public async Task GetAssetByIdAsync_NonExistingAsset_ReturnsNull()
    {
        // Arrange
        var unitOfWork = GetUnitOfWork();
        var service = new AssetService(unitOfWork);

        // Act
        var result = await service.GetAssetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }
}