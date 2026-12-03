namespace AutomationService.Services;

public class ScheduledScraperWorker : BackgroundService
{
    private readonly ILogger<ScheduledScraperWorker> _logger;
    private readonly ScraperService _scraper;
    private readonly ProductRepository _repo;
    private readonly TimeSpan _interval = TimeSpan.FromMinutes(30);

    public ScheduledScraperWorker(
        ILogger<ScheduledScraperWorker> logger,
        ScraperService scraper,
        ProductRepository repo)
    {
        _logger = logger;
        _scraper = scraper;
        _repo = repo;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Scheduled scraper started. Interval: {Interval}", _interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var products = _repo.GetAll();
                if (products.Count > 0)
                {
                    _logger.LogInformation("Running scheduled scrape for {Count} product(s)", products.Count);
                    await _scraper.ScrapeAllAsync(products);
                }
                else
                {
                    _logger.LogInformation("No products to scrape yet");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Scheduled scrape failed");
            }

            await Task.Delay(_interval, stoppingToken);
        }
    }
}