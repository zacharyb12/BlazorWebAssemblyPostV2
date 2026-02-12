using BlazorWebAssemblyPost.Models.PostModels;
using BlazorWebAssemblyPost.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.IdentityModel.Tokens;

namespace BlazorWebAssemblyPost.Pages.PostPages
{
    public partial class PostListComponent
    {
        [Inject] 
        private PostService _postService { get; set; }

        [Inject]
        private AuthService _authService { get; set; }

        [Inject]
        private NavigationManager _navigationManager { get; set; }

        private List<PostRead> posts = new();
        private bool isLoading = true;
        private string errorMessage;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                var userId = await _authService.GetUserIdFromToken();

                if (userId.HasValue)
                {
                    posts = await _postService.GetByUserId(userId.Value) ?? new();
                }
                else
                {
                    errorMessage = "Vous devez être connecté pour voir vos posts.";
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Erreur lors du chargement des posts : {ex.Message}";
            }
            finally
            {
                isLoading = false;
            }

        }
        private void NavigateToEdit(Guid id)
        {
            _navigationManager.NavigateTo($"/posts/edit/{id}");
        }

        private void NavigateToAdd()
        {
            _navigationManager.NavigateTo($"/posts/create");
        }
    }
}
