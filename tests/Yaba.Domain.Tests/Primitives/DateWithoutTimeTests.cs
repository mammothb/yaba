using Yaba.Domain.Primitives;

namespace Yaba.Domain.Tests.Primitives;

[Trait("Category", "Primitives")]
public class DateWithoutTimeTests
{
    [Fact]
    public void Construction_MonthIsZeroBased()
    {
        var d = new DateWithoutTime(2026, 0, 15); // January
        Assert.Equal(2026, d.Year);
        Assert.Equal(0, d.Month);
        Assert.Equal(15, d.Date);
    }

    [Fact]
    public void TwoDigitYear_Windowing()
    {
        var d1 = new DateWithoutTime(69, 0, 1);
        Assert.Equal(2069, d1.Year);
        var d2 = new DateWithoutTime(70, 0, 1);
        Assert.Equal(1970, d2.Year);
        var d3 = new DateWithoutTime(99, 0, 1);
        Assert.Equal(1999, d3.Year);
    }

    [Fact]
    public void Today_NotNull()
    {
        var t = DateWithoutTime.Today();
        Assert.NotNull(t);
        Assert.Equal(DateTime.Now.Year, t.Year);
    }

    [Fact]
    public void Equals_SameDate()
    {
        var a = new DateWithoutTime(2026, 7, 23);
        var b = new DateWithoutTime(2026, 7, 23);
        Assert.True(a.Equals(b));
        Assert.True(DateWithoutTime.Equals(a, b));
        Assert.Equal(0, a.CompareTo(b));
    }

    [Fact]
    public void CompareTo_BeforeAfter()
    {
        var a = new DateWithoutTime(2026, 0, 1);
        var b = new DateWithoutTime(2026, 1, 1);
        Assert.True(a.IsBefore(b));
        Assert.True(b.IsAfter(a));
        Assert.True(a.IsOnOrBefore(b));
        Assert.True(b.IsOnOrAfter(a));
    }

    [Fact]
    public void EqualByMonth_SameMonth()
    {
        var a = new DateWithoutTime(2026, 5, 1);
        var b = new DateWithoutTime(2026, 5, 15);
        Assert.True(a.EqualByMonth(b));
        Assert.False(a.Equals(b));
    }

    [Fact]
    public void ToMonthOnlyString_Format()
    {
        var d = new DateWithoutTime(2026, 7, 23);
        Assert.Equal("2026-08", d.ToMonthOnlyString());
    }

    [Fact]
    public void ToStandardSerializationFormatString_Format()
    {
        var d = new DateWithoutTime(2026, 7, 23);
        Assert.Equal("2026-08-23", d.ToStandardSerializationFormatString());
    }

    [Fact]
    public void Clone_EqualButNotSame()
    {
        var a = new DateWithoutTime(2026, 7, 23);
        DateWithoutTime b = a.Clone();
        Assert.True(a.Equals(b));
        Assert.NotSame(a, b);
    }

    [Fact]
    public void AddDays_And_AddMonths()
    {
        var d = new DateWithoutTime(2026, 0, 31);
        var next = DateWithoutTime.AddMonths(d, 1);
        // Jan 31 + 1 month = Feb 28 (or 29 in leap), clamped to last of month
        Assert.Equal(1, next.Month); // February (0-based = 1)
        Assert.True(next.Date <= 29);
    }

    [Fact]
    public void GetLastOfMonth_February()
    {
        var d = new DateWithoutTime(2026, 1, 10); // Feb
        var last = DateWithoutTime.GetLastOfMonth(d);
        Assert.Equal(28, last.Date); // 2026 not leap
    }

    [Fact]
    public void GetLastOfMonth_LeapYear()
    {
        var d = new DateWithoutTime(2024, 1, 10); // Feb leap
        var last = DateWithoutTime.GetLastOfMonth(d);
        Assert.Equal(29, last.Date);
    }

    [Fact]
    public void TryParse_RoundTrip()
    {
        var d = new DateWithoutTime(2026, 7, 23);
        string s = d.ToStandardSerializationFormatString();
        var parsed = DateWithoutTime.TryParse(s);
        Assert.NotNull(parsed);
        Assert.True(d.Equals(parsed));
    }
}
