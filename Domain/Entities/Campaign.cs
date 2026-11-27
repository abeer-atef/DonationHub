
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Domain.Entities;

public class Campaign: ISoftDeletable
{
    public Guid Id { get; private set; }
    public string TitleAr { get; private set; } = default!;
    public string TitleEn { get; private set; } = default!;
    public string DescriptionAr { get; private set; } = default!;
    public string DescriptionEn { get; private set; } = default!;

    public decimal GoalAmount { get; private set; }
    public decimal RaisedAmount { get; private set; }

    public DateTime EndDate { get; private set; }
    public Guid CategoryId { get; private set; }
    public string? BannerFileName { get; private set; }
    public CampaignStatus Status { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAtUtc { get; set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    private Campaign() { }

    public static Campaign Create(string titleAr,
    string titleEn, string descriptionAr, string descriptionEn,
    decimal goalAmount, DateTime endDate, Guid categoryId,
     Guid createdByUserId, string? bannerFileName = null)
    {
        if (goalAmount <= 0)
            throw new DomainException("Campaign.InvalidGoalAmount", "Goal must be > 0");

        if (endDate <= DateTime.UtcNow)
            throw new DomainException("Campaign.InvalidEndDate", "End date must be in the future");

        return new Campaign
        {
            Id = Guid.NewGuid(),
            TitleAr = titleAr,
            TitleEn = titleEn,
            DescriptionAr = descriptionAr,
            DescriptionEn = descriptionEn,
            GoalAmount = goalAmount,
            RaisedAmount = 0,
            EndDate = endDate,
            CategoryId = categoryId,
            BannerFileName = bannerFileName,
            Status = CampaignStatus.Active,
            CreatedByUserId = createdByUserId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsDeleted = false
        };
    }

    public bool CanAcceptDonation(DateTime date)
    {
        return Status == CampaignStatus.Active && date < EndDate;
    }

    public void AddSuccessfulDonation(decimal amount, DonationStatus donationStatus, DateTime donationDate)
    {
        _EnsureNotFinalState();

        if (donationDate > EndDate)
            throw new DomainException("Campaign.InvalidDonationDate", "Cannot add donation after the campaign end date.");

        if (amount <= 0)
            throw new DomainException("Campaign.InvalidDonationAmount", "Donation amount must be greater than zero.");

        if (donationStatus != DonationStatus.Succeeded)
            throw new DomainException("Campaign.InvalidDonationStatus", "Donation status must be successful to add to the campaign.");


        RaisedAmount += amount;
        UpdatedAt = DateTime.UtcNow;

        if (RaisedAmount >= GoalAmount)
        {
            Status = CampaignStatus.Completed;
        }
    }

    public void UpdateGoalAmount(decimal newGoalAmount, DateTime nowUtc)
    {
        _EnsureNotFinalState();

        if (newGoalAmount <= 0)
            throw new DomainException("Campaign.InvalidGoalAmount", "GoalAmount must be greater than 0.");

        if (newGoalAmount < RaisedAmount)
            throw new DomainException("Campaign.InvalidGoalAmount", "GoalAmount cannot be lowered below the current RaisedAmount.");

        GoalAmount = newGoalAmount;
        UpdatedAt = nowUtc;
    }

    public void UpdateEndDate(DateTime newEndDate, DateTime nowUtc)
    {
        _EnsureNotFinalState();

        if (newEndDate <= nowUtc)
            throw new DomainException("Campaign.InvalidEndDate", "EndDate must be in the future.");

        EndDate = newEndDate;
        UpdatedAt = nowUtc;
    }

    public void MarkExpired(DateTime nowUtc)
    {
        _EnsureNotFinalState();

        Status = CampaignStatus.Expired;
        UpdatedAt = nowUtc;
    }

    public void Delete(DateTime nowUtc)
    {
        IsDeleted = true;
        UpdatedAt = nowUtc;
    }

    private void _EnsureNotFinalState()
    {
        if (Status is not CampaignStatus.Active)
        {
            throw new InvalidOperationException("Cannot modify a campaign that is not active.");
        }
    }

}