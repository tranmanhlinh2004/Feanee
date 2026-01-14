using System;
using System.Collections.Generic;

namespace feane.Models;

public partial class BookTable
{
    public int BookId { get; set; }

    public string? YourName { get; set; }

    public string? PhoneNumber { get; set; }

    public string? Email { get; set; }

    public int? Quantity { get; set; }

    public DateOnly? BookDate { get; set; }
}
