namespace GrowthOS.Missions.Domain;

public sealed class FoundationProbe
{
    private FoundationProbe()
    {
    }

    public FoundationProbe(Guid id, string message)
    {
        Id = id;
        Message = string.IsNullOrWhiteSpace(message)
            ? throw new ArgumentException("Foundation probe message is required.", nameof(message))
            : message;
    }

    public Guid Id { get; private set; }

    public string Message { get; private set; } = string.Empty;
}
