using SteamLibrary.Core.Interfaces;
using SteamLibrary.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SteamLibrary.Utils;

namespace SteamLibrary.Services
{
    public class SteamDbSyncService : ISteamDbSyncService
    {
        private readonly ISteamApiService _steamApiService;
        private readonly IGameRepository _repo;

        public SteamDbSyncService(ISteamApiService steamApiService, IGameRepository repo)
        {
            _steamApiService = steamApiService;
            _repo = repo;
        }

        public async Task SyncOwnedGamesAsync(string steamId)
        {
            var ownedGames = await _steamApiService.GetOwnedGamesAsync(steamId);

            foreach (var dto in ownedGames)
            {
                var game = await _repo.GetGameWithDetailsAsync(dto.AppId);

                if (game == null)
                {
                    // New game entirely
                    game = new GameEntity
                    {
                        AppId = dto.AppId,
                        Name = dto.Name,
                        PlaytimeForever = Utility.MinutesToHours(dto.PlaytimeForever),
                        ImgIconUrl = dto.ImgIconUrl,
                        ImgLogoUrl = dto.ImgLogoUrl,
                        HasCommunityVisibleStats = dto.HasCommunityVisibleStats
                    };
                    await _repo.AddGameAsync(game);
                }
                else
                {
                    // Update playtime or name if it changes
                    //game.Name = dto.Name;
                    game.PlaytimeForever = Utility.MinutesToHours(dto.PlaytimeForever);
                    game.HasCommunityVisibleStats = dto.HasCommunityVisibleStats;
                }

               

                if (game.Details == null)
                {
                    var detailsDto = await _steamApiService.GetGameDetailsAsync(dto.AppId);
                    if (detailsDto != null)
                    {
                        var details = new GameDetailsEntity
                        {
                            AppId = dto.AppId,
                            ShortDescription = detailsDto.ShortDescription,
                            MetacriticScore = detailsDto.Metacritic?.Score,
                            MetacriticUrl = detailsDto.Metacritic?.Url,
                            Genres = string.Join(", ", detailsDto.Genres?.Select(g => g.Description) ?? []),
                            Developers = string.Join(", ", detailsDto.Developers ?? []),
                            Publishers = string.Join(", ", detailsDto.Publishers ?? []),
                            ReleaseYear = Utility.ExtractYear(detailsDto.ReleaseDate?.Date)
                        };

                        await _repo.AddGameDetailsAsync(details);
                    }
                }         
            }

            await _repo.SaveAsync();
        }
    }
}
