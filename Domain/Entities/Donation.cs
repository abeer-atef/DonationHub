using Domain.Common;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Donation
{
    public Guid Id { get; private set; }
    public Guid CampaignId { get; private set; }
    public Guid DonorUserId { get; private set; }
    public decimal Amount { get; private set; }
    public DonationStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public string? FailureReason { get; private set; }
    public string? ReceiptNumber { get; private set; }
    public string? ReceiptFileName { get; private set; }
    private const decimal MinDonationAmount = 1.00m;
    private const decimal MaxDonationAmount = 10000.00m;

    private Donation() { }

    public static Donation Create(Guid campaignId, Guid donorUserId,
    decimal amount, decimal minAmount, decimal maxAmount, DateTime nowUtc)
{
    var money = Money.Create(amount, DomainDefaults.Currency);

    if (money.Amount < minAmount || money.Amount > maxAmount)
        throw new DomainException("Donation.AmountOutOfRange", "Amount is outside the allowed range.");

    return new Donation
    {
        Id = Guid.NewGuid(),
        CampaignId = campaignId,
        DonorUserId = donorUserId,
        Amount = money.Amount,          
        Status = DonationStatus.Pending,
        CreatedAt = nowUtc
    };
}

    public void MarkSucceeded(string receiptNumber, string receiptFileName, DateTime nowUtc)
    {
        _EnsureNotFinalState();

        Status = DonationStatus.Succeeded;
        ReceiptNumber = receiptNumber;
        ReceiptFileName = receiptFileName;
        CompletedAt = nowUtc;
    }

    public void MarkFailed(string failureReason, DateTime nowUtc)
    {
        _EnsureNotFinalState();

        Status = DonationStatus.Failed;
        FailureReason = failureReason;
        CompletedAt = nowUtc;
    }

    private void _EnsureNotFinalState()
    {
        if (Status is not DonationStatus.Pending)
        {
            throw new DomainException("Donation.InvalidState", "Cannot change the state of a donation that is not in a pending state.");
        }
    }
}