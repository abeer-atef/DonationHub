using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities;

public class PaymentAttempt
{

    public Guid Id { get; private set; }
    public Guid DonationId { get; private set; }

    public string StripeCheckoutSessionId { get; private set; } = default!;
    public string? StripePaymentIntentId { get; private set; }

    public decimal Amount { get; private set; }
    public PaymentAttemptStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public string? FailureCode { get; private set; }

    private PaymentAttempt() { }

    public static PaymentAttempt Create(Guid donationId, string stripeCheckoutSessionId, decimal amount)
    {
        if (amount <= 0)
            throw new DomainException("PaymentAttempt.InvalidAmount", "Payment attempt amount must be positive.");

        return new PaymentAttempt
        {
            Id = Guid.NewGuid(),
            DonationId = donationId,
            StripeCheckoutSessionId = stripeCheckoutSessionId,
            Amount = amount,
            Status = PaymentAttemptStatus.Created,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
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