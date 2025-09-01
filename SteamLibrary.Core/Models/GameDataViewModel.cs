using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SteamLibrary.Core.Models
{
    public class GameDataViewModel
    {
        public List<GameEntity> Games { get; set; }
        public List<string> Genres { get; set; }
    }
}
