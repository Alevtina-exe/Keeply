namespace Keeply.Core.Entities;

public class InventoryItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ProductId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;

    public DateTime? ManufacturedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    public double InitialQuantity { get; set; }
    public double CurrentQuantity { get; set; }

    public double LeftPercent
    {
        get
        {
            if (InitialQuantity <= 0) return 0;
            var percent = CurrentQuantity / InitialQuantity;
            return Math.Round(percent, 2);
        }
    }

    public Product? Product { get; set; }

    public int? DaysUntilExpiry => ExpiresAt.HasValue
    ? (ExpiresAt.Value.Date - DateTime.Now.Date).Days
    : null;

    public string ExpiryStatus => DaysUntilExpiry switch
    {
        null => string.Empty,
        < 0 => "Срок истек",
        0 => "Истекает сегодня",
        _ => $"Срок годности истекает\nчерез {DaysUntilExpiry} дн."
    };
}