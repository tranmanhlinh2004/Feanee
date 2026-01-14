using System;
using System.Collections.Generic;

namespace feane.Models;

public partial class Blog
{
    public int BlogId { get; set; }

    public string? Title { get; set; }

    public string? Alias { get; set; }

    public int? CategoryId { get; set; }

    public string? Descipption { get; set; }

    public string? Detail { get; set; }

    public string? Image { get; set; }

    public string? SeoTitle { get; set; }

    public string? SeoDescription { get; set; }

    public string? SeoKeywords { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? EditedDate { get; set; }

    public string? EditedBy { get; set; }

    public virtual ICollection<BlogComment> BlogComments { get; set; } = new List<BlogComment>();

    public virtual ICollection<BlogReaction> BlogReactions { get; set; } = new List<BlogReaction>();

    public virtual ICollection<BlogView> BlogViews { get; set; } = new List<BlogView>();

    public virtual Category? Category { get; set; }
}
