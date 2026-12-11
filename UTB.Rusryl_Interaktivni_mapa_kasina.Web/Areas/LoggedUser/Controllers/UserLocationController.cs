using Microsoft.AspNetCore.Mvc;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Web.Areas.LoggedUser.Controllers
{
    [Area(nameof(LoggedUser))]
    public class UserLocationController : Controller
    {
        public IActionResult UserLocationManagement()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
    }
}
