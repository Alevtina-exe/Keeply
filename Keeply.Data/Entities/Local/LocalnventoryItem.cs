using SQLite;
namespace Keeply.Data.Entities.Local;

[Table("InventoryItems")]
public class LocalInventoryItem
{
    [PrimaryKey]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string ProductId { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;

    public DateTime? ManufacturedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }

    public double InitialQuantity { get; set; }
    public double CurrentQuantity { get; set; }
    public double LeftPercent { get; set; } 

    // КРИТИЧЕСКИ ВАЖНЫЕ ПОЛЯ ДЛЯ ОФФЛАЙНА
    public bool IsSynced { get; set; } = false; // Отправлено ли в Supabase?
    public bool IsDeletedLocal { get; set; } = false; // Удалено ли оффлайн? (чтобы удалить на сервере позже)
}