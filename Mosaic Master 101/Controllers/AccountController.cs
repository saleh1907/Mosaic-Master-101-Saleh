using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Mosaic_Master_101.Models;
using Mosaic_Master_101.ViewModels.UserViewModels;

namespace Mosaic_Master_101.Controllers
{
    public class AccountController(UserManager<AppUser> _usermanager,SignInManager<AppUser> _signInManager) : Controller
    {
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            AppUser user = new()
            {
                Email = vm.Email,
                UserName=vm.Email,
                FullName=vm.FullName

            };

            var result = await _usermanager.CreateAsync(user, vm.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {

                    ModelState.AddModelError("", error.Description);
                }
                return View(vm);
            }
            await _signInManager.SignInAsync(user,false);

            return RedirectToAction("Index", "Home");
        }


        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var user = await _usermanager.FindByEmailAsync(vm.Email);

            if(user is null)
            {
                ModelState.AddModelError("", "Username or password is wrong");
                return View(vm);
            }


           var result= await _signInManager.PasswordSignInAsync(user, vm.Password, false, true);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Username or password is wrong");
                return View(vm);
            }
            return RedirectToAction("Index", "Home");
        }

    }

   
}

