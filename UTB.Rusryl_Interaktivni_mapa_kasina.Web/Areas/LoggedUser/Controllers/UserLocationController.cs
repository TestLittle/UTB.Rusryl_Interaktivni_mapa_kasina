using Microsoft.AspNetCore.Mvc;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Web.Areas.LoggedUser.Controllers
{
    [Area(nameof(LoggedUser))]
    public class UserLocationController : Controller
    {
        ILocationAppService _locationAppService;
        public UserLocationController(ILocationAppService locationAppService)
        {
            _locationAppService = locationAppService;
        }

        public IActionResult UserLocationManagement()
        {
            IList<Location> locations = _locationAppService.SelectAll();
            return View(locations);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Create(Location location)
        {
            location.LocationTypeId = 1;
            _locationAppService.Create(location);
            return RedirectToAction(nameof(UserLocationController.UserLocationManagement));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Location? location = _locationAppService.SelectById(id);
            if(location != null)
            {
                return View(location);
            }
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Edit(Location location)
        {
            if(location != null)
            {
                location.LocationTypeId = 1;
                _locationAppService.Edit(location);
            }
            return RedirectToAction(nameof(UserLocationController.UserLocationManagement));
        }
    }
}
