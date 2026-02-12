using BlazorWebAssemblyPost.Models.UserModels;
using BlazorWebAssemblyPost.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorWebAssemblyPost.Pages.UserPages
{
    public partial class ProfileComponent
    {
        [Inject]
        private AuthService _authService { get; set; }

        [Inject]
        private UserService _userService { get; set; }

        [Inject]
        private NavigationManager _navigationManager { get; set; }
            
        private UserRead user = new();
        protected override async Task OnInitializedAsync()
        {
            var userId = await _authService.GetUserIdFromToken();
            if (!userId.HasValue)
            {
                _navigationManager.NavigateTo("/login");
                return;
            }

            user = await _userService.GetProfile(userId.Value);
        }

        private void NavigateToEdit()
        {
            _navigationManager.NavigateTo("/profile/edit");
        }
    }
}
