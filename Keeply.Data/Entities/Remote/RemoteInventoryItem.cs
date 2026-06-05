using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;

namespace Keeply.Data.Entities.Remote;

[Table("inventory_items")]
public class RemoteInventoryItem : BaseModel
{
    [PrimaryKey("id", shouldInsert: true)]
    public string Id { get; set; } = null!;

    [Column("user_id")]
    public string UserId { get; set; } = null!;

    [Column("product_id")]
    public string ProductId { get; set; } = null!;

    [Column("manufactured_at")]
    public DateTime? ManufacturedAt { get; set; }

    [Column("expires_at")]
    public DateTime? ExpiresAt { get; set; }

    [Column("initial_quantity")]
    public double InitialQuantity { get; set; }

    [Column("current_quantity")]
    public double CurrentQuantity { get; set; }

}