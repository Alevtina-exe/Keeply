using Keeply.Core.Interfaces.Services;
namespace Keeply.UI.Services;
public class MauiFileService : IFileService
{
    public string GetDatabasePath(string fileName)
        => Path.Combine(FileSystem.AppDataDirectory, fileName);
}