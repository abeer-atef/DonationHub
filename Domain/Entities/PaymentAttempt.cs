using Domain.Common;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Entities;

public class PaymentAttempt
{

    public Guid Id { get; private set; }
    public Guid DonationId { get; private set; }

    public string StripeCheckoutSessionId { get; private set; } = default!;
    public string? StripePaymentIntentId { get; private set; }

    public decimal Amount { get; private set; }= default!;
    public PaymentAttemptStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public string? FailureCode { get; private set; }

    private PaymentAttempt() { }

  public static PaymentAttempt Create(
    Guid donationId,
    string stripeCheckoutSessionId,
    decimal amount,
    DateTime nowUtc)
{
    var money = Money.Create(amount, DomainDefaults.Currency);

    if (money.IsZero)
        throw new DomainException("Validation.Failed", "Payment attempt amount must be greater than zero.");

    return new PaymentAttempt
    {
        Id = Guid.NewGuid(),
        DonationId = donationId,
        StripeCheckoutSessionId = stripeCheckoutSessionId,
        Amount = money.Amount,
        Status = PaymentAttemptStatus.Created,
        CreatedAt = nowUtc,
        UpdatedAt = nowUtc
    };
}
    public void MarkSucceeded(string stripePaymentIntentId, DateTime nowUtc)
    {
        _EnsureNotFinalState();

        StripePaymentIntentId = stripePaymentIntentId;
        Status = PaymentAttemptStatus.Succeeded;
        UpdatedAt = nowUtc;
    }

    public void MarkFailed(string failureCode, DateTime nowUtc)
    {
        _EnsureNotFinalState();
        
        FailureCode = failureCode;
        Status = PaymentAttemptStatus.Failed;
        UpdatedAt = nowUtc;
    }

    public void MarkExpired(DateTime nowUtc)
    {
        _EnsureNotFinalState();

        Status = PaymentAttemptStatus.Expired;
        UpdatedAt = nowUtc;
    }

    private void _EnsureNotFinalState()
    {
        if (Status is not PaymentAttemptStatus.Created)
            throw new DomainException("PaymentAttempt.InvalidState", "A final state (Succeeded, Failed, Expired) cannot change.");
    }
}