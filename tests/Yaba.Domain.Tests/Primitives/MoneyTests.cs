using Yaba.Domain.Primitives;

namespace Yaba.Domain.Tests.Primitives;

[Trait("Category", "Primitives")]
public class MoneyTests
{
    [Fact]
    public void FromDecimal_RoundTrip()
    {
        var m = Money.FromDecimal(12.34m);
        Assert.Equal(1234, m.Cents);
        Assert.Equal(12.34m, m.ToDecimal());
    }

    [Fact]
    public void FromDecimal_Negative()
    {
        var m = Money.FromDecimal(-5.00m);
        Assert.Equal(-500, m.Cents);
        Assert.True(m.IsNegative);
    }

    [Fact]
    public void FromDecimal_Rounding_AwayFromZero()
    {
        // 1.005 dollars = 100.5 cents → 101 with AwayFromZero
        var m = Money.FromDecimal(1.005m);
        Assert.Equal(101, m.Cents);
    }

    [Fact]
    public void Operators_Add_Sub()
    {
        var a = new Money(100);
        var b = new Money(250);
        Assert.Equal(new Money(350), a + b);
        Assert.Equal(new Money(-150), a - b);
        Assert.Equal(new Money(-100), -a);
    }

    [Fact]
    public void Zero_IsZero()
    {
        Assert.True(Money.Zero.IsZero);
        Assert.Equal(0, Money.Zero.Cents);
    }

    [Fact]
    public void Abs_Negate()
    {
        var m = new Money(-500);
        Assert.Equal(new Money(500), m.Abs());
        Assert.Equal(new Money(500), m.Negate());
    }

    [Fact]
    public void Comparison()
    {
        Assert.True(new Money(100) < new Money(200));
        Assert.True(new Money(200) > new Money(100));
        Assert.True(new Money(100) <= new Money(100));
        Assert.True(new Money(100) >= new Money(100));
    }

    [Fact]
    public void ToString_FormatsTwoDecimals()
    {
        Assert.Equal("12.34", new Money(1234).ToString());
        Assert.Equal("-5.00", new Money(-500).ToString());
    }

    [Theory]
    [InlineData(0.00, 0)]
    [InlineData(0.01, 1)]
    [InlineData(1.00, 100)]
    [InlineData(99.99, 9999)]
    [InlineData(-12.34, -1234)]
    public void FromDecimal_Theory(decimal dollars, long expectedCents)
    {
        Assert.Equal(expectedCents, Money.FromDecimal(dollars).Cents);
    }
}
