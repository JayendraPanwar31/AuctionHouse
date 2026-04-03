using AuctionHouse.Models;

namespace AuctionHouse.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(int id);
    Task<IEnumerable<T>> GetAllAsync();
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task SaveChangesAsync();
}

public interface IPortalUserRepository : IRepository<PortalUser>
{
    Task<PortalUser?> GetByUsernameAsync(string username);
    Task<PortalUser?> GetByEmailAsync(string email);
}

public interface IAssetRepository : IRepository<Asset>
{
    Task<IEnumerable<Asset>> GetByOwnerIdAsync(int ownerId);
    Task<IEnumerable<Asset>> GetAvailableAssetsAsync();
}

public interface IAuctionRepository : IRepository<Auction>
{
    Task<IEnumerable<Auction>> GetActiveAuctionsAsync();
    Task<IEnumerable<Auction>> GetAuctionsByAssetIdAsync(int assetId);
    Task<IEnumerable<Auction>> GetAuctionsByUserIdAsync(int userId);
}

public interface IBidRepository : IRepository<Bid>
{
    Task<IEnumerable<Bid>> GetBidsByAuctionIdAsync(int auctionId);
    Task<IEnumerable<Bid>> GetBidsByUserIdAsync(int userId);
}

public interface IWalletRepository : IRepository<Wallet>
{
    Task<Wallet?> GetByUserIdAsync(int userId);
}