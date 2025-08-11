using ITC2Wedstrijd.Models;

namespace ITC2Wedstrijd.Data.IRepository;

public interface IWedstrijdRepository
{
    IEnumerable<WedstrijdListItem> GetAllForList();
    IEnumerable<Wedstrijd> GetAll();
    Wedstrijd? GetById(int id);
    int Insert(Wedstrijd w);
    int Update(Wedstrijd w);
    int Delete(int id);

    IEnumerable<PloegStat> GetPloegStats();
    PloegStat GetPloegResult(int ploegId);

}
