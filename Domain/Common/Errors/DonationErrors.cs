
namespace Domain.Common.Errors;

public static class DonationErrors
{
    public static readonly Error NotFound =
        new("Donation.NotFound", "Donation was not found.", ErrorType.NotFound);

    public static readonly Error AmountOutOfRange =
        new("Donation.AmountOutOfRange", "Amount is outside the allowed range.", ErrorType.UnprocessableEntity);

    public static readonly Error InvalidState =
        new("Donation.InvalidState", "Donation is already in a final state.", ErrorType.Conflict);
}