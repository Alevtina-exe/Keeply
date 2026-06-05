using Keeply.Core.Interfaces.Services;

namespace Keeply.UI.Services;

public class MauiNetworkService : INetworkService
{
    public bool IsConnected => Connectivity.Current.NetworkAccess == NetworkAccess.Internet;
}