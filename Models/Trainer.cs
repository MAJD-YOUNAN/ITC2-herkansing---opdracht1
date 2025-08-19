namespace ITC2Wedstrijd.Models
{
    public class Trainer
    {
        public int Id { get; set; }
        public string Voornaam { get; set; } = "";
        public string Naam { get; set; } = "";

        public string VolledigeNaam => $"{Voornaam} {Naam}";
    }
}
