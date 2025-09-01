using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SteamLibrary.Core.Models
{
    public class PlayerSummaryResponse
    {
        public PlayerSummaryContainer Response { get; set; } = new();
    }

    public class PlayerSummaryContainer
    {
        public List<PlayerSummary> Players { get; set; } = new();
    }

    public class PlayerSummary
    {
        public string SteamId { get; set; } = string.Empty;
        public string PersonaName { get; set; } = string.Empty;
        public string AvatarFull { get; set; } = string.Empty;
    }
}

