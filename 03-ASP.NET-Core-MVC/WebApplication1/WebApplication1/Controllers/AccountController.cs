using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApplication1.Models;
using WebApplication1.ViewModel;

namespace WebApplication1.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AccountController
            (UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SaveRegister(RegisterUserViewModel UserViewModel)
        {
            if (ModelState.IsValid)
            {
                //Mapping
                ApplicationUser appUser = new ApplicationUser()
                {
                    UserName = UserViewModel.UserName,
                    Address = UserViewModel.Address,
                    PasswordHash = UserViewModel.Password,
                };
                //Save database
                IdentityResult result = await userManager.CreateAsync(appUser,UserViewModel.Password);
                if (result.Succeeded) 
                {
                    // assign to role
                    await userManager.AddToRoleAsync(appUser, "Admin");
                    //Cookie
                    await signInManager.SignInAsync(appUser, isPersistent: false);
                    return RedirectToAction("Index", "Department");
                }
                foreach (var item in result.Errors) 
                {
                    ModelState.AddModelError("", item.Description);
                }
            }
            return View("Register", UserViewModel);
        }
        public IActionResult Login()
        {
            return View("Login");
        }
        [HttpPost]
        public async Task<IActionResult> SaveLogin(LoginUserViewModel userViewModel) 
        {
            if (ModelState.IsValid)
            {
                //Check Found
                ApplicationUser appUser =
                    await userManager.FindByNameAsync(userViewModel.Name);
                if (appUser != null) 
                {
                    bool found =
                        await userManager.CheckPasswordAsync(appUser, userViewModel.Password);
                    if (found)
                    {
                        List<Claim> Claims = new List<Claim>();
                        Claims.Add(new Claim("UserAddress", appUser.Address));

                        await signInManager.SignInWithClaimsAsync(appUser, userViewModel.RememperMe, Claims);
                        //await signInManager.SignInAsync(appUser, userViewModel.RememperMe);
                        return RedirectToAction("Index", "Department");
                    }
                }
                ModelState.AddModelError("", "UserName Or Password is Wrong");
            }
            return View("Login", userViewModel);
        }
        public async Task<IActionResult> SignOut()
        {
            await signInManager.SignOutAsync();
            return View("Login");
        }
    }
}
