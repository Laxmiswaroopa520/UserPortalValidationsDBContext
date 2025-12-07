//use new custom validations
using System.ComponentModel.DataAnnotations;
using UserPortalValdiationsDBContext.CustomValidations;
namespace UserPortalValdiationsDBContext.ViewModels
{
    public class RegisterViewModel
    {
        
        [Required]
        [NotAdminUsername(ErrorMessage = "Admin username not allowed.")]
        public string Username { get; set; }

        [Required]
       [ValidEmail]
        public string Email { get; set; }

        [Required]
        [StrongPassword]
        [NoSequentialDigits]                // prevent users from using easily guessable sequences like "1234", "4567", or "7890"
        public string Password { get; set; }

        [MinAge(18)]
        public int Age { get; set; }

        [PhoneNumber]

        public string Phone { get; set; }
    }
}
