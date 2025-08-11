namespace ITC2Wedstrijd.Models;

public class WedstrijdListItem
{
    public int Id { get; set; }
    public DateTime Datum { get; set; }
    public string Thuis { get; set; } = "";
    public string Uit { get; set; } = "";
    public int ThuisScore { get; set; }
    public int UitScore { get; set; }
}

