
namespace Domain.Common.Errors;

public static class CampaignErrors
{
    public static readonly Error NotFound =
        new("Campaign.NotFound", "Campaign was not found.", ErrorType.NotFound);

    public static readonly Error NotActive =
        new("Campaign.NotActive", "Campaign is completed or expired.", ErrorType.Conflict);

    public static readonly Error GoalBelowRaised =
        new("Campaign.GoalBelowRaised", "Goal amount cannot be lower than the raised amount.", ErrorType.UnprocessableEntity);

    public static readonly Error EndDateInPast =
        new("Campaign.EndDateInPast", "End date must be in the future.", ErrorType.UnprocessableEntity);

    public static readonly Error ConcurrencyConflict =
        new("Campaign.ConcurrencyConflict", "The campaign was modified by someone else.", ErrorType.Conflict);
}