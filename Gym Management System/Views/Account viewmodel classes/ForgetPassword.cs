using System.ComponentModel.DataAnnotations;

namespace Gym_Management_System.Views.Account_view_model
{
    public class ForgetPassword
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email")]
        public string Email { get; set; } = null!;
    }
}
