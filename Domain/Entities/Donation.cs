using Domain.Enums;
using Domain.Exceptions;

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

    public static Donation Create(Campaign campaign, Guid donorUserId, decimal amount)
    {
        if (amount < MinDonationAmount || amount > MaxDonationAmount)
        {
            throw new DomainException("Donation.InvalidAmount", $"Donation amount must be between {MinDonationAmount} and {MaxDonationAmount}.");
        }

        return new Donation
        {
            Id = Guid.NewGuid(),
            CampaignId = campaign.Id,
            DonorUserId = donorUserId,
            Amount = amount,
            Status = DonationStatus.Pending,
            CreatedAt = DateTime.UtcNow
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