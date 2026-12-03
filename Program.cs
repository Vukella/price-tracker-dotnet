using AutomationService.Models;
using AutomationService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ProductRepository>();
builder.Services.AddSingleton<ScraperService>();
builder.Services.AddHostedService<ScheduledScraperWorker>();

var app = builder.Build();

// Add a product to track
app.MapPost("/products", (ProductRepository repo, AddProductRequest request) =>
{
    var product = repo.Add(request.Url, request.Name);
    return Results.Created($"/products/{product.Id}", product);
});

// List all products with latest price
app.MapGet("/products", (ProductRepository repo) =>
    Results.Ok(repo.GetAll()));

// Trigger immediate scrape
app.MapPost("/scrape", async (ScraperService scraper, ProductRepository repo) =>
{
    await scraper.ScrapeAllAsync(repo.GetAll());
    return Results.Ok(new { message = "Scrape complete" });
});

// Price history for one product
app.MapGet("/products/{id}/history", (ProductRepository repo, Guid id) =>
{
    var product = repo.GetById(id);
    if (product is null) return Results.NotFound();
    return Results.Ok(product.PriceHistory);
});

app.Run();

public record AddProductRequest(string Url, string Name);