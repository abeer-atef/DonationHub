using Domain.Exceptions;

namespace Domain.ValueObjects;

public sealed class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money Zero(string currency) => Create(0, currency);

    public static Money Create(decimal amount, string currency)
    {
        if (amount < 0)
            throw new DomainException("Money.InvalidAmount", "Amount cannot be negative.");

        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
            throw new DomainException("Money.InvalidCurrency", "Currency must be a 3-letter code.");

        return new Money(decimal.Round(amount, 2), currency.ToUpperInvariant());
    }
    public Money Add(Money other)
    {
        EnsureSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    public bool IsGreaterThanOrEqual(Money other)
    {
        EnsureSameCurrency(other);
        return Amount >= other.Amount;
    }

    public bool IsLessThan(Money other)
    {
        EnsureSameCurrency(other);
        return Amount < other.Amount;
    }

    public bool IsZero => Amount == 0;
    private void EnsureSameCurrency(Money other)
    {
        if (Currency != other.Currency)
            throw new DomainException("Money.CurrencyMismatch", "Currencies must match.");
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }


    public override string ToString() => $"{Amount:0.00} {Currency}";
}