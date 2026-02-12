using Blazored.LocalStorage;
using BlazorWebAssemblyPost.Models;
using Microsoft.AspNetCore.Components;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Security.Claims;

namespace BlazorWebAssemblyPost.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;
        private readonly ILocalStorageService _localStorage;
        private readonly NavigationManager _navigationManager;
        public event Action? OnAuthStateChanged;

        public AuthService(HttpClient http, ILocalStorageService localStorage,NavigationManager navigationManager)
        {
            _http = http;
            _localStorage = localStorage;
            _navigationManager = navigationManager;
        }

        public async Task<bool> Register(RegisterForm form)
        {
            var response = await _http.PostAsJsonAsync("api/Auth/register", form);

            // Si ton API renvoie directement un token après l'inscription (souvent le cas)
            if (response.IsSuccessStatusCode)
            {
                // Optionnel : tu peux logger l'utilisateur direct s'il renvoie un token
                var token = await response.Content.ReadAsStringAsync();
                // Enlever les guillemets si présents
                token = token.Trim('"');
                await _localStorage.SetItemAsync("token", token);
                NotifyStateChanged();
                return true;
            }
            return false;
        }

        public async Task<bool> Login(LoginForm form)
        {
            var response = await _http.PostAsJsonAsync("api/Auth/login", form);
            if (response.IsSuccessStatusCode)
            {
                // Ton API renvoie le token directement en string
                var token = await response.Content.ReadAsStringAsync();
                // Enlever les guillemets si présents
                token = token.Trim('"');
                await _localStorage.SetItemAsync("token", token);
                NotifyStateChanged();
                return true;
            }
            return false;
        }

        public async Task Logout()
        {
            await _localStorage.RemoveItemAsync("token");
            NotifyStateChanged();
            _navigationManager.NavigateTo("/");
        }

        public async Task<Guid?> GetUserIdFromToken()
        {
            var token = await _localStorage.GetItemAsync<string>("token");
            
            if (string.IsNullOrEmpty(token)) return null;
            
            // Enlever les guillemets si présents
            token = token.Trim('"');

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            // On cherche le claim "sub" en premier (JWT standard), puis "nameid"
            var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == "sub");

            if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
            {
                return userId;
            }

            return null;
        }

        private void NotifyStateChanged()
        {
            // OnAuthStateChanged est invoqué pour informer les composants abonnés
            // que l'état d'authentification a changé
            OnAuthStateChanged?.Invoke();
        }

        public async Task<bool> IsTokenValid()
        {
            try
            {
                var token = await _localStorage.GetItemAsync<string>("token");

                if (string.IsNullOrEmpty(token))
                {
                    return false;
                }

                // Enlever les guillemets si présents
                token = token.Trim('"');

                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);
                NotifyStateChanged();

                // Vérifier si le token n'est pas expiré
                return jwtToken.ValidTo > DateTime.UtcNow;
            }
            catch
            {
                return false;
            }
        }
    }
}
