using DoIt.Domain.Core.UserAgg.AppServices;
using DoIt.Domain.Core.UserAgg.DTOs;
using DoIt.Endpoint.WebApp.MVC.DataBase;
using DoIt.Endpoint.WebApp.MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace DoIt.Endpoint.WebApp.MVC.Controllers
{
    public class AuthenticationController(
        IUserAppServices _userApp) 
        : Controller
    {
        #region Login
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            var result = _userApp.Authentication(new AuthenticationDataDTO()
            {
                Username = model.Username,
                Password = model.Password
            });

            if (result.IsSuccess)
            {
                CurrentUser.Set(result.Data.Id, result.Data.Username, result.Data.FullName);
                return RedirectToAction("Index", "Home");
            }

            ViewData["Error"] = result.Message;
            return View(model);
        }
        #endregion

        #region Register
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModels model)
        {
            var validations = new List<(bool Condition, string ErrorMessage)>
            {
                (model.Username.Length > 32, "طول نام کاربری نباید بیشتر از 32 کاراکتر باشد"),
                (model.Password != model.ConfirmPassword, "رمز عبور های وارد شده مشابه نیست"),
                (model.FirstName.Length > 32, "طول نام نباید بیشتر از 32 کاراکتر باشد"),
                (model.LastName.Length > 32, "طول نام خانوادگی نباید بیشتر از 32 کاراکتر باشد")
            };

            foreach (var (condition, errorMessage) in validations)
            {
                if (!condition) continue;
                ViewData["Error"] = errorMessage;
                return View(model);
            }

            var result = _userApp.Register(new NewUserDTO()
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Username = model.Username,
                PasswordHash = model.Password
            });

            if(result.IsSuccess) return RedirectToAction("Login");
                
            ViewData["Error"] = result.Message;
            return View(model);
        }
        #endregion
    }
}







