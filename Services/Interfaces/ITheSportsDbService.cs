namespace ITC2Wedstrijd.Services.Interfaces
{
    public interface ITheSportsDbService
    {
        Task<ITC2Wedstrijd.Models.TeamApiResponse?> GetTeamsAsync();
    }
}

