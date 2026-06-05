using System;
using System.Collections.Generic;
using System.Text;

namespace Keeply.Core.Interfaces.Services
{
    public interface INetworkService
    {
        bool IsConnected { get; }
    }
}
