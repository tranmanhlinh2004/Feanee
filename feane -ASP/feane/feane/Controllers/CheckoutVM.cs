using feane.ViewModels;

internal class CheckoutVM
{
    public List<CheckoutItemVM> Items { get; set; }
    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal Total { get; set; }
}