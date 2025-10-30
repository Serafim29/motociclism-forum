using System.ComponentModel.DataAnnotations;

namespace WebApp.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        public string LoginEmail { get; set; }

        [Required]
        public string Password { get; set; }

    }
}