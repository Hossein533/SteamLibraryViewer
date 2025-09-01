using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SteamLibrary.Utils
{
    public static class Utility
    {
        // Converts Steam release date string to a year
        public static int? ExtractYear(string? dateString)
        {
            if (string.IsNullOrEmpty(dateString)) return null;
            if (DateTime.TryParse(dateString, out var dt)) return dt.Year;
            if (int.TryParse(dateString, out var year)) return year;
            return null;
        }

        // Converts minutes to hours (with decimals)
        public static double MinutesToHours(int minutes)
        {
            return Math.Round(minutes / 60.0, 1);
        }
    }
}
