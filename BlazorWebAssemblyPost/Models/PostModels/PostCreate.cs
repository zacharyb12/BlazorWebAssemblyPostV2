namespace BlazorWebAssemblyPost.Models.PostModels
{
    public class PostCreate
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public Guid UserId { get; set; }
    }
}
