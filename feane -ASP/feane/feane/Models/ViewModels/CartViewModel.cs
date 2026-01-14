namespace feane.ViewModels
{
    public class CartItemVM
    {
        public int CartItemId { get; set; }
        public int ProductId { get; set; }

        public string ProductName { get; set; }
        public string Image { get; set; }

        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }

        public decimal Total => UnitPrice * Quantity;
    }

    public class CartViewModel
    {
        public int CartId { get; set; }

        public List<CartItemVM> Items { get; set; } = new();

        public decimal SubTotal => Items.Sum(x => x.Total);

        public decimal DiscountAmount { get; set; }

        public decimal TotalAmount => SubTotal - DiscountAmount;
    }

}
