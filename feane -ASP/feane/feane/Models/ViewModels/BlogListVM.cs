using feane.Models;

namespace feane.ViewModels
{
    public class BlogListVM
    {
        public Blog Blog { get; set; }
        public int ViewCount { get; set; }
        public int ReactionCount { get; set; }
    }
}
