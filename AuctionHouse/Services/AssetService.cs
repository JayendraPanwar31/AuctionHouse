using AuctionHouse.DTOs;
using AuctionHouse.Interfaces;
using AuctionHouse.Models;

namespace AuctionHouse.Services;

public class AssetService : IAssetService
{
    private readonly IAppUnitOfWork _unitOfWork;

    public AssetService(IAppUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AssetDto?> CreateAssetAsync(int ownerId, CreateAssetDto createAssetDto)
    {
        var asset = new Asset
        {
            Name = createAssetDto.Name,
            Description = createAssetDto.Description,
            OwnerId = ownerId
        };

        await _unitOfWork.Assets.AddAsync(asset);
        await _unitOfWork.SaveChangesAsync();

        return new AssetDto
        {
            Id = asset.Id,
            Name = asset.Name,
            Description = asset.Description,
            OwnerId = asset.OwnerId,
            Status = asset.Status.ToString()
        };
    }

    public async Task<AssetDto?> GetAssetByIdAsync(int id)
    {
        var asset = await _unitOfWork.Assets.GetByIdAsync(id);
        if (asset == null) return null;

        return new AssetDto
        {
            Id = asset.Id,
            Name = asset.Name,
            Description = asset.Description,
            OwnerId = asset.OwnerId,
            Status = asset.Status.ToString()
        };
    }

    public async Task<IEnumerable<AssetDto>> GetAssetsByOwnerAsync(int ownerId)
    {
        var assets = await _unitOfWork.Assets.GetByOwnerIdAsync(ownerId);
        return assets.Select(a => new AssetDto
        {
            Id = a.Id,
            Name = a.Name,
            Description = a.Description,
            OwnerId = a.OwnerId,
            Status = a.Status.ToString()
        });
    }

    public async Task<IEnumerable<AssetDto>> GetAvailableAssetsAsync()
    {
        var assets = await _unitOfWork.Assets.GetAvailableAssetsAsync();
        return assets.Select(a => new AssetDto
        {
            Id = a.Id,
            Name = a.Name,
            Description = a.Description,
            OwnerId = a.OwnerId,
            Status = a.Status.ToString()
        });
    }

    public async Task<bool> UpdateAssetAsync(int id, CreateAssetDto updateAssetDto)
    {
        var asset = await _unitOfWork.Assets.GetByIdAsync(id);
        if (asset == null || asset.Status != AssetStatus.Available) return false;

        asset.Name = updateAssetDto.Name;
        asset.Description = updateAssetDto.Description;
        _unitOfWork.Assets.Update(asset);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAssetAsync(int id)
    {
        var asset = await _unitOfWork.Assets.GetByIdAsync(id);
        if (asset == null || asset.Status != AssetStatus.Available) return false;

        _unitOfWork.Assets.Delete(asset);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}