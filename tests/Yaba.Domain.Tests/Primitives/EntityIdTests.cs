using Yaba.Domain.Primitives;

namespace Yaba.Domain.Tests.Primitives;

[Trait("Category", "Primitives")]
public class EntityIdTests
{
    [Fact]
    public void EntityId_ImplicitConversion()
    {
        EntityId id = "MasterCategory/__Hidden__";
        string s = id;
        Assert.Equal("MasterCategory/__Hidden__", s);
    }

    [Fact]
    public void EntityId_Empty()
    {
        Assert.True(EntityId.Empty.IsEmpty);
        Assert.False(((EntityId)"x").IsEmpty);
    }

    [Fact]
    public void EntityId_EqualityAndHash()
    {
        EntityId a = "x";
        EntityId b = "x";
        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void EntityId_Compare()
    {
        Assert.True(((EntityId)"a").CompareTo("b") < 0);
    }
}
