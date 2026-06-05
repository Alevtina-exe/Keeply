using Keeply.Core.Enums;

namespace Keeply.Core.Entities;

public class Product
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? ImageUrl { get; set; }
    public Measure Measure { get; set; } = Measure.Pieces;

    public Product() { }

    public Product(string name, Measure measure = Measure.Pieces, string ? brand = null, string? imageUrl = null)
    {
        Name = name;
        Brand = brand;
        ImageUrl = imageUrl;
        Measure = measure;
    }
}