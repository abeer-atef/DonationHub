using Domain.Common;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;
using Domain.ValueObjects;

namespace Domain.Entities;

public class Campaign : ISoftDeletable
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
    public bool IsDeleted { get; private set; }
    public DateTime? DeletedAtUtc { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    // محسوبة (EF بيتجاهلها لأنها من غير setter)
    public Money Goal => Money.Create(GoalAmount, DomainDefaults.Currency);
    public Money Raised => Money.Create(RaisedAmount, DomainDefaults.Currency);

    // explicit implementation: الـ setters مخفية إلا لو اتعامل معاها كـ ISoftDeletable
    bool ISoftDeletable.IsDeleted
    {
        get => IsDeleted;
        set => IsDeleted = value;
    }

    DateTime? ISoftDeletable.DeletedAtUtc
    {
        get => DeletedAtUtc;
        set => DeletedAtUtc = value;
    }

    private Campaign() { }

    public static Campaign Create(
        string titleAr,
        string titleEn,
        string descriptionAr,
        string descriptionEn,
        decimal goalAmount,
        DateTime endDate,
        Guid categoryId,
        Guid createdByUserId,
        DateTime nowUtc,
        string? bannerFileName = null)
    {
        if (goalAmount <= 0)
            throw new DomainException("Validation.Failed", "Goal must be greater than zero.");

        if (endDate <= nowUtc)
            throw new DomainException("Campaign.EndDateInPast", "End date must be in the future.");

        var goal = Money.Create(goalAmount, DomainDefaults.Currency);

        return new Campaign
        {
            Id = Guid.NewGuid(),
            TitleAr = titleAr,
            TitleEn = titleEn,
            DescriptionAr = descriptionAr,
            DescriptionEn = descriptionEn,
            GoalAmount = goal.Amount,
            RaisedAmount = 0,
            EndDate = endDate,
            CategoryId = categoryId,
            BannerFileName = bannerFileName,
            Status = CampaignStatus.Active,
            CreatedByUserId = createdByUserId,
            CreatedAt = nowUtc,
            UpdatedAt = nowUtc,
            IsDeleted = false
        };
    }

    public bool CanAcceptDonation(DateTime nowUtc)
        => Status == CampaignStatus.Active && nowUtc < EndDate;

    public void UpdateDetails(
        string titleAr,
        string titleEn,
        string descriptionAr,
        string descriptionEn,
        Guid categoryId,
        DateTime nowUtc)
    {
        EnsureActive();

        TitleAr = titleAr;
        TitleEn = titleEn;
        DescriptionAr = descriptionAr;
        DescriptionEn = descriptionEn;
        CategoryId = categoryId;
        UpdatedAt = nowUtc;
    }

    public void UpdateGoalAmount(decimal newGoalAmount, DateTime nowUtc)
    {
        EnsureActive();

        if (newGoalAmount <= 0)
            throw new DomainException("Validation.Failed", "Goal must be greater than zero.");

        var updatedGoal = Money.Create(newGoalAmount, DomainDefaults.Currency);

        if (updatedGoal.IsLessThan(Raised))
            throw new DomainException("Campaign.GoalBelowRaised",
                "Goal cannot be lower than the raised amount.");

        GoalAmount = updatedGoal.Amount;
        UpdatedAt = nowUtc;
    }

    public void UpdateEndDate(DateTime newEndDate, DateTime nowUtc)
    {
        EnsureActive();

        if (newEndDate <= nowUtc)
            throw new DomainException("Campaign.EndDateInPast", "End date must be in the future.");

        EndDate = newEndDate;
        UpdatedAt = nowUtc;
    }

    public void AddSuccessfulDonation(
        decimal amount,
        DonationStatus donationStatus,
        DateTime donationDate,
        DateTime nowUtc)
    {
        EnsureActive();

        if (donationDate >= EndDate)
            throw new DomainException("Campaign.NotActive",
                "Cannot add a donation after the campaign end date.");

        if (donationStatus != DonationStatus.Succeeded)
            throw new DomainException("Donation.InvalidState",
                "Donation must be successful to be added to the campaign.");

        var donation = Money.Create(amount, DomainDefaults.Currency);
        if (donation.IsZero)
            throw new DomainException("Validation.Failed", "Donation amount must be greater than zero.");

        var newRaised = Raised.Add(donation);

        RaisedAmount = newRaised.Amount;
        UpdatedAt = nowUtc;

        if (newRaised.IsGreaterThanOrEqual(Goal))
            Status = CampaignStatus.Completed;
    }

    public void MarkExpired(DateTime nowUtc)
    {
        EnsureActive();

        Status = CampaignStatus.Expired;
        UpdatedAt = nowUtc;
    }

    public void Delete(DateTime nowUtc)
    {
        IsDeleted = true;
        DeletedAtUtc = nowUtc;
        UpdatedAt = nowUtc;
    }

    private void EnsureActive()
    {
        if (Status != CampaignStatus.Active)
            throw new DomainException("Campaign.NotActive",
                "Cannot modify a campaign that is not active.");
    }
}