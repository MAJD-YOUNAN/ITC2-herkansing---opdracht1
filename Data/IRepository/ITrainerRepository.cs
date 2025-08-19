using ITC2Wedstrijd.Models;

namespace ITC2Wedstrijd.Data.IRepository
{
    public interface ITrainerRepository
    {
        IEnumerable<Trainer> GetAll();
        IEnumerable<Trainer> GetByPloeg(int ploegId);
        IEnumerable<Trainer> GetAvailableForPloeg(int ploegId);
        int AddToPloeg(int ploegId, int trainerId);
        int RemoveFromPloeg(int ploegId, int trainerId);
    }
}

