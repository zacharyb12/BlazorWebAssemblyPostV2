using BlazorWebAssemblyPost.Models.PostModels;
using BlazorWebAssemblyPost.Services;
using Microsoft.AspNetCore.Components;

namespace BlazorWebAssemblyPost.Pages.PostPages
{
    public partial class EditPostComponent
    {
        [Parameter] 
        public Guid Id { get; set; }
        [Inject] 
        private PostService _postService { get; set; }
        [Inject] 
        private NavigationManager _nav { get; set; }

        private PostUpdate editModel { get; set; } = new PostUpdate();

        private Guid postId { get; set; } = Guid.Empty;

        protected override async Task OnInitializedAsync()
        {
            var post = await _postService.GetById(Id);
            editModel = new PostUpdate
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content
            };
                postId = post.Id;
        }

        private async Task HandleUpdate()
        {
            if (await _postService.Update(editModel)) _nav.NavigateTo("/posts");
        }

        private async Task DeletePost()
        {
            var confirmed = await _postService.Delete(postId);
            if (confirmed)
            {
                _nav.NavigateTo("/posts");
            }
        }
    }
}
