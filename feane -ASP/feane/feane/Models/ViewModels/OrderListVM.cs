namespace feane.Models.ViewModels
{
    public class OrderListVM
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; }
        public int OrderStatus { get; set; }
        public DateTime? OrderDate { get; set; }
        public decimal? TotalAmount { get; set; }
    }

}
