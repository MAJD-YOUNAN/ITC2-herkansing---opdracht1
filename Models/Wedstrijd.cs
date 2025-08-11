namespace ITC2Wedstrijd.Models;

public class Wedstrijd
{
    public int Id { get; set; }
    public DateTime Datum { get; set; }
    public int ThuisPloegId { get; set; }
    public int UitPloegId { get; set; }
    public int ThuisPloegScore { get; set; }
    public int UitPloegScore { get; set; }
}

