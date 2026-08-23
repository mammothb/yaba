namespace Yaba.Domain.Primitives;

/// <summary>
/// Money stored as long cents (e.g. $12.34 = 1234). Always whole cents, never float.
/// Keep as long to avoid decimal/double drift; all budget math operates in cents.
/// </summary>
public readonly record struct Money(long Cents) : IComparable<Money>
{
    public static readonly Money Zero = new(0);

    public static Money FromCents(long cents) => new(cents);

    public static Money FromDecimal(decimal value) =>
        new((long)Math.Round(value * 100m, MidpointRounding.AwayFromZero));

    public static Money FromDollars(decimal dollars) => FromDecimal(dollars);

    public decimal ToDecimal() => Cents / 100m;

    public double ToDouble() => Cents / 100.0;

    public Money Abs() => new(Math.Abs(Cents));

    public Money Negate() => new(-Cents);

    public bool IsNegative => Cents < 0;
    public bool IsPositive => Cents > 0;
    public bool IsZero => Cents == 0;

    public int CompareTo(Money other) => Cents.CompareTo(other.Cents);

    public static Money operator +(Money a, Money b) => new(a.Cents + b.Cents);

    public static Money operator -(Money a, Money b) => new(a.Cents - b.Cents);

    public static Money operator -(Money a) => new(-a.Cents);

    public static Money operator *(Money a, long factor) => new(a.Cents * factor);

    public static Money operator /(Money a, long divisor) => new(a.Cents / divisor);

    public static bool operator <(Money a, Money b) => a.Cents < b.Cents;

    public static bool operator >(Money a, Money b) => a.Cents > b.Cents;

    public static bool operator <=(Money a, Money b) => a.Cents <= b.Cents;

    public static bool operator >=(Money a, Money b) => a.Cents >= b.Cents;

    public override string ToString() => $"{Cents / 100m:F2}";
}
