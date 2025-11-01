using Book_Store.App.Repositories;
using Book_Store.App.Servicies;
using Book_Store.Domain.Dto;
using Book_Store.Domain.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Book_Store.Controllers
{
    public class BookController : Controller
    {
        BookService bookService=new BookService();
        CategoryService categoryService=new CategoryService();
        public IActionResult Index()
        {
            var books =bookService.ShowAllBook();
            return View(books);
        }
        public IActionResult Add()
        {
            var categories = categoryService.ShowAll();
            var create=new CreateBookDto() { Categories=categories.Data};
            return View(create);
        }
        [HttpPost]
        public IActionResult Add(CreateBookDto createBookDto)
        {
            var book=new AddBookDto()
            {
                Auther=createBookDto.Auther,
                CategorieID=createBookDto.CategorieID,
                Name=createBookDto.Name,
                NumberOfPage=createBookDto.NumberOfPage,
                Price=createBookDto.Price,
                ProfileImage=createBookDto.ProfileImage,
            };
          var issuccess= bookService.CreateBook(book);
            return RedirectToAction(issuccess.Message);
        }
    }
}
