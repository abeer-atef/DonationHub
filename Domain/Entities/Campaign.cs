using Domain.Common;
using Domain.Common.Errors;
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

    // Computed property (no setter): mapped/handled outside EF Core.
    public Money Goal => Money.Create(GoalAmount, DomainDefaults.Currency);
    public Money Raised => Money.Create(RaisedAmount, DomainDefaults.Currency);

    // Explicit interface implementation so setters stay hidden unless accessed via ISoftDeletable.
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

    public static Result<Campaign> Create(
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
            return Result.Failure<Campaign>(ValidationError.Failed);

        if (endDate <= nowUtc)
            return Result.Failure<Campaign>(CampaignErrors.EndDateInPast);

        var goal = Money.Create(goalAmount, DomainDefaults.Currency);

        var campaign = new Campaign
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
        return Result.Success(campaign);
    }

    public bool CanAcceptDonation(DateTime nowUtc)
        => Status == CampaignStatus.Active && nowUtc < EndDate;

    public Result Update(string titleAr, string titleEn,
        string descriptionAr, string descriptionEn,
        Guid categoryId, DateTime endDate, decimal goalAmount,
        DateTime nowUtc)
    {
        if (Status != CampaignStatus.Active)
            return Result.Failure(CampaignErrors.NotActive);

        if (endDate <= nowUtc)
            return Result.Failure(CampaignErrors.EndDateInPast);

        if (goalAmount <= 0)
            return Result.Failure(ValidationError.Failed);

        var goal = Money.Create(goalAmount, DomainDefaults.Currency);
        if (goal.IsLessThan(Raised))
            return Result.Failure(CampaignErrors.GoalBelowRaised);

        TitleAr = titleAr;
        TitleEn = titleEn;
        DescriptionAr = descriptionAr;
        DescriptionEn = descriptionEn;
        CategoryId = categoryId;
        EndDate = endDate;
        GoalAmount = goal.Amount;
        UpdatedAt = nowUtc;
        return Result.Success();
    }


    public Result AddSuccessfulDonation(decimal amount, DateTime nowUtc)
    {
        if (Status != CampaignStatus.Active)
            return Result.Failure(CampaignErrors.NotActive);

        var newRaised = Raised.Add(Money.Create(amount, DomainDefaults.Currency));
        RaisedAmount = newRaised.Amount;
        UpdatedAt = nowUtc;

        if (newRaised.IsGreaterThanOrEqual(Goal))
            Status = CampaignStatus.Completed;

        return Result.Success();
    }

    public Result MarkExpired(DateTime nowUtc)
    {

        if (Status != CampaignStatus.Active)
            return Result.Failure(CampaignErrors.NotActive);

        Status = CampaignStatus.Expired;
        UpdatedAt = nowUtc;
        return Result.Success();
    }

    public void Delete(DateTime nowUtc)
    {
        IsDeleted = true;
        DeletedAtUtc = nowUtc;
        UpdatedAt = nowUtc;
    }


}