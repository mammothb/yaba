namespace Yaba.Domain.Primitives;

/// <summary>
/// Calendar date without time or timezone. Stored as DateOnly (UTC semantics, no DST).
/// Month is 0-based externally (January = 0) for legacy compat; DateOnly interop is 1-based.
/// </summary>
public sealed class DateWithoutTime : IComparable<DateWithoutTime>, IEquatable<DateWithoutTime>
{
    public const int LessThan = -1;
    public const int EqualTo = 0;
    public const int GreaterThan = 1;

    private readonly DateOnly _date;

    public DateWithoutTime(int year = -1, int month = 0, int day = 1)
    {
        if (year == -1)
        {
            var now = DateOnly.FromDateTime(DateTime.Now);
            _date = now;
            return;
        }

        if (year < 100)
        {
            year = year < 70 ? year + 2000 : year + 1900;
        }

        // AS3: new Date(year, month, date) where month is 0-based
        _date = new DateOnly(year, month + 1, day);
    }

    private DateWithoutTime(DateOnly date) => _date = date;

    public int Year => _date.Year;
    public int Month => _date.Month - 1; // expose 0-based like AS3
    public int Date => _date.Day;

    public static DateWithoutTime Today() => new(DateOnly.FromDateTime(DateTime.Now));

    public static DateWithoutTime Yesterday() => AddDays(Today(), -1);

    public static DateWithoutTime Tomorrow() => AddDays(Today(), 1);

    public static DateWithoutTime FromDate(DateTime date) => new(DateOnly.FromDateTime(date));

    public static DateWithoutTime FromDateOnly(DateOnly date) => new(date);

    public DateOnly ToDateOnly() => _date;

    public DateTime ToDateTime() => _date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

    public static DateWithoutTime AddDays(DateWithoutTime d, int days) =>
        new(d._date.AddDays(days));

    public static DateWithoutTime AddMonths(DateWithoutTime d, int months)
    {
        var result = new DateWithoutTime(d.Year, d.Month, 1);
        DateOnly tmp = result._date.AddMonths(months);
        int lastDayOfNewMonth = DateTime.DaysInMonth(tmp.Year, tmp.Month);
        int day = Math.Min(d.Date, lastDayOfNewMonth);
        return new DateWithoutTime(tmp.Year, tmp.Month - 1, day);
    }

    public static DateWithoutTime AddYears(DateWithoutTime d, int years) =>
        AddMonths(d, years * 12);

    public static DateWithoutTime GetLastOfMonth(DateWithoutTime d)
    {
        int lastDay = DateTime.DaysInMonth(d.Year, d.Month + 1);
        return new DateWithoutTime(d.Year, d.Month, lastDay);
    }

    public static bool Equals(DateWithoutTime? a, DateWithoutTime? b)
    {
        if (a is null)
        {
            return b is null;
        }
        if (b is null)
        {
            return false;
        }
        return a.Equals(b);
    }

    public int CompareTo(DateWithoutTime? other)
    {
        if (other is null)
        {
            return 1;
        }
        return _date.CompareTo(other._date);
    }

    public int CompareByMonth(DateWithoutTime other)
    {
        int y = Year.CompareTo(other.Year);
        if (y != 0)
        {
            return y;
        }
        return Month.CompareTo(other.Month);
    }

    public bool EqualByMonth(DateWithoutTime other) => CompareByMonth(other) == 0;

    public bool Equals(DateWithoutTime? other) => other is not null && _date.Equals(other._date);

    public override bool Equals(object? obj) => obj is DateWithoutTime d && Equals(d);

    public override int GetHashCode() => _date.GetHashCode();

    public bool IsOnOrBefore(DateWithoutTime other) => CompareTo(other) <= 0;

    public bool IsBefore(DateWithoutTime other) => CompareTo(other) < 0;

    public bool IsOnOrAfter(DateWithoutTime other) => CompareTo(other) >= 0;

    public bool IsAfter(DateWithoutTime other) => CompareTo(other) > 0;

    public DateWithoutTime Clone() => new(_date);

    /// <summary>YYYY-MM (e.g. 2026-08), used for MCB/MMB id creation.</summary>
    public string ToMonthOnlyString() => $"{Year:D4}-{Month + 1:D2}";

    /// <summary>YYYY-MM-DD (e.g. 2026-08-23), standard serialization.</summary>
    public string ToStandardSerializationFormatString() => $"{Year:D4}-{Month + 1:D2}-{Date:D2}";

    public override string ToString() => ToStandardSerializationFormatString();

    public static DateWithoutTime? TryParse(string? input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return null;
        }
        // Mirrors DateWithoutTime.parse in AS3 — expects YYYY-MM-DD primarily.
        if (DateOnly.TryParse(input, out DateOnly parsed))
        {
            return new DateWithoutTime(parsed);
        }

        return null;
    }

    public static DateWithoutTime Parse(string input) =>
        TryParse(input) ?? throw new FormatException($"Cannot parse DateWithoutTime: '{input}'");

    public static implicit operator DateOnly(DateWithoutTime d) => d._date;
}
