using BlazorWebAssemblyPost.Models.PostModels;
using BlazorWebAssemblyPost.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorWebAssemblyPost.Pages.PostPages
{
    public partial class PostCreateComponent
    {
        [Inject] 
        private PostService _postService { get; set; }
        [Inject] 
        private AuthService _authService { get; set; }
        [Inject] 
        private NavigationManager _nav { get; set; }

        private PostCreate postModel = new PostCreate();

        private async Task HandleCreate()
        {
            var userId = await _authService.GetUserIdFromToken();
            if (userId.HasValue)
            {
                postModel.UserId = userId.Value;
                var success = await _postService.Create(postModel);
                if (success) _nav.NavigateTo("/posts");
            }
        }
    }
}
