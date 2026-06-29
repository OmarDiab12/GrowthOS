namespace GrowthOS.BuildingBlocks.Messaging;

public sealed class OutboxMessage
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public string Type { get; init; } = string.Empty;

    public string Payload { get; init; } = string.Empty;

    public DateTimeOffset OccurredAt { get; init; }

    public DateTimeOffset? ProcessedAt { get; set; }
}
