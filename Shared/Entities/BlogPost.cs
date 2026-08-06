namespace Shared.Entities
{
    public class BlogPost
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string AuthorId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string? Summary { get; set; }

        public string Content { get; set; } = string.Empty;

        public List<string> Tags { get; set; } = [];

        public PostStatus Status { get; set; } = PostStatus.Draft;

        public decimal? PublishedAt { get; set; }

        public decimal CreatedAt { get; set; } 

        public decimal UpdatedAt { get; set; } 
    }

    public enum PostStatus
    {
        Draft = 0,
        Published = 1,
        Archived = 2
    }
}
