using System;
using System.Collections.Generic;

namespace feane.Models;

public partial class BlogComment
{
    public int CommentId { get; set; }

    public int BlogId { get; set; }

    public int AccountId { get; set; }

    public string Content { get; set; } = null!;

    public DateTime? CreatedDate { get; set; }

    public int? ParentCommentId { get; set; }

    public virtual Account Account { get; set; } = null!;

    public virtual Blog Blog { get; set; } = null!;

    public virtual ICollection<BlogComment> InverseParentComment { get; set; } = new List<BlogComment>();

    public virtual BlogComment? ParentComment { get; set; }
}
