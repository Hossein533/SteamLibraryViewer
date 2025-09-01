using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SteamLibrary.Core.Interfaces;
using SteamLibrary.Core.Models;
using SteamLibrary.Services;
using System.Diagnostics;
using System.Security.Claims;
using System.Text.Json;

namespace SteamLibrary.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ISteamDbSyncService _steamDbSync;
        private readonly ISteamApiService _steamApi;
        private readonly IGameRepository _db;

        public HomeController(IGameRepository db, ISteamDbSyncService steamDbSyncService, ISteamApiService steamApiService)
        {
            _steamDbSync = steamDbSyncService;
            _steamApi = steamApiService;
            _db = db;

        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GameForm()
        {
            var steamId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var player = await _steamApi.GetPlayerSummaryAsync(steamId);

            ViewBag.steamId = steamId;
            ViewBag.SteamUsername = player?.PersonaName ?? "Unknown";
            ViewBag.Avatar = player?.AvatarFull;

            return View();
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> GameForm(string steamId)
        {
            try
            {
                await _steamDbSync.SyncOwnedGamesAsync(steamId);

                return RedirectToAction("GameData");
            }
            catch (ArgumentException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View("GameForm");
            }
            catch (HttpRequestException)
            {
                ViewBag.ErrorMessage = "Cannot reach Steam servers. Please try again later.";
                return View("GameForm");
            }
            catch (Exception)
            {
                ViewBag.ErrorMessage = "An unexpected error occurred.";
                return View("GameForm");
            }
        }

        public async Task<IActionResult> GameData()
        {
            var gameList = await _db.GetAllGameWithDetailsAsync();

            var genres = gameList
                .Where(g => g.Details != null && !string.IsNullOrEmpty(g.Details.Genres))
                .SelectMany(g => g.Details.Genres.Split(',', StringSplitOptions.TrimEntries))
                .Distinct()
                .OrderBy(g => g) // optional: alphabetical
                .ToList();

            var viewModel = new GameDataViewModel
            {
                Games = gameList,
                Genres = genres
            };

            return View(viewModel);
        }

        public async Task<IActionResult> FilterByGenre(string? genre)
        {
            List<GameEntity> gameList;

            if (string.IsNullOrEmpty(genre))
            {
                gameList = await _db.GetAllGameWithDetailsAsync();
            }
            else
            {
                gameList = await _db.GetGamesByGenreAsync(genre);
            }

            return PartialView("_GameListPartial", gameList);
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
