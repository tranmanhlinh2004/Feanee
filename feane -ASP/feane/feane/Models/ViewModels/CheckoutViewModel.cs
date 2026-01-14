using Microsoft.AspNetCore.Mvc;

namespace feane.ViewModels
{
    public class CheckoutItemVM
    {
        public string ProductName { get; set; }
        public string Image { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public decimal Total => Price * Quantity;
    }

    public class CheckoutViewModel
    {
        public int CartId { get; set; }
        public List<CheckoutItemVM> Items { get; set; } = new();

        public decimal SubTotal => Items.Sum(x => x.Total);
        public decimal ShippingFee => 0;
        public decimal Discount => 0;
        public decimal Total => SubTotal - Discount + ShippingFee;
    }
}

