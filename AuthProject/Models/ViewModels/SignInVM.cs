using System.ComponentModel.DataAnnotations;

namespace AuthProject.Models.ViewModels
{
    public class SignInVM
    {
        [Required]
        [EmailAddress]
        public string UserEmail { get; set; }
        [Required]
        [MinLength(6)]
        public string Password { get; set; }
    }
}
