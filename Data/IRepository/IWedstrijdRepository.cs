using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITC2Wedstrijd.Data.IRepository
{
    public interface IWedstrijdRepository
    {
        IEnumerable<Wedstrijd> GetAll();
        Wedstrijd? GetById(int id);
        int Insert(Wedstrijd w);
        int Update(Wedstrijd w);
        int Delete(int id);

        IEnumerable<WedstrijdListItem> GetAllForList();
    }
}
