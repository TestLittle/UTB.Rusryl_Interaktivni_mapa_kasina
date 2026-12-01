using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Enums;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Web.Areas.Admin.Controllers
{
    [Area(nameof(Admin))]
    [Authorize(Roles = nameof(Roles.Admin))]
    public class LocationController : Controller
    {
        ILocationAppService _locationAppService;

        public LocationController(ILocationAppService locationAppService)
        {
            _locationAppService = locationAppService;
        }

        public IActionResult PinManagement()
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
            if (ModelState.IsValid)
            {
                _locationAppService.Create(location);
                return RedirectToAction(nameof(LocationController.PinManagement));
            }
            return View(location);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            bool deleted = _locationAppService.Delete(id);

            if (deleted)
            {
                return RedirectToAction(nameof(LocationController.PinManagement));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Location? location = _locationAppService.SelectById(id);
            return location == null ? NotFound() : View(location);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Edit(Location location)
        {
            if (!ModelState.IsValid)
            {
                return View(location);
            }

            if (_locationAppService.SelectById(location.Id) == null)
            {
                return NotFound();
            }

            _locationAppService.Edit(location);
            return RedirectToAction(nameof(LocationController.PinManagement));
        }
    }
}
