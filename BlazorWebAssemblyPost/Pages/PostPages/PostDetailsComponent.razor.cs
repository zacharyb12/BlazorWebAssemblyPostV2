using BlazorWebAssemblyPost.Models.PostModels;
using BlazorWebAssemblyPost.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorWebAssemblyPost.Pages.PostPages
{
    public partial class PostDetailsComponent
    {
        [Parameter]
        public Guid Id { get; set; }
        [Inject]
        private PostService _postService { get; set; }
        [Inject]
        private NavigationManager _nav { get; set; }

        private PostRead post { get; set; } = new PostRead();
        private bool isLoading = true;
        private string errorMessage;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                post = await _postService.GetById(Id);
                if (post == null)
                {
                    errorMessage = "Post introuvable.";
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Erreur : {ex.Message}";
            }
            finally
            {
                isLoading = false;
            }
        }
    }
}
