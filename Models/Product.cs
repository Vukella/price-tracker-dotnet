namespace AutomationService.Models;

public class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public decimal? CurrentPrice { get; set; }
    public DateTime? LastChecked { get; set; }
    public List<PriceRecord> PriceHistory { get; set; } = [];
}

public class PriceRecord
{
    public decimal Price { get; set; }
    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
}