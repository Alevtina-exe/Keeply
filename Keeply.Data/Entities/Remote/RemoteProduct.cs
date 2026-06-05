using Supabase.Postgrest.Models;
using Supabase.Postgrest.Attributes;

namespace Keeply.Data.Entities.Remote;

[Table("products")]
public class RemoteProduct : BaseModel
{
    [PrimaryKey("id", shouldInsert: true)] 
    public string Id { get; set; } = null!;

    [Column("name")]
    public string Name { get; set; } = null!;

    [Column("brand")]
    public string? Brand { get; set; }

    [Column("image_url")]
    public string? ImageUrl { get; set; }

    [Column("measure")]
    public string Measure { get; set; } = null!;
}

