using GrowthOS.BuildingBlocks.Abstractions;
using GrowthOS.SharedKernel;

namespace GrowthOS.ArchitectureTests;

public sealed class FoundationArchitectureTests
{
    [Fact]
    public void BuildingBlocks_ExposeRequiredSprintZeroAbstractions()
    {
        Assert.True(typeof(ICurrentUser).IsInterface);
        Assert.True(typeof(IDateTimeProvider).IsInterface);
        Assert.True(typeof(IAiProvider).IsInterface);
        Assert.True(typeof(IOutbox).IsInterface);
    }

    [Fact]
    public void SharedKernel_ExposesDomainEventPrimitive()
    {
        Assert.True(typeof(IDomainEvent).IsInterface);
    }
}
