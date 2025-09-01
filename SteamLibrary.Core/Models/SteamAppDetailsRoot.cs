using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SteamLibrary.Core.Models
{
    public class SteamAppDetailsRoot
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("data")]
        public SteamAppDetailsData Data { get; set; }
    }

    public class SteamAppDetailsData
    {
        [JsonPropertyName("short_description")]
        public string ShortDescription { get; set; }

        [JsonPropertyName("metacritic")]
        public MetacriticInfo Metacritic { get; set; }

        [JsonPropertyName("genres")]
        public List<GenreInfo> Genres { get; set; }

        [JsonPropertyName("developers")]
        public List<string> Developers { get; set; }

        [JsonPropertyName("publishers")]
        public List<string> Publishers { get; set; }

        [JsonPropertyName("release_date")]
        public ReleaseDate ReleaseDate { get; set; }
    }

    public class MetacriticInfo
    {
        [JsonPropertyName("score")]
        public int Score { get; set; }

        [JsonPropertyName("url")]
        public string Url { get; set; }
    }

    public class GenreInfo
    {
        [JsonPropertyName("description")]
        public string Description { get; set; }
    }

    public class ReleaseDate
    {
        [JsonPropertyName("date")]
        public string Date { get; set; }
    }

    public class GameDetailsEntity
    {
        [Key]
        [ForeignKey("Game")]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int AppId { get; set; }
        public string? ShortDescription { get; set; }
        public int? MetacriticScore { get; set; }
        public string? MetacriticUrl { get; set; }
        public string? Genres { get; set; }
        public string? Developers { get; set; }
        public string? Publishers { get; set; }
        public int? ReleaseYear { get; set; }
        public GameEntity Game { get; set; }

    }
}