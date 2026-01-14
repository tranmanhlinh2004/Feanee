using System;
using System.Collections.Generic;

namespace feane.Models;

public partial class BlogView
{
    public int BlogViewId { get; set; }

    public int BlogId { get; set; }

    public DateTime? ViewedDate { get; set; }

    public string? IpAddress { get; set; }

    public virtual Blog Blog { get; set; } = null!;
}
