using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Enums;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Web.Areas.LoggedUser.Controllers
{
    [Area(nameof(LoggedUser))]
    [Authorize(Roles = nameof(Roles.LoggedUser))]
    public class CardController : Controller
    {
        ICardAppService _cardAppService;
        IAccountService _accountService;

        public CardController(ICardAppService cardAppService, IAccountService accountService)
        {
            _cardAppService = cardAppService;
            _accountService = accountService;
        }

        public async Task<IActionResult> CardManagement()
        {
            int? cardId = await _accountService.GetUserCardId(User.Identity.Name);
            if(cardId == null)
            {
                return View();
            }
            Card? card = _cardAppService.SelectById((int)cardId);
            if(card == null)
            {
                return NotFound();
            }
            return View(card);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Create(Card card)
        {
            if (ModelState.IsValid)
            {
                _cardAppService.Create(card);
                return RedirectToAction(nameof(CardController.CardManagement));
            }
            
            return View(card);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            bool deleted = _cardAppService.Delete(id);
            if (deleted)
            {
                return RedirectToAction(nameof(CardController.CardManagement));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Card? card = _cardAppService.SelectById(id);
            if(card != null)
            {
                return View(card);
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Card card)
        {
            bool edited = _cardAppService.Edit(card);
            if (edited)
            {
                return RedirectToAction(nameof(CardController.CardManagement));
            }
            return NotFound();
        }
    }
}
