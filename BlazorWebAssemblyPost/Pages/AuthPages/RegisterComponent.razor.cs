using BlazorWebAssemblyPost.Models;
using BlazorWebAssemblyPost.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorWebAssemblyPost.Pages.AuthPages
{
    public partial class RegisterComponent
    {
        [Inject]
        private AuthService _authService { get; set; }

        [Inject]
        private NavigationManager _navigationManager { get; set; }

        private RegisterForm registerModel = new RegisterForm();
        private string errorMessage;
        private bool isProcessing = false;

        private async Task HandleRegister()
        {
            isProcessing = true;
            errorMessage = null;

            var success = await _authService.Register(registerModel);

            if (success)
            {
                // Le token est déjà stocké, on redirige vers la page d'accueil
                _navigationManager.NavigateTo("/");
            }
            else
            {
                errorMessage = "Une erreur est survenue lors de l'inscription. L'email est peut-être déjà utilisé.";
            }

            isProcessing = false;
        }
    }
}
