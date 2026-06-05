using Keeply.Core.Enums;
using SQLite;

namespace Keeply.Data.Entities.Local;

[Table("Products")]
public class LocalProduct
{
    [PrimaryKey]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? ImageUrl { get; set; }
    public Measure Measure { get; set; } = Measure.Pieces;
}

