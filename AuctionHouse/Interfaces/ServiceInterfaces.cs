using AuctionHouse.DTOs;
using AuctionHouse.Models;

namespace AuctionHouse.Interfaces;

public interface IPortalUserService
{
    Task<UserDto?> RegisterAsync(RegisterDto registerDto);
    Task<string?> LoginAsync(LoginDto loginDto);
    Task<UserDto?> GetUserByIdAsync(int id);
}

public interface IAssetService
{
    Task<AssetDto?> CreateAssetAsync(int ownerId, CreateAssetDto createAssetDto);
    Task<AssetDto?> GetAssetByIdAsync(int id);
    Task<IEnumerable<AssetDto>> GetAssetsByOwnerAsync(int ownerId);
    Task<IEnumerable<AssetDto>> GetAvailableAssetsAsync();
    Task<bool> UpdateAssetAsync(int id, CreateAssetDto updateAssetDto);
    Task<bool> DeleteAssetAsync(int id);
}

public interface IAuctionService
{
    Task<AuctionDto?> CreateAuctionAsync(CreateAuctionDto createAuctionDto);
    Task<AuctionDto?> GetAuctionByIdAsync(int id);
    Task<IEnumerable<AuctionDto>> GetActiveAuctionsAsync();
    Task<bool> PlaceBidAsync(int userId, PlaceBidDto placeBidDto);
    Task<bool> CloseAuctionAsync(int auctionId);
}

public interface IWalletService
{
    Task<WalletDto?> GetWalletByUserIdAsync(int userId);
    Task<bool> DepositAsync(int userId, decimal amount);
    Task<bool> WithdrawAsync(int userId, decimal amount);
    Task<bool> TransferAsync(int fromUserId, int toUserId, decimal amount);
}