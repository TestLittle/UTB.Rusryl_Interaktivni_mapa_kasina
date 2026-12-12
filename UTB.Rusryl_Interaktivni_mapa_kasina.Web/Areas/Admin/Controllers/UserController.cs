using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.ViewModels;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities.Interfaces;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Enums;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Web.Areas.Admin.Controllers
{
    [Area(nameof(Admin))]
    [Authorize(Roles = nameof(Roles.Admin))]
    public class UserController : Controller
    {
        IAccountService _accountService;

        public UserController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public IActionResult UserManagement()
        {
            IList<IUser<int>> users = _accountService.SelectAll();
            return View(users);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            EditAccountViewModel user = await _accountService.GetUserInfo(id);
            if(user == null)
            {
                return NotFound();
            }
            bool deleted = await _accountService.DeleteAccount(user.UserName);

            if (deleted)
            {
                return RedirectToAction(nameof(UserController.UserManagement));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditInfo(int id)
        {
            EditAccountViewModel user = await _accountService.GetUserInfo(id);
            if(user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> EditInfo(int id, EditAccountViewModel vm)
        {
            EditAccountViewModel user = await _accountService.GetUserInfo(id);
            if (ModelState.IsValid)
            {
                await _accountService.EditAccountInfo(user.UserName, vm);
            }
            return RedirectToAction(nameof(UserController.UserManagement));
        }
    }
}
