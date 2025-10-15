using blockedcountry.Repositries.Interface;

public class TemporalBlockCleanupService : BackgroundService
{
    private readonly ICountryServices countryServices;
    private readonly ILogger<TemporalBlockCleanupService> logger;

    public TemporalBlockCleanupService(ICountryServices countryServices, ILogger<TemporalBlockCleanupService> logger)
    {
        this.countryServices = countryServices;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                countryServices.CleanupExpiredTemporalBlocks();
                logger.LogInformation("Expired temporal blocks cleaned at {time}", DateTime.Now);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error cleaning temporal blocks.");
            }

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }
}
