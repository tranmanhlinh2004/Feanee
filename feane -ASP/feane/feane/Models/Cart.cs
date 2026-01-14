using System;
using System.Collections.Generic;

namespace feane.Models;

public partial class Cart
{
    public int CartId { get; set; }

    public int AccountId { get; set; }

    public decimal? SubTotal { get; set; }

    public decimal? DiscountAmount { get; set; }

    public string? VoucherCode { get; set; }

    public decimal? TotalAmount { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Account Account { get; set; } = null!;

    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

    public virtual Voucher? VoucherCodeNavigation { get; set; }
}
