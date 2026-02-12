using BlazorWebAssemblyPost.Models.PostModels;
using BlazorWebAssemblyPost.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorWebAssemblyPost.Pages
{
    public partial class Home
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

                    posts = await _postService.GetAll();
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
        private void NavigateToDetails(Guid id)
        {
            _navigationManager.NavigateTo($"/posts/details/{id}");
        }

    }
}
