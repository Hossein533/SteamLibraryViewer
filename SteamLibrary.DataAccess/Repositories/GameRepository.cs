using Microsoft.EntityFrameworkCore;
using SteamLibrary.Core.Interfaces;
using SteamLibrary.Core.Models;
using SteamLibrary.DataAccess.Data;
using SteamLibrary.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SteamLibrary.DataAccess.Repositories
{
    public class GameRepository : IGameRepository
    {
        private readonly SteamLibraryDbContext _db;

        public GameRepository(SteamLibraryDbContext db)
        {
            _db = db;
        }

        public async Task<GameEntity?> GetGameWithDetailsAsync(int appId)
        {
            return await _db.Games
                .Include(g => g.Details)
                .FirstOrDefaultAsync(g => g.AppId == appId);
        }

        public async Task<List<GameEntity>> GetAllGameWithDetailsAsync()
        {
            var games = await _db.Games
                .Include(g => g.Details)
                .OrderByDescending(g => g.Details.ReleaseYear ?? 0)
                .ToListAsync();

            foreach (var game in games)
            {
                if (game.Details == null)
                {
                    game.Details = new GameDetailsEntity 
                    {
                        ShortDescription = "N/A",
                        MetacriticScore = 0,
                        MetacriticUrl = "N/A",
                        Genres = "",
                        Developers = "N/A",
                        Publishers = "N/A",
                        ReleaseYear = 0

                    };
                }
            }
            return games;
        }

        public async Task<List<GameEntity>> GetGamesByGenreAsync(string genre)
        {
            var games = await _db.Games.Include(g => g.Details)
                .Where(g => g.Details != null && g.Details.Genres.Contains(genre))
                .ToListAsync();
            return games;
        }

        public async Task<GameEntity?> GetGameAsync(int appId)
        {
            return await _db.Games.FindAsync(appId);
        }

        public async Task AddGameAsync(GameEntity game)
        {
            await _db.Games.AddAsync(game);
        }

        public async Task AddGameDetailsAsync(GameDetailsEntity details)
        {
            await _db.GameDetails.AddAsync(details);
        }

        public async Task SaveAsync()
        {
            await _db.SaveChangesAsync();
        }
    }

}
