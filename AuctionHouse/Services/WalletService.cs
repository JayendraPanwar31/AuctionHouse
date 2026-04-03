using AuctionHouse.DTOs;
using AuctionHouse.Interfaces;
using AuctionHouse.Models;

namespace AuctionHouse.Services;

public class WalletService : IWalletService
{
    private readonly IAppUnitOfWork _unitOfWork;

    public WalletService(IAppUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<WalletDto?> GetWalletByUserIdAsync(int userId)
    {
        var wallet = await _unitOfWork.Wallets.GetByUserIdAsync(userId);
        if (wallet == null) return null;

        return new WalletDto
        {
            Id = wallet.Id,
            UserId = wallet.UserId,
            Balance = wallet.Balance
        };
    }

    public async Task<bool> DepositAsync(int userId, decimal amount)
    {
        if (amount <= 0) return false;

        var wallet = await _unitOfWork.Wallets.GetByUserIdAsync(userId);
        if (wallet == null) return false;

        wallet.Balance += amount;
        _unitOfWork.Wallets.Update(wallet);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> WithdrawAsync(int userId, decimal amount)
    {
        if (amount <= 0) return false;

        var wallet = await _unitOfWork.Wallets.GetByUserIdAsync(userId);
        if (wallet == null || wallet.Balance < amount) return false;

        wallet.Balance -= amount;
        _unitOfWork.Wallets.Update(wallet);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> TransferAsync(int fromUserId, int toUserId, decimal amount)
    {
        if (amount <= 0 || fromUserId == toUserId) return false;

        var fromWallet = await _unitOfWork.Wallets.GetByUserIdAsync(fromUserId);
        var toWallet = await _unitOfWork.Wallets.GetByUserIdAsync(toUserId);
        if (fromWallet == null || toWallet == null || fromWallet.Balance < amount) return false;

        fromWallet.Balance -= amount;
        toWallet.Balance += amount;
        _unitOfWork.Wallets.Update(fromWallet);
        _unitOfWork.Wallets.Update(toWallet);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}