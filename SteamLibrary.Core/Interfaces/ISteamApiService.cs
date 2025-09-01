using SteamLibrary.Core.Models;

namespace SteamLibrary.Core.Interfaces
{
    public interface ISteamApiService
    {
        public Task<PlayerSummary?> GetPlayerSummaryAsync(string steamId);
        public Task<List<GameDto>> GetOwnedGamesAsync(string steamId);

        public Task<SteamAppDetailsData> GetGameDetailsAsync(int appId);
    }
}
