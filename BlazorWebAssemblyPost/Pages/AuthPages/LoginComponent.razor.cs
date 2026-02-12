using BlazorWebAssemblyPost.Models;
using BlazorWebAssemblyPost.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorWebAssemblyPost.Pages.AuthPages
{
    public partial class LoginComponent
    {
            [Inject]
            private AuthService _authService { get; set; }
    
            [Inject]
            private NavigationManager _navigationManager { get; set; }

        private LoginForm loginModel = new LoginForm();
        private string errorMessage;
        private bool isLoggingIn = false;

        private async Task HandleLogin()
        {
            isLoggingIn = true;
            errorMessage = null;

            try
            {
                var success = await _authService.Login(loginModel);

                if (success)
                {
                    // Le token est déjà stocké dans le LocalStorage par le AuthService
                    // On redirige vers l'accueil ou la liste des posts
                    _navigationManager.NavigateTo("/posts");
                }
                else
                {
                    errorMessage = "Email ou mot de passe incorrect.";
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Impossible de contacter l'API. Vérifiez qu'elle est lancée.";
                Console.WriteLine(ex.Message);
            }
            finally
            {
                isLoggingIn = false;
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                // S'abonner à l'événement d'authentification
                _authService.OnAuthStateChanged += HandleAuthStateChanged;
                // Initialiser l'état de l'utilisateur
                await RefreshUserStatus();
            }
        }

        // Méthode appelée lorsque l'état d'authentification change
        private async void HandleAuthStateChanged()
        {
            await RefreshUserStatus();
        }

        // Méthode pour rafraîchir l'état de l'utilisateur
        private async Task RefreshUserStatus()
        {
            await InvokeAsync(StateHasChanged);
        }
    }
}
