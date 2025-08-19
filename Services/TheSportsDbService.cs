using System.Net.Http.Json;
using ITC2Wedstrijd.Models;
using ITC2Wedstrijd.Services.Interfaces;

namespace ITC2Wedstrijd.Services
{
    public class TheSportsDbService : ITheSportsDbService
    {
        private readonly HttpClient _http;

        public TheSportsDbService(HttpClient httpClient)
        {
            _http = httpClient;
        }

        public Task<TeamApiResponse?> GetTeamsAsync()
            => _http.GetFromJsonAsync<TeamApiResponse>("search_all_teams.php?s=Soccer&c=Belgium");

        public Task<TeamApiResponse?> SearchTeamsAsync(string name)
        {
            var q = System.Net.WebUtility.UrlEncode(name ?? string.Empty);
            return _http.GetFromJsonAsync<TeamApiResponse>($"searchteams.php?t={q}");
        }
    }
}
