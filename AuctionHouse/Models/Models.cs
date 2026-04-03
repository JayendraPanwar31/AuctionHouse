namespace AuctionHouse.Models;

public class PortalUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Wallet? Wallet { get; set; }
    public ICollection<Asset>? Assets { get; set; }
    public ICollection<Bid>? Bids { get; set; }
}

public class Wallet
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal Balance { get; set; } = 0;
    public PortalUser? User { get; set; }
}

public class Asset
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int OwnerId { get; set; }
    public AssetStatus Status { get; set; } = AssetStatus.Available;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public PortalUser? Owner { get; set; }
    public Auction? Auction { get; set; }
}

public enum AssetStatus
{
    Available,
    InAuction,
    Sold
}

public class Auction
{
    public int Id { get; set; }
    public int AssetId { get; set; }
    public decimal StartingBid { get; set; }
    public decimal CurrentBid { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public AuctionStatus Status { get; set; } = AuctionStatus.Pending;
    public int? WinnerId { get; set; }
    public Asset? Asset { get; set; }
    public PortalUser? Winner { get; set; }
    public ICollection<Bid>? Bids { get; set; }
}

public enum AuctionStatus
{
    Pending,
    Active,
    Closed
}

public class Bid
{
    public int Id { get; set; }
    public int AuctionId { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public DateTime BidTime { get; set; } = DateTime.UtcNow;
    public Auction? Auction { get; set; }
    public PortalUser? User { get; set; }
}