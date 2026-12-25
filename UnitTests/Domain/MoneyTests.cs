using Domain.ValueObjects;
using FluentAssertions;

namespace UnitTests.Domain;

public class MoneyTests
{
    [Fact]
    public void Equals_SameAmountAndCurrency_AreEqual()
    {
        var a = Money.Create(10m, "usd");
        var b = Money.Create(10m, "USD");

        (a == b).Should().BeTrue();
    }

    [Fact]
    public void Add_DifferentCurrencies_Throws()
    {
        var usd = Money.Create(10m, "USD");
        var eur = Money.Create(10m, "EUR");

        var act = () => usd.Add(eur);

        act.Should().Throw<Exception>();
    }
}