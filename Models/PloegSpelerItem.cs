namespace ITC2Wedstrijd.Models
{
    public class PloegSpelerItem
    {
        public int PloegId { get; set; }
        public string PloegNaam { get; set; } = "";

        public int SpelerId { get; set; }
        public string SpelerNaam { get; set; } = "";
    }
}
