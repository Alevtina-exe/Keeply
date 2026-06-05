using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Keeply.Data.Entities.Remote;

[Table("profiles")]
public class RemoteUserProfile : BaseModel
{
    [PrimaryKey("id", false)]
    public string Id { get; set; }

    [Column("username")]
    public string Username { get; set; }

    [Column("avatar_url")]
    public string AvatarUrl { get; set; }

    [Column("email")]
    public string Email { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

}