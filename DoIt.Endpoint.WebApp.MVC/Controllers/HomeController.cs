using DoIt.Endpoint.WebApp.MVC.DataBase;
using Microsoft.AspNetCore.Mvc;

namespace DoIt.Endpoint.WebApp.MVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult All()
        {
            ViewData["UserFullName"] = CurrentUser.FullName;
            return View();
        }

        public IActionResult LogOut()
        {
            CurrentUser.Clear();
            return RedirectToAction("Login", "Authentication");
        }
    }
}
