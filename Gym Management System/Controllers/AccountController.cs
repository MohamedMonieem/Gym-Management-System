using Gym_Management_System.Entites.Identity;
using Gym_Management_System.Views.Account_view_model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management_System.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;     // auto alt + enter / after ctor
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager , SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }


        #region Display logIn page

        [HttpGet, AllowAnonymous]
        public IActionResult login()   // display login page
        {
            return View();
        }

        #endregion


        #region Make Login Operation for Users

        //  login operation
        [HttpPost, ValidateAntiForgeryToken, AllowAnonymous]
        // Login method ( LoginView model)  هتستقبل الداتا الى فى كلاس الفيو وهعمل منها ابوجكت اسمه موجيل
        public async Task<ActionResult> Login(LoginView model)   // take data (model) loginview model here is cs  not cshtml
        {
            // check validation
            if (!ModelState.IsValid) return View(model);
            // if true 
            var user = await _userManager.FindByEmailAsync(model.Email);
            //  check email
            if (user is not null)
            {
                var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, lockoutOnFailure: true);
                // PasswordSignInAsync دالة من ضمن دوال ساين ان كلاس بتاخد ال 4 حاجات فوق
                // كدة انا شيكت ع الميل والباس لو صح هوديه صفحته 
                if (result.Succeeded) { return RedirectToAction("Index", "Home"); }
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "try Again");
                    return View(model);
                }

            }


            //  email not correct لو الميل مش صح بقى م الاول قفلة الاحتمال الأب 
            ModelState.AddModelError(string.Empty, " Invalid mail or Password");
            return View(model);

            // check data from db
            // redirect to specific page

        }

        //   1) entity يعنى انا عندى انتتى بحط فيها البروبرتى (application users : identity)
        //  2)  action control  وكنترول بحط فيه الدالة بتاعت جيت الى بعملها وبباصى للدالة اللوجين فيو موديل
        //    Account control {
        //     Get / login (  3) loginView model)
        //   4)  return view(model)
        // وبرجع الفيو بتاع التصميم

        #endregion


        #region Logout
        // Logout
        public async Task<ActionResult> Logout()    // / مش بتاخد حاجة
        { 
         await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
         
        }

        #endregion



    }
}
