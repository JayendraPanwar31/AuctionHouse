using AuctionHouse.Data;
using AuctionHouse.Interfaces;
using AuctionHouse.Repositories;

namespace AuctionHouse.Data;

public class AppUnitOfWork : IAppUnitOfWork
{
    private readonly AuctionHouseDbContext _context;
    private IPortalUserRepository? _portalUsers;
    private IAssetRepository? _assets;
    private IAuctionRepository? _auctions;
    private IBidRepository? _bids;
    private IWalletRepository? _wallets;

    public AppUnitOfWork(AuctionHouseDbContext context)
    {
        _context = context;
    }

    public IPortalUserRepository PortalUsers => _portalUsers ??= new PortalUserRepository(_context);
    public IAssetRepository Assets => _assets ??= new AssetRepository(_context);
    public IAuctionRepository Auctions => _auctions ??= new AuctionRepository(_context);
    public IBidRepository Bids => _bids ??= new BidRepository(_context);
    public IWalletRepository Wallets => _wallets ??= new WalletRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        await _context.Database.CommitTransactionAsync();
    }

    public async Task RollbackTransactionAsync()
    {
        await _context.Database.RollbackTransactionAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}