namespace Yaba.Domain.Ports;

public interface IClock
{
    DateTimeOffset Now { get; }
    DateOnly Today();
}

public sealed class SystemClock : IClock
{
    public DateTimeOffset Now => DateTimeOffset.Now;

    public DateOnly Today() => DateOnly.FromDateTime(DateTime.Now);
}

public sealed class FixedClock : IClock
{
    private readonly DateTimeOffset _now;

    public FixedClock(DateTimeOffset now) => _now = now;

    public DateTimeOffset Now => _now;

    public DateOnly Today() => DateOnly.FromDateTime(_now.DateTime);
}
