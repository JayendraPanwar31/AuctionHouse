using AuctionHouse.Models;
using Microsoft.EntityFrameworkCore;

namespace AuctionHouse.Data;

public class AuctionHouseDbContext : DbContext
{
    public AuctionHouseDbContext(DbContextOptions<AuctionHouseDbContext> options) : base(options) { }

    public DbSet<PortalUser> PortalUsers { get; set; }
    public DbSet<Wallet> Wallets { get; set; }
    public DbSet<Asset> Assets { get; set; }
    public DbSet<Auction> Auctions { get; set; }
    public DbSet<Bid> Bids { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure relationships
        modelBuilder.Entity<PortalUser>()
            .HasOne(u => u.Wallet)
            .WithOne(w => w.User)
            .HasForeignKey<Wallet>(w => w.UserId);

        modelBuilder.Entity<Asset>()
            .HasOne(a => a.Owner)
            .WithMany(u => u.Assets)
            .HasForeignKey(a => a.OwnerId);

        modelBuilder.Entity<Auction>()
            .HasOne(a => a.Asset)
            .WithOne(asset => asset.Auction)
            .HasForeignKey<Auction>(a => a.AssetId);

        modelBuilder.Entity<Auction>()
            .HasOne(a => a.Winner)
            .WithMany()
            .HasForeignKey(a => a.WinnerId);

        modelBuilder.Entity<Bid>()
            .HasOne(b => b.Auction)
            .WithMany(a => a.Bids)
            .HasForeignKey(b => b.AuctionId);

        modelBuilder.Entity<Bid>()
            .HasOne(b => b.User)
            .WithMany(u => u.Bids)
            .HasForeignKey(b => b.UserId);

        // Seed data if needed
    }
}