using System.ComponentModel.DataAnnotations;

namespace feane.Models.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        public string Fullname { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }

        [Compare("Password")]
        public string ConfirmPassword { get; set; }
    }
}
