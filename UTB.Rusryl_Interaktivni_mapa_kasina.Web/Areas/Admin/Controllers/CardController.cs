using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Enums;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Web.Areas.Admin.Controllers
{
    [Area(nameof(Admin))]
    [Authorize(Roles = nameof(Roles.Admin))]
    public class CardController : Controller
    {
        ICardAppService _cardAppService;

        public CardController(ICardAppService cardAppService)
        {
            _cardAppService = cardAppService;
        }

        public IActionResult CardManagement(/*int id*/)
        {
            IList<Card> cards = _cardAppService.SelectAll();
            /*Card? card = _cardAppService.SelectById(id);
            if(card == null)
            {
                return NotFound();
            }*/
            return View(cards/*card*/);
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
    }
}
