using GrowthOS.Missions.Application.Today;
using GrowthOS.Missions.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GrowthOS.Missions.Infrastructure.Today;

internal sealed class EfTodayStatusRepository : ITodayStatusRepository
{
    private const string FallbackMessage = "GrowthOS is running.";

    private readonly MissionsDbContext _dbContext;
    private readonly ILogger<EfTodayStatusRepository> _logger;

    public EfTodayStatusRepository(MissionsDbContext dbContext, ILogger<EfTodayStatusRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<string> GetStatusMessageAsync(CancellationToken cancellationToken)
    {
        try
        {
            return await _dbContext.FoundationProbes
                       .AsNoTracking()
                       .Select(probe => probe.Message)
                       .FirstOrDefaultAsync(cancellationToken)
                   ?? FallbackMessage;
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Foundation database probe could not be read; returning fallback status.");
            return FallbackMessage;
        }
    }
}
