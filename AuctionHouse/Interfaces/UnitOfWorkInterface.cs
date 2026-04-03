using AuctionHouse.Models;

namespace AuctionHouse.Interfaces;

public interface IAppUnitOfWork
{
    IPortalUserRepository PortalUsers { get; }
    IAssetRepository Assets { get; }
    IAuctionRepository Auctions { get; }
    IBidRepository Bids { get; }
    IWalletRepository Wallets { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}