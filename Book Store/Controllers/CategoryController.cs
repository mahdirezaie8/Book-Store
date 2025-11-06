using Book_Store._1.Domain.Contact.IServices;
using Book_Store._1.Domain.Dto;
using Book_Store.Domain.Servicies;
using Microsoft.AspNetCore.Mvc;

namespace Book_Store.Controllers
{
    public class CategoryController : Controller
    {
        ICategoryService categoryService = new CategoryService();
        public IActionResult Home()
        {
            var categories = categoryService.ShowAll();
            return View(categories.Data);
        }
        [HttpGet]
        public IActionResult DeleteCategory(int id)
        {
            var success = categoryService.Delete(id);
            return RedirectToAction("Home");
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(CreateCategoryDto createCategory)
        {
            var success = categoryService.CreateCategory(createCategory.Title);
            if(success.IsSuccess)
            {
                return RedirectToAction("Home");
            }
            else
            {
                ViewBag.error = success.Message;
                return View("Add");
            }
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var category=categoryService.GetCategoryDtoForUpdate(id);
            return View(category);
        }
        [HttpPost]
        public IActionResult Update(UpdateCategoryDto update)
        {
           var success= categoryService.UpdateCategory(update.Id, update.Title);
            if (success.IsSuccess)
            {
                return RedirectToAction("Home");
            }
            else
            {
                ViewBag.error = success.Message;
                var category = categoryService.GetCategoryDtoForUpdate(update.Id);
                return View(category);
            }
        }
    }
}
