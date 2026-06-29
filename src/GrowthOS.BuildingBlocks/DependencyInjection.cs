using FluentValidation;
using GrowthOS.BuildingBlocks.Abstractions;
using GrowthOS.BuildingBlocks.Messaging;
using GrowthOS.BuildingBlocks.Pipeline;
using GrowthOS.SharedKernel;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace GrowthOS.BuildingBlocks;

public static class DependencyInjection
{
    public static IServiceCollection AddBuildingBlocks(this IServiceCollection services)
    {
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));

        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddScoped<IOutbox, NoOpOutbox>();
        services.AddScoped<IFileStorage, NotConfiguredFileStorage>();
        services.AddScoped<IEmailSender, NotConfiguredEmailSender>();
        services.AddScoped<Abstractions.INotificationPublisher, NotConfiguredNotificationPublisher>();
        services.AddScoped<IBackgroundJobScheduler, NotConfiguredBackgroundJobScheduler>();
        services.AddScoped<IAiProvider, NotConfiguredAiProvider>();

        return services;
    }
}

internal sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

internal sealed class NoOpOutbox : IOutbox
{
    public Task AddAsync(IDomainEvent domainEvent, CancellationToken cancellationToken) => Task.CompletedTask;
}

internal sealed class NotConfiguredFileStorage : IFileStorage
{
    public Task<string> SaveAsync(Stream content, string fileName, string contentType, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("File storage is an abstraction in Sprint 0 and has no configured implementation.");
    }
}

internal sealed class NotConfiguredEmailSender : IEmailSender
{
    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Email is an abstraction in Sprint 0 and has no configured implementation.");
    }
}

internal sealed class NotConfiguredNotificationPublisher : Abstractions.INotificationPublisher
{
    public Task PublishAsync(NotificationMessage message, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("Notifications are an abstraction in Sprint 0 and have no configured implementation.");
    }
}

internal sealed class NotConfiguredBackgroundJobScheduler : IBackgroundJobScheduler
{
    public string Enqueue<TJob>(string jobName)
        where TJob : class
    {
        throw new NotSupportedException("Background jobs are an abstraction in Sprint 0 and have no configured implementation.");
    }
}

internal sealed class NotConfiguredAiProvider : IAiProvider
{
    public Task<AiProviderResponse> ExecuteAsync(AiProviderRequest request, CancellationToken cancellationToken)
    {
        throw new NotSupportedException("AI providers are an abstraction in Sprint 0 and have no configured implementation.");
    }
}
