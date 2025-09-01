using SteamLibrary.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SteamLibrary.Core.Interfaces
{
    public interface IGameRepository
    {
        Task<GameEntity?> GetGameWithDetailsAsync(int appId);
        Task<List<GameEntity?>> GetAllGameWithDetailsAsync();
        Task<List<GameEntity>> GetGamesByGenreAsync(string genre);
        Task<GameEntity?> GetGameAsync(int appId);
        Task AddGameAsync(GameEntity game);
        Task AddGameDetailsAsync(GameDetailsEntity details);
        Task SaveAsync();
    }
}
