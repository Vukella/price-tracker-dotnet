using AutomationService.Models;
using Microsoft.Playwright;

namespace AutomationService.Services;

public class ScraperService
{
    private readonly ILogger<ScraperService> _logger;
    private readonly ProductRepository _repo;

    public ScraperService(ILogger<ScraperService> logger, ProductRepository repo)
    {
        _logger = logger;
        _repo = repo;
    }

    public async Task ScrapeAllAsync(List<Product> products)
    {
        if (products.Count == 0) return;

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true,
            Args = ["--no-sandbox", "--disable-dev-shm-usage"]
        });

        foreach (var product in products)
        {
            await ScrapeProductAsync(browser, product);
        }
    }

    private async Task ScrapeProductAsync(IBrowser browser, Product product)
    {
        try
        {
            _logger.LogInformation("Scraping {Name} at {Url}", product.Name, product.Url);

            var page = await browser.NewPageAsync();
            await page.GotoAsync(product.Url, new PageGotoOptions
            {
                WaitUntil = WaitUntilState.NetworkIdle,
                Timeout = 30_000
            });

            // Try to find the price element
            var priceText = await page.Locator("[itemprop='price']")
                .First
                .InnerTextAsync(new LocatorInnerTextOptions { Timeout = 5_000 });

            var price = ParsePrice(priceText);
            if (price.HasValue)
            {
                _repo.UpdatePrice(product.Id, price.Value);
                _logger.LogInformation("Price for {Name}: {Price} RSD", product.Name, price.Value);
            }
            else
            {
                _logger.LogWarning("Could not parse price for {Name}: '{PriceText}'", product.Name, priceText);
            }

            await page.CloseAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to scrape {Name}", product.Name);
        }
    }

    private static decimal? ParsePrice(string text)
    {
        // Remove currency, dots (thousands separator), replace comma with dot
        var cleaned = text
            .Replace("RSD", "")
            .Replace("rsd", "")
            .Replace(".", "")
            .Replace(",", ".")
            .Trim();

        // Take only the first number if multiple found
        var firstNumber = new string(cleaned.TakeWhile(c => char.IsDigit(c) || c == '.').ToArray());

        if (decimal.TryParse(firstNumber, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var price))
            return price;

        return null;
    }
}