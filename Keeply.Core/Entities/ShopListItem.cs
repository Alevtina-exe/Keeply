namespace Keeply.Core.Entities
{
    public class ShopListItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ProductId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;

        public Product? Product {  get; set; }

        public double Amount { get; set; }
        public bool IsChecked { get; set; } = false; 
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
        
    }
}
