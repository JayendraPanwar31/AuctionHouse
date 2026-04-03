namespace AuctionHouse.DTOs;

public class RegisterDto
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal WalletBalance { get; set; }
}

public class CreateAssetDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class AssetDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int OwnerId { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class CreateAuctionDto
{
    public int AssetId { get; set; }
    public decimal StartingBid { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}

public class AuctionDto
{
    public int Id { get; set; }
    public int AssetId { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public decimal StartingBid { get; set; }
    public decimal CurrentBid { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? WinnerId { get; set; }
}

public class PlaceBidDto
{
    public int AuctionId { get; set; }
    public decimal Amount { get; set; }
}

public class BidDto
{
    public int Id { get; set; }
    public int AuctionId { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public DateTime BidTime { get; set; }
}

public class WalletDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal Balance { get; set; }
}