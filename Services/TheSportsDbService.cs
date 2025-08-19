using System.Net.Http.Json;
using ITC2Wedstrijd.Models;
using ITC2Wedstrijd.Services.Interfaces;

namespace ITC2Wedstrijd.Services
{
    public class TheSportsDbService : ITheSportsDbService
    {
        private readonly HttpClient _httpClient;

        public TheSportsDbService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<TeamApiResponse?> GetTeamsAsync()
        {
            
            const string url = "search_all_teams.php?s=Soccer&c=Belgium";
            return await _httpClient.GetFromJsonAsync<TeamApiResponse>(url);
        }
    }
}
