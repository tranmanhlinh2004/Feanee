using Microsoft.AspNetCore.Mvc;

namespace feane.Models.ViewModels
{
    public class VnpayCheckoutViewModel : Controller
    {
        public class VnpayCheckoutVM
        {
            public string FullName { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }
        }

    }
}
