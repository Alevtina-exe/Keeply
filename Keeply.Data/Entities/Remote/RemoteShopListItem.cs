using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Keeply.Data.Entities.Remote
{
    [Table("shoplist_items")]
    public class RemoteShopListItem : BaseModel
    {
        [PrimaryKey("id", shouldInsert: true)]
        public string Id { get; set; } = null!;

        [Column("user_id")]
        public string UserId { get; set; } = null!;

        [Column("product_id")]
        public string ProductId { get; set; } = null!;

        [Column("is_checked")]
        public bool IsChecked { get; set; } = false;

        [Column("amount")]
        public double Amount { get; set; }

        [Column("added_at")]
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
