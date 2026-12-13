using System.Security.Claims;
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
        IUserLocationAppService _userLocationAppService;

        public LocationController(ILocationAppService locationAppService, IUserLocationAppService userLocationAppService)
        {
            _locationAppService = locationAppService;
            _userLocationAppService = userLocationAppService;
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

                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);
                UserLocation userLocation = new UserLocation()
                {
                    UserId = userId,
                    LocationId = location.Id
                };
                _userLocationAppService.Create(userLocation);
                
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
            if(location == null)
            {
                return NotFound();
            }
            return View(location);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Edit(Location location)
        {
            if(location != null)
            {
                _locationAppService.Edit(location);
            }
            return RedirectToAction(nameof(LocationController.PinManagement));
        }
    }
}
