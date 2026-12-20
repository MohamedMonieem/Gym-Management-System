using Microsoft.AspNetCore.Identity;

namespace Gym_Management_System.Entites.Identity
{
    public class ApplicationUser : IdentityUser
    {

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

    }
}

// Important 3 classes
    //UserManager
    //RoleManager
    //SignInManager
