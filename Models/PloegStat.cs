namespace ITC2Wedstrijd.Models
{
    public class PloegStat
    {
        public int PloegId { get; set; }
        public string PloegNaam { get; set; } = "";

        public int Gespeeld { get; set; }
        public int Gewonnen { get; set; }
        public int Gelijk { get; set; }
        public int Verloren { get; set; }

        public int Punten => Gewonnen * 3 + Gelijk;
    }
}

