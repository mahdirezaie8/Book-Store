using Book_Store._1.Domain.Contact.IServices;
using Book_Store.Domain.Dto;
using Book_Store.Domain.Servicies;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Book_Store.Controllers
{
    public class BookController : Controller
    {
        IBookService bookService=new BookService();
        ICategoryService categoryService=new CategoryService();
        public IActionResult Index()
        {
            var books =bookService.ShowAllBook();
            return View(books);
        }
        [HttpGet]
        public IActionResult Add()
        {
            var categories = categoryService.ShowAll();
            ViewBag.Categories = categories.Data;
            return View();
        }
        [HttpPost]
        public IActionResult Add(AddBookDto addBookDto)
        {
          var issuccess= bookService.CreateBook(addBookDto);
            return RedirectToAction("Add");
        }
    }
}
