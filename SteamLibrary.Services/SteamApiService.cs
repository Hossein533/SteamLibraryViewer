using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using SteamLibrary.Core.Models;
using SteamLibrary.Core.Interfaces;

namespace SteamLibrary.Services
{
   public class SteamApiService : ISteamApiService
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        public SteamApiService(string apiKey, HttpClient httpClient)
        {
            _apiKey = apiKey;
            _httpClient = httpClient;
        }

        public async Task<PlayerSummary?> GetPlayerSummaryAsync(string steamId)
        {
            var url = $"http://api.steampowered.com/ISteamUser/GetPlayerSummaries/v2/?key={_apiKey}&steamids={steamId}";
            var response = await _httpClient.GetStringAsync(url);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var result = JsonSerializer.Deserialize<PlayerSummaryResponse>(response, options);

            return result?.Response.Players.FirstOrDefault();
        }

        public async Task<List<GameDto>> GetOwnedGamesAsync(string steamId)
        {

            if (string.IsNullOrWhiteSpace(steamId))
                throw new ArgumentException("SteamId cannot be empty.", nameof(steamId));

            if (!ulong.TryParse(steamId, out _))
                throw new ArgumentException("SteamId must be a valid 64-bit numeric ID.", nameof(steamId));

            try
            {
                var url = $"https://api.steampowered.com/IPlayerService/GetOwnedGames/v1/?" +
                          $"key={_apiKey}&steamid={steamId}&include_appinfo=true&format=json";

                var response = await _httpClient.GetStringAsync(url);

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var result = JsonSerializer.Deserialize<SteamGameRoot>(response, options);
                return result?.Response?.Games ?? new List<GameDto>();
            }
            catch (HttpRequestException) 
            {
                throw; // handled in the controller.
            }
            catch (Exception) 
            {
                throw; // handled in the controller.
            }
        }

        // Fetch detailed info for a single game from Steam
        public async Task<SteamAppDetailsData> GetGameDetailsAsync(int appId)
        {
            var url = $"https://store.steampowered.com/api/appdetails?appids={appId}";
            var response = await _httpClient.GetStringAsync(url);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var wrapper = JsonSerializer.Deserialize<Dictionary<string, SteamAppDetailsRoot>>(response, options);

            if (wrapper != null &&
                wrapper.TryGetValue(appId.ToString(), out var details) &&
                details.Success &&
                details.Data != null)
            {
                return details.Data; // Return DTO only
            }

            return null; // or throw exception if you want
        }
    }
}