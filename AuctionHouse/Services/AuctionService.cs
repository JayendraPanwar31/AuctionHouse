using AuctionHouse.DTOs;
using AuctionHouse.Interfaces;
using AuctionHouse.Models;

namespace AuctionHouse.Services;

public class AuctionService : IAuctionService
{
    private readonly IAppUnitOfWork _unitOfWork;

    public AuctionService(IAppUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AuctionDto?> CreateAuctionAsync(CreateAuctionDto createAuctionDto)
    {
        var asset = await _unitOfWork.Assets.GetByIdAsync(createAuctionDto.AssetId);
        if (asset == null || asset.Status != AssetStatus.Available) return null;

        var auction = new Auction
        {
            AssetId = createAuctionDto.AssetId,
            StartingBid = createAuctionDto.StartingBid,
            CurrentBid = createAuctionDto.StartingBid,
            StartTime = createAuctionDto.StartTime,
            EndTime = createAuctionDto.EndTime
        };

        await _unitOfWork.Auctions.AddAsync(auction);
        asset.Status = AssetStatus.InAuction;
        _unitOfWork.Assets.Update(asset);
        await _unitOfWork.SaveChangesAsync();

        return new AuctionDto
        {
            Id = auction.Id,
            AssetId = auction.AssetId,
            AssetName = asset.Name,
            StartingBid = auction.StartingBid,
            CurrentBid = auction.CurrentBid,
            StartTime = auction.StartTime,
            EndTime = auction.EndTime,
            Status = auction.Status.ToString()
        };
    }

    public async Task<AuctionDto?> GetAuctionByIdAsync(int id)
    {
        var auction = await _unitOfWork.Auctions.GetByIdAsync(id);
        if (auction == null) return null;

        var asset = await _unitOfWork.Assets.GetByIdAsync(auction.AssetId);
        return new AuctionDto
        {
            Id = auction.Id,
            AssetId = auction.AssetId,
            AssetName = asset?.Name ?? "",
            StartingBid = auction.StartingBid,
            CurrentBid = auction.CurrentBid,
            StartTime = auction.StartTime,
            EndTime = auction.EndTime,
            Status = auction.Status.ToString(),
            WinnerId = auction.WinnerId
        };
    }

    public async Task<IEnumerable<AuctionDto>> GetActiveAuctionsAsync()
    {
        var auctions = await _unitOfWork.Auctions.GetActiveAuctionsAsync();
        var result = new List<AuctionDto>();
        foreach (var auction in auctions)
        {
            result.Add(new AuctionDto
            {
                Id = auction.Id,
                AssetId = auction.AssetId,
                AssetName = auction.Asset?.Name ?? "",
                StartingBid = auction.StartingBid,
                CurrentBid = auction.CurrentBid,
                StartTime = auction.StartTime,
                EndTime = auction.EndTime,
                Status = auction.Status.ToString(),
                WinnerId = auction.WinnerId
            });
        }
        return result;
    }

    public async Task<bool> PlaceBidAsync(int userId, PlaceBidDto placeBidDto)
    {
        var auction = await _unitOfWork.Auctions.GetByIdAsync(placeBidDto.AuctionId);
        if (auction == null || auction.Status != AuctionStatus.Active || placeBidDto.Amount <= auction.CurrentBid)
            return false;

        var bid = new Bid
        {
            AuctionId = placeBidDto.AuctionId,
            UserId = userId,
            Amount = placeBidDto.Amount
        };

        await _unitOfWork.Bids.AddAsync(bid);
        auction.CurrentBid = placeBidDto.Amount;
        _unitOfWork.Auctions.Update(auction);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CloseAuctionAsync(int auctionId)
    {
        var auction = await _unitOfWork.Auctions.GetByIdAsync(auctionId);
        if (auction == null || auction.Status != AuctionStatus.Active) return false;

        auction.Status = AuctionStatus.Closed;
        var bids = await _unitOfWork.Bids.GetBidsByAuctionIdAsync(auctionId);
        var highestBid = bids.OrderByDescending(b => b.Amount).FirstOrDefault();
        if (highestBid != null)
        {
            auction.WinnerId = highestBid.UserId;
            var asset = await _unitOfWork.Assets.GetByIdAsync(auction.AssetId);
            if (asset != null)
            {
                asset.Status = AssetStatus.Sold;
                _unitOfWork.Assets.Update(asset);
            }
            // Transfer money: winner pays, seller receives
            var winnerWallet = await _unitOfWork.Wallets.GetByUserIdAsync(highestBid.UserId);
            var sellerWallet = await _unitOfWork.Wallets.GetByUserIdAsync(asset!.OwnerId);
            if (winnerWallet != null && sellerWallet != null && winnerWallet.Balance >= highestBid.Amount)
            {
                winnerWallet.Balance -= highestBid.Amount;
                sellerWallet.Balance += highestBid.Amount;
                _unitOfWork.Wallets.Update(winnerWallet);
                _unitOfWork.Wallets.Update(sellerWallet);
            }
        }

        _unitOfWork.Auctions.Update(auction);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}