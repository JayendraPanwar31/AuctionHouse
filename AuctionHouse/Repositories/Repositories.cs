using AuctionHouse.Data;
using AuctionHouse.Interfaces;
using AuctionHouse.Models;
using Microsoft.EntityFrameworkCore;

namespace AuctionHouse.Repositories;

public class PortalUserRepository : Repository<PortalUser>, IPortalUserRepository
{
    public PortalUserRepository(AuctionHouseDbContext context) : base(context) { }

    public async Task<PortalUser?> GetByUsernameAsync(string username)
    {
        return await _context.PortalUsers.FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<PortalUser?> GetByEmailAsync(string email)
    {
        return await _context.PortalUsers.FirstOrDefaultAsync(u => u.Email == email);
    }
}

public class AssetRepository : Repository<Asset>, IAssetRepository
{
    public AssetRepository(AuctionHouseDbContext context) : base(context) { }

    public async Task<IEnumerable<Asset>> GetByOwnerIdAsync(int ownerId)
    {
        return await _context.Assets.Where(a => a.OwnerId == ownerId).ToListAsync();
    }

    public async Task<IEnumerable<Asset>> GetAvailableAssetsAsync()
    {
        return await _context.Assets.Where(a => a.Status == AssetStatus.Available).ToListAsync();
    }
}

public class AuctionRepository : Repository<Auction>, IAuctionRepository
{
    public AuctionRepository(AuctionHouseDbContext context) : base(context) { }

    public async Task<IEnumerable<Auction>> GetActiveAuctionsAsync()
    {
        return await _context.Auctions
            .Where(a => a.Status == AuctionStatus.Active)
            .Include(a => a.Asset)
            .ToListAsync();
    }

    public async Task<IEnumerable<Auction>> GetAuctionsByAssetIdAsync(int assetId)
    {
        return await _context.Auctions.Where(a => a.AssetId == assetId).ToListAsync();
    }

    public async Task<IEnumerable<Auction>> GetAuctionsByUserIdAsync(int userId)
    {
        return await _context.Auctions.Where(a => a.WinnerId == userId).ToListAsync();
    }
}

public class BidRepository : Repository<Bid>, IBidRepository
{
    public BidRepository(AuctionHouseDbContext context) : base(context) { }

    public async Task<IEnumerable<Bid>> GetBidsByAuctionIdAsync(int auctionId)
    {
        return await _context.Bids.Where(b => b.AuctionId == auctionId).ToListAsync();
    }

    public async Task<IEnumerable<Bid>> GetBidsByUserIdAsync(int userId)
    {
        return await _context.Bids.Where(b => b.UserId == userId).ToListAsync();
    }
}

public class WalletRepository : Repository<Wallet>, IWalletRepository
{
    public WalletRepository(AuctionHouseDbContext context) : base(context) { }

    public async Task<Wallet?> GetByUserIdAsync(int userId)
    {
        return await _context.Wallets.FirstOrDefaultAsync(w => w.UserId == userId);
    }
}