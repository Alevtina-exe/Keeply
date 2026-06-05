using SQLite;

namespace Keeply.Data.Entities.Local
{
    [Table("ShopListItems")]
    public class LocalShopListItem
    {
        [PrimaryKey]
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ProductId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public double Amount { get; set; }
        public bool IsChecked { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        public bool IsSynced { get; set; } = false; 
        public bool IsDeletedLocal { get; set; } = false;
    }
}
