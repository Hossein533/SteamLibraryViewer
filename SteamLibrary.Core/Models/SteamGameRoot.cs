using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SteamLibrary.Core.Models
{
    public class SteamGameRoot
    {
        [JsonPropertyName("response")]
        public OwnedGamesResponse Response { get; set; }
    }

    public class OwnedGamesResponse
    {
        [JsonPropertyName("game_count")]
        public int GameCount { get; set; }

        [JsonPropertyName("games")]
        public List<GameDto> Games { get; set; }
    }

    public class GameDto
    {
        [JsonPropertyName("appid")]
        public int AppId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("playtime_forever")]
        public int PlaytimeForever { get; set; }

        [JsonPropertyName("img_icon_url")]
        public string ImgIconUrl { get; set; }

        [JsonPropertyName("img_logo_url")]
        public string ImgLogoUrl { get; set; }

        [JsonPropertyName("has_community_visible_stats")]
        public bool HasCommunityVisibleStats { get; set; }
    }

    public class GameEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int AppId { get; set; }
        public string Name { get; set; }
        public double PlaytimeForever { get; set; }
        public string? ImgIconUrl { get; set; }
        public string? ImgLogoUrl { get; set; }
        public bool HasCommunityVisibleStats { get; set; }
        [NotMapped]
        public string ImgUrl =>
            $"https://shared.akamai.steamstatic.com/store_item_assets/steam/apps/{AppId}/header.jpg";
        [NotMapped]
        public GameDetailsEntity? Details { get; set; }
    }
}