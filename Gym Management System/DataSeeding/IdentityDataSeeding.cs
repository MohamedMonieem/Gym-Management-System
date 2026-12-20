using Gym_Management_System.Entites.Identity;
using Microsoft.AspNetCore.Identity;

namespace Gym_Management_System.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task IdentitySeedingAsync(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            ILogger logger
            )

        {
            // 1) make roles  2) create uesrs  3) make roles for specific user

            //   لو مفيش رول هات الرول مانجر واعمل كرييت  وبعدين اوبجكت من كلاس الرول وادى اسم الرول 
            if (!roleManager.Roles.Any()) 
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
            }

            if(!userManager.Users.Any())        
            {
                var SuperAzmin = new ApplicationUser
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "Gymm",
                    Email = "admin@gum.com",
                    PhoneNumber = "0100000"
                };

                var Azmin = new ApplicationUser
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "Gymm",
                    Email = "admin@gum.com",
                    PhoneNumber = "0100000"
                };

                // Assigne Roles for specific User
                var result = await userManager.CreateAsync(SuperAzmin, "123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(SuperAzmin, "SuperAdmin");

                var result2 = await userManager.CreateAsync(Azmin, "123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(SuperAzmin, "Admin");

                // test admins by logger like console
                logger.LogInformation("sedding Users");    // => program extension file

            }

        }

    }
}
