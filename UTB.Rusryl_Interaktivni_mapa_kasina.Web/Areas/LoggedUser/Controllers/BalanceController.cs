using Microsoft.AspNetCore.Mvc;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Web.Areas.LoggedUser.Controllers
{
    [Area(nameof(LoggedUser))]
    public class BalanceController : Controller
    {
        IAccountService _accountService;

        public BalanceController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        public IActionResult AddBalance()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddBalance(double updateBalance)
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrWhiteSpace(username) || updateBalance < 100)
            {
                ModelState.AddModelError(string.Empty, "Zadejte částku alespoň 100 žetonů.");
                return View();
            }

            int? cardId = await _accountService.GetUserCardId(username);
            if (cardId == null)
            {
                ModelState.AddModelError(string.Empty, "Pro doplnění žetonů musíte nejprve přidat platební kartu.");
                return View();
            }

            await _accountService.UpdateUserBalance(username, updateBalance);
            return RedirectToAction(nameof(BalanceController.AddBalance));
        }
    }
}
