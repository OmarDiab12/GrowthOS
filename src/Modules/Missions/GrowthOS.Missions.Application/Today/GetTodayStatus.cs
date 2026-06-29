using MediatR;

namespace GrowthOS.Missions.Application.Today;

public sealed record GetTodayStatusQuery : IRequest<TodayStatusDto>;

public sealed record TodayStatusDto(string Message);

public interface ITodayStatusRepository
{
    Task<string> GetStatusMessageAsync(CancellationToken cancellationToken);
}

public sealed class GetTodayStatusHandler : IRequestHandler<GetTodayStatusQuery, TodayStatusDto>
{
    private readonly ITodayStatusRepository _repository;

    public GetTodayStatusHandler(ITodayStatusRepository repository)
    {
        _repository = repository;
    }

    public async Task<TodayStatusDto> Handle(GetTodayStatusQuery request, CancellationToken cancellationToken)
    {
        var message = await _repository.GetStatusMessageAsync(cancellationToken);
        return new TodayStatusDto(message);
    }
}
