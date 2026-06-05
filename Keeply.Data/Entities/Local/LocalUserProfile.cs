using SQLite;

namespace Keeply.Data.Entities.Local;

public class LocalUserProfile
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Username { get; set; }
    [Indexed(Unique = true)]
    public string Email { get; set; }
    public string Password { get; set; }
}