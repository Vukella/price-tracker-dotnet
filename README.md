# Price Tracker — .NET 8 + Playwright + Docker

A demo automation service that tracks product prices from e-commerce websites using browser automation. Built with ASP.NET Minimal API, Microsoft Playwright, and Docker.

## What it does

- Accepts product URLs to track
- Scrapes current prices using headless Chromium via Playwright
- Stores price history in memory
- Runs a background worker that re-scrapes all tracked products every 30 minutes
- Exposes a REST API to manage products and trigger scrapes on demand

## Tech stack

- **.NET 8** — ASP.NET Minimal API
- **Microsoft.Playwright** — headless browser automation (Chromium)
- **BackgroundService** — scheduled scraping worker
- **Docker** — containerized with the official Playwright .NET image

## API endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `POST` | `/products` | Add a product to track |
| `GET` | `/products` | List all tracked products with current prices |
| `POST` | `/scrape` | Trigger an immediate scrape of all products |
| `GET` | `/products/{id}/history` | Get full price history for a product |

## Run locally

**Prerequisites:** .NET 8 SDK, Playwright CLI

```bash
# Install dependencies
dotnet restore

# Install Playwright browsers
dotnet tool install --global Microsoft.Playwright.CLI
playwright install chromium

# Run
dotnet run
```

The API will be available at `http://localhost:{port}` (port shown in terminal output).

## Run with Docker

```bash
docker build -t price-tracker .
docker run -p 8090:8080 price-tracker
```

API available at `http://localhost:8090`.

## Example usage

```bash
# Add a product
curl -X POST http://localhost:8090/products \
  -H "Content-Type: application/json" \
  -d '{"name": "ASUS 27 VA27AQSE Monitor", "url": "https://gigatron.rs/proizvod/asus-27-va27aqse-ips-4711387984925"}'

# Trigger a scrape
curl -X POST http://localhost:8090/scrape

# Check current price and history
curl http://localhost:8090/products
```

## Project structure

```
AutomationService/
├── Models/
│   └── Product.cs              # Product and PriceRecord models
├── Services/
│   ├── ProductRepository.cs    # Thread-safe in-memory store
│   ├── ScraperService.cs       # Playwright scraping logic
│   └── ScheduledScraperWorker.cs  # Background worker (30-min interval)
├── Program.cs                  # API endpoints and DI setup
└── Dockerfile                  # Multi-stage build with Playwright image
```

## Notes

- Price data is stored in memory — it resets on container restart. A production version would use a database (e.g. PostgreSQL or SQLite).
- The scraper targets `[itemprop="price"]` for structured data markup. Sites without this would need a custom selector.
- The Docker image uses `mcr.microsoft.com/playwright/dotnet` as the runtime base, which includes all Chromium system dependencies out of the box.