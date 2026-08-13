using Couchbase.KeyValue;
using Shared.Entities;

namespace Blog.Repositories
{
    public interface IBlogRepo
    {
        Task<bool> DeleteBlogByIdAsync(string id);
        Task<BlogPost?> GetBlogById(string id);
        Task<IEnumerable<BlogPost>> ListBlogsAsync();
        Task<(BlogPost, bool)> SaveBlogAsync(BlogPost request);
        Task<(BlogPost, bool)> UpdateBlogByIdAsync(string id, BlogPost request);
    }
}