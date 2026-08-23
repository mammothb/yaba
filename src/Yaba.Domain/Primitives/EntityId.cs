namespace Yaba.Domain.Primitives;

/// <summary>
/// Typed string identity for Yaba entities (e.g. "Payee/Transfer:Account/…", "MB/2026-08",
/// "MasterCategory/__Hidden__"). Wraps string for type safety while preserving id format.
/// </summary>
public readonly record struct EntityId(string Value) : IComparable<EntityId>
{
    public bool IsEmpty => string.IsNullOrEmpty(Value);

    public int CompareTo(EntityId other) =>
        string.Compare(Value, other.Value, StringComparison.Ordinal);

    public override string ToString() => Value;

    public static implicit operator string(EntityId id) => id.Value;

    public static implicit operator EntityId(string value) => new(value);

    public static EntityId New() => new(Guid.NewGuid().ToString("N"));

    public static readonly EntityId Empty = new(string.Empty);
}
