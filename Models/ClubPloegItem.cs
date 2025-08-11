using System;

namespace ITC2Wedstrijd.Models
{
    
    public class ClubPloegItem
    {
        public int ClubId { get; set; }
        public string ClubNaam { get; set; } = "";
        public int? PloegId { get; set; }
        public string? PloegNaam { get; set; }
    }
}
