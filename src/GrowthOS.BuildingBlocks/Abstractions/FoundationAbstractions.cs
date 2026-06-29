using GrowthOS.SharedKernel;

namespace GrowthOS.BuildingBlocks.Abstractions;

public interface ICurrentUser
{
    string? UserId { get; }

    bool IsAuthenticated { get; }
}

public interface IDateTimeProvider
{
    DateTimeOffset UtcNow { get; }
}

public interface IFileStorage
{
    Task<string> SaveAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken);
}

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}

public interface INotificationPublisher
{
    Task PublishAsync(NotificationMessage message, CancellationToken cancellationToken);
}

public interface IBackgroundJobScheduler
{
    string Enqueue<TJob>(string jobName)
        where TJob : class;
}

public interface IAiProvider
{
    Task<AiProviderResponse> ExecuteAsync(AiProviderRequest request, CancellationToken cancellationToken);
}

public interface IOutbox
{
    Task AddAsync(IDomainEvent domainEvent, CancellationToken cancellationToken);
}

public sealed record EmailMessage(string To, string Subject, string Body);

public sealed record NotificationMessage(string UserId, string Title, string Body);

public sealed record AiProviderRequest(string Operation, object Context);

public sealed record AiProviderResponse(string Content, string Provider, string Model);
