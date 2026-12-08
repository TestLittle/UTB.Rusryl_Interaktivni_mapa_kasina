using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.ViewModels;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Enums;
using UTB.Rusryl_Interaktivni_mapa_kasina.Web.Controllers;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Web.Areas.Security.Controllers
{
    [Area("Security")]
    public class AccountController : Controller
    {
        IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public IActionResult Registration()
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Registration(RegistrationViewModel registrationVM)
        {
            if (ModelState.IsValid)
            {
                string[] errors = await _accountService.Registration(registrationVM, Roles.LoggedUser);

                if(errors == null)
                {
                    LoginViewModel loginVM = new LoginViewModel()
                    {
                        UserName = registrationVM.UserName,
                        Password = registrationVM.Password
                    };

                    bool isLogged = await _accountService.Login(loginVM);

                    if (isLogged)
                    {
                        return RedirectToAction(nameof(HomeController.Index), nameof(HomeController).Replace(nameof(Controller), String.Empty), new { area = String.Empty });
                    }
                    else
                    {
                        return RedirectToAction(nameof(Login));
                    }
                }
            }
            return View(registrationVM);
        }

        public IActionResult Login()
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginVM)
        {
            if (ModelState.IsValid)
            {
                bool isLogged = await _accountService.Login(loginVM);

                if (isLogged)
                {
                    return RedirectToAction(nameof(HomeController.Index), nameof(HomeController).Replace(nameof(Controller), String.Empty), new { area = String.Empty });
                }
                loginVM.LoginFailed = true;
            }
            return View(loginVM);
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _accountService.Logout();
            return RedirectToAction(nameof(Login));
        }

        [Authorize]
        [HttpGet]
        public IActionResult EditAccInfo()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditInfo()
        {
            return RedirectToAction(nameof(AccountController.Login));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAccount()
        {
            string? username = User.Identity?.Name;
            if (username == null)
            {
                return Unauthorized();
            }

            bool deleted = await _accountService.DeleteAccount(username);
            if (!deleted)
            {
                return NotFound();
            }

            await _accountService.Logout();
            return RedirectToAction(nameof(AccountController.Login));
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditInfo(EditAccountViewModel vm)
        {
            if (ModelState.IsValid)
            {
                await _accountService.EditAccountInfo(vm);
            }
            return RedirectToAction(nameof(AccountController.EditInfo));
        }
    }
}
