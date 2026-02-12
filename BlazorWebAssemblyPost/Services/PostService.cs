using BlazorWebAssemblyPost.Models.PostModels;
using System.Net.Http.Json;

namespace BlazorWebAssemblyPost.Services
{
    public class PostService
    {
        private readonly HttpClient _http;

        public async Task<List<PostRead>> GetAll()
        {
            return await _http.GetFromJsonAsync<List<PostRead>>($"api/Post");
        }
        public PostService(HttpClient http) => _http = http;

        public async Task<bool> Create(PostCreate newPost)
        {
            var response = await _http.PostAsJsonAsync("api/Post", newPost);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> Delete(Guid id)
        {
            var response = await _http.DeleteAsync($"api/Post/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<PostRead> GetById(Guid id)
        {
            return await _http.GetFromJsonAsync<PostRead>($"api/Post/{id}");
        }

        // Mettre à jour un post
        public async Task<bool> Update(PostUpdate updatedPost)
        {
            var response = await _http.PutAsJsonAsync("api/Post", updatedPost);
            return response.IsSuccessStatusCode;
        }

        // Récupérer les posts d'un utilisateur spécifique (ton action api/Post/user/{id})
        public async Task<List<PostRead>> GetByUserId(Guid userId)
        {
            return await _http.GetFromJsonAsync<List<PostRead>>($"api/Post/user/{userId}");
        }
    }
}
