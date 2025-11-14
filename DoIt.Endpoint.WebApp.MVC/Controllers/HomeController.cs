using DoIt.Domain.Core.CategoryAgg.AppServices;
using DoIt.Domain.Core.CategoryAgg.DTOs;
using DoIt.Domain.Core.ToDoAgg.AppServices;
using DoIt.Domain.Core.ToDoAgg.DTOs;
using DoIt.Endpoint.WebApp.MVC.DataBase;
using DoIt.Endpoint.WebApp.MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace DoIt.Endpoint.WebApp.MVC.Controllers
{
    public class HomeController(
        ICategoryAppServices _categoryAppServices,
        IToDoAppServices _toDoAppServices) : Controller
    {
        public IActionResult Index(FilterFormModelView model)
        {
            ViewData["UserFullName"] = CurrentUser.FullName;
            ViewData["CategoryList"] = _categoryAppServices.LoadCategoryList(CurrentUser.Id);
            ViewData["DoToList"] = _toDoAppServices.LoadToDoList(new ToDoFilterDTO()
            {
                UserId = CurrentUser.Id,
                CategoryId = model.CategoryId,
                FilterStatus = model.FilterStatus,
                SearchInput = model.SearchInput,
                sortBy = model.sortBy
            });
            return View(model);
        }

        public IActionResult LogOut()
        {
            CurrentUser.Clear();
            return RedirectToAction("Login", "Authentication");
        }

        #region ToDo
        [HttpPost]
        public IActionResult AddNewTask(NewTaskViewModel model)
        {
            var validations = new List<(bool Condition, string ErrorMessage)>
            {
                (model.Title.Length > 50, "طول عنوان نباید از 50 کاراکتر بیشتر باشد"),
                (model.Deadline <= DateTime.Now, "مهلت انجام نمیتواند تاریخ گذشته باشد"),
                (model.Description.Length > 150, "طول توضیحات نباید بیشتر از 150 کاراکتر باشد")
            };

            foreach (var (condition, errorMessage) in validations)
            {
                if (!condition) continue;
                TempData["Error"] = errorMessage;
                return RedirectToAction("Index");
            }

            var result = _toDoAppServices.Add(new NewToDoDTO()
            {
                CategoryId = model.CategoryId,
                Description = model.Description,
                DueDate = DateTime.Now,
                Title = model.Title,
                UserId = CurrentUser.Id
            });

            if (!result.IsSuccess)
                TempData["Error"] = result.Message;
            return RedirectToAction("Index");
        }

        public IActionResult CompleteTask(Guid id)
        {
            _toDoAppServices.Complete(id, CurrentUser.Id);
            return RedirectToAction("Index");
        }

        public IActionResult DeleteTask(Guid id)
        {
            _toDoAppServices.Delete(id, CurrentUser.Id);
            return RedirectToAction("Index");
        }
        #endregion

        #region Category
        [HttpPost]
        public IActionResult AddNewCategory(NewCategoryModelView model)
        {
            if (model.Title.Length > 32)
            {
                TempData["Error"] = "طول عنوان دسته بندی نباید بیشتر از 32 کاراکتر باشد";
                return RedirectToAction("Index");
            }

            var result = _categoryAppServices.AddNewCategory(new NewCategoryDTO()
            {
                Title = model.Title,
                UserId = CurrentUser.Id
            });

            if (!result.IsSuccess)
                TempData["Error"] = result.Message;
            return RedirectToAction("Index");
        }

        public IActionResult DeleteCategory(Guid id)
        {
            var result = _categoryAppServices.Delete(id, CurrentUser.Id);
            if (!result.IsSuccess)
                TempData["Error"] = result.Message;

            return RedirectToAction("Index");
        }
        #endregion

    }
}
