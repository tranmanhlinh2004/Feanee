using System;
using System.Collections.Generic;

namespace feane.Models;

public partial class BlogReaction
{
    public int ReactionId { get; set; }

    public int BlogId { get; set; }

    public string? ReactionType { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public virtual Blog Blog { get; set; } = null!;
}
