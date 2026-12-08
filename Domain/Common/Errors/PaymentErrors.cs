namespace Domain.Common.Errors;

public static class PaymentErrors
{
    public static readonly Error InvalidSignature =
        new("Payment.InvalidSignature", "Webhook signature is invalid.", ErrorType.Validation);
}