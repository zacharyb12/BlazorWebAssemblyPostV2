using Blazored.LocalStorage;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;

namespace BlazorWebAssemblyPost.Services
{
    public class JwtHandler : DelegatingHandler
    {
        private readonly ILocalStorageService _localStorage;

        public JwtHandler(ILocalStorageService localStorage)
        {
            _localStorage = localStorage;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // On récupère le token stocké lors du login
            var token = await _localStorage.GetItemAsync<string>("token");

            if (!string.IsNullOrEmpty(token))
            {
                // Enlever les guillemets si présents
                token = token.Trim('"');

                // Vérifier si le token est expiré
                if (IsTokenExpired(token))
                {
                    // Si le token est expiré, on le supprime du LocalStorage
                    await _localStorage.RemoveItemAsync("token");
                }
                else
                {
                    // Si le token est valide, on l'injecte dans le header "Authorization"
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
            }

            // On laisse la requête partir vers l'API
            return await base.SendAsync(request, cancellationToken);
        }

        private bool IsTokenExpired(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadJwtToken(token);
                
                // Vérifier si le token n'est pas expiré
                return jwtToken.ValidTo <= DateTime.UtcNow;
            }
            catch
            {
                // Si on ne peut pas lire le token, on considère qu'il est expiré
                return true;
            }
        }
    }
}
