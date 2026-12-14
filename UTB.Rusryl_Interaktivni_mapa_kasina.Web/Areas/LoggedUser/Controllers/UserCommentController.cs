using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UTB.Rusryl_Interaktivni_mapa_kasina.Application.Abstraction;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Entities;
using UTB.Rusryl_Interaktivni_mapa_kasina.Domain.Enums;
using UTB.Rusryl_Interaktivni_mapa_kasina.Web.Areas.Admin.Controllers;

namespace UTB.Rusryl_Interaktivni_mapa_kasina.Web.Areas.LoggedUser.Controllers
{
    [Area(nameof(LoggedUser))]
    [Authorize(Roles = nameof(Roles.LoggedUser))]
    public class UserCommentController : Controller
    {
        ICommentAppService _commentAppService;
        public UserCommentController(ICommentAppService commentAppService)
        {
            _commentAppService = commentAppService;
        }

        public IActionResult UserCommentManagement()
        {
            string? userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdString, out int userId);

            IList<Comment> comments = _commentAppService.SelectAllByUser(userId);

            return View(comments);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Create(Comment comment)
        {
            string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int.TryParse(userIdClaim, out int userId);

            comment.UserId = userId;
            _commentAppService.Create(comment);
            return RedirectToAction(nameof(UserCommentController.UserCommentManagement));
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            bool deleted = _commentAppService.Delete(id);

            if (deleted)
            {
                return RedirectToAction(nameof(UserCommentController.UserCommentManagement));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
