using BlazorWebAssemblyPost.Models.UserModels;
using BlazorWebAssemblyPost.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorWebAssemblyPost.Pages.UserPages
{
    public partial class EditProfile
    {
        [Inject]
        private AuthService _authService { get; set; }

        [Inject]
        private UserService _userService { get; set; }

        [Inject]
        private NavigationManager _navigationManager { get; set; }

        private UserUpdate updateModel = new();
        private string statusMessage;

        protected override async Task OnInitializedAsync()
        {
            var userId = await _authService.GetUserIdFromToken();
            if (!userId.HasValue) { _navigationManager.NavigateTo("/login"); return; }

            var currentUser = await _userService.GetProfile(userId.Value);

            // On remplit le modèle de mise à jour avec les infos actuelles
            updateModel = new UserUpdate
            {
                Id = currentUser.Id,
                Username = currentUser.Username,
                Email = currentUser.Email,
                Address = currentUser.Address
            };
        }

        private async Task HandleUpdate()
        {
            var success = await _userService.Update(updateModel);
            if (success)
            {
                statusMessage = "Profil mis à jour avec succès !";
                // On peut rediriger après 2 secondes par exemple
                await Task.Delay(1500);
                _navigationManager.NavigateTo("/profile");
            }
            else
            {
                statusMessage = "Erreur lors de la mise à jour.";
            }
        }
    }
}
