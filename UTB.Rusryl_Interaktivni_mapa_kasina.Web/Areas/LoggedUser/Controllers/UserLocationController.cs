using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Enums;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Web.Areas.LoggedUser.Controllers
{
    [Area(nameof(LoggedUser))]
    [Authorize(Roles = nameof(Roles.LoggedUser))]
    public class UserLocationController : Controller
    {
        ILocationAppService _locationAppService;
        IUserLocationAppService _userLocationAppService;
        public UserLocationController(ILocationAppService locationAppService, IUserLocationAppService userLocationAppService)
        {
            _locationAppService = locationAppService;
            _userLocationAppService = userLocationAppService;
        }

        public IActionResult UserLocationManagement()
        {
            string? userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdString, out int userId);

            IList<UserLocation> userLocations = _userLocationAppService.SelectByUserId(userId);
            IList<Location> locations = new List<Location>();
            foreach(UserLocation userLocation in userLocations)
            {
                Location? location = _locationAppService.SelectById(userLocation.LocationId);
                locations.Add(location);
            }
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
                location.LocationTypeId = 1;
                _locationAppService.Create(location);

                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);
                UserLocation userLocation = new UserLocation()
                {
                    UserId = userId,
                    LocationId = location.Id
                };
                _userLocationAppService.Create(userLocation);
                return RedirectToAction(nameof(UserLocationController.UserLocationManagement));
            }
            return View(location);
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
