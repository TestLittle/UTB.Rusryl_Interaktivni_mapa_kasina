using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Security.Claims;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Implementation;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;
using UTB.Rusryl_Interaktivni_mapa_kasina.Infrastructure.Database;
using UTB.Rusryl_Interaktivni_mapa_kasina.Web.Models;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Web.Controllers
{
    public class HomeController : Controller
    {
        ILocationAppService _locationAppService;
        ILocationKindAppService _locationKindAppService;
        ICommentAppService _commentAppService;
        IUserLocationAppService _userLocationAppService;

        public HomeController(ILocationAppService locationAppService, ILocationKindAppService locationKindAppService, ICommentAppService commentAppService, IUserLocationAppService userLocationAppService)
        {
            _locationAppService = locationAppService;
            _locationKindAppService = locationKindAppService;
            _commentAppService = commentAppService;
            _userLocationAppService = userLocationAppService;
        }

        public IActionResult Index()
        {
            List<MarkerModel> markers = new List<MarkerModel>();
            foreach(Location location in _locationAppService.SelectAll())
            {
                var kind = _locationKindAppService.SelectLocationKindName(location.LocationKindId);
                var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
                int.TryParse(userIdString, out int userId);

                bool visited = _userLocationAppService.IsVisited(userId, location.Id);
                markers.Add(new MarkerModel
                {
                    Id = location.Id,
                    Title = location.Name,
                    Type = (location.LocationTypeId == 1) ? "Lokace" : "Interaktivní",
                    Kind = kind,
                    Latitude = location.Latitude,
                    Longitude = location.Longitude,
                    Visited = visited
                });
            }
            ViewBag.Markers = JsonConvert.SerializeObject(markers);
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Comments(int? id)
        {
            IList<Comment> comments = new List<Comment>();
            if (id == null)
            {
                comments = _commentAppService.SelectAll();
            }
            else
            {
                comments = _commentAppService.SelectAllByLocation(id.Value);
            }
             
            return View(comments);
        }

        [HttpPost]
        public IActionResult SetVisited([FromBody] SetVisitedRequest request)
        {
            string userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdString, out int userId);

            _userLocationAppService.SetVisited(userId, request.LocationId, request.Visited);
            return Ok();
        }

        public class SetVisitedRequest
        {
            public int LocationId { get; set; }
            public bool Visited { get; set; }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
