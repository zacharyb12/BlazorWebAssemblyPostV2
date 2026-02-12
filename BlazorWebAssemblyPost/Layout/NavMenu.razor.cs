using BlazorWebAssemblyPost.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorWebAssemblyPost.Layout
{
    public partial class NavMenu : IDisposable
    {
        [Inject]
        private AuthService _authService { get; set; }

        private Guid userId { get; set; } = Guid.Empty;
        
        protected override async Task OnInitializedAsync()
        {       
            // S'abonner à l'événement d'authentification
            _authService.OnAuthStateChanged += HandleAuthStateChanged;
            // Charger l'état initial
            await RefreshUserStatus();
        }

        // Méthode appelée lorsque l'état d'authentification change
        private async void HandleAuthStateChanged()
        {
            await RefreshUserStatus();
        }

        // Méthode pour rafraîchir l'état de l'utilisateur en récupérant le userId du token
        private async Task RefreshUserStatus()
        {
            var Id = await _authService.GetUserIdFromToken();
            
            if (Id.HasValue)
            {
                userId = Id.Value;
            }
            else
            {
                userId = Guid.Empty;
            }
            
            // Notifier le composant que l'état a changé
            await InvokeAsync(StateHasChanged);
        }

        // Se désabonner de l'événement d'authentification lorsque le composant est détruit pour éviter les fuites de mémoire
        public void Dispose()
        {
            // Se désabonner de l'événement d'authentification pour éviter les fuites de mémoire
            _authService.OnAuthStateChanged -= HandleAuthStateChanged;
        }

        private void Logout()
        {
            _authService.Logout();
        }
    }
}
