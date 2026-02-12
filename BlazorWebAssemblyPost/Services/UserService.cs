using BlazorWebAssemblyPost.Models.UserModels;
using System.Net.Http.Json;

namespace BlazorWebAssemblyPost.Services
{
    public class UserService
    {
        private readonly HttpClient _http;

        public UserService(HttpClient http) => _http = http;

        public async Task<UserRead> GetProfile(Guid id)
        {
            return await _http.GetFromJsonAsync<UserRead>($"api/User/{id}");
        }

        // Mettre à jour le profil
        public async Task<bool> Update(UserUpdate user)
        {
            var response = await _http.PutAsJsonAsync("api/User", user);
            return response.IsSuccessStatusCode;
        }
    }
}
