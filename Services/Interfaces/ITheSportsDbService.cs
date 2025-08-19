using ITC2Wedstrijd.Models;

namespace ITC2Wedstrijd.Services.Interfaces
{
    public interface ITheSportsDbService
    {
        Task<TeamApiResponse?> GetTeamsAsync();
        Task<TeamApiResponse?> SearchTeamsAsync(string name);
    }
}


