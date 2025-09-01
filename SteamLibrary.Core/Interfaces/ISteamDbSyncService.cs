using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SteamLibrary.Core.Interfaces
{
    public interface ISteamDbSyncService
    {
        Task SyncOwnedGamesAsync(string steamId);
    }
}
