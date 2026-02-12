namespace BlazorWebAssemblyPost.Models.PostModels
{
    public class PostRead
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid UserId { get; set; }
    }
}
