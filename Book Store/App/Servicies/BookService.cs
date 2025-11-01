using Book_Store.App.Repositories;
using Book_Store.Domain.Dto;
using Book_Store.Domain.Entities;

namespace Book_Store.App.Servicies
{
    public class BookService
    {
        BookRepository bookRepository = new BookRepository();
        FileService fileService = new FileService();
        public List<ShowBookDto> ShowBooks()
        {
            var books = bookRepository.Get5NewBook();
            if (books.Count() > 0)
            {
                return books;
            }
            else
                throw new Exception("book not found");
        }
        public List<ShowBookDto> ShowAllBook()
        {
            var books = bookRepository.GetAllBook();
            if (books.Count() > 0)
            {
                return books;
            }
            else
                throw new Exception("book not found");
        }
        public ResultDto<bool> CreateBook(AddBookDto addBookDto)
        {
            if (string.IsNullOrEmpty(addBookDto.Name) || addBookDto.CategorieID == 0)
            {
                return ResultDto<bool>.Failure("please fill the fild");
            }
            else
            {
                var oldbook=bookRepository.GetBook(addBookDto.Name, addBookDto.CategorieID);
                if (oldbook != null)
                {
                    return ResultDto<bool>.Failure("this book exist");
                }
                else
                {
                    string image = null;
                    if(addBookDto.ProfileImage != null)
                    {
                        image = fileService.Upload(addBookDto.ProfileImage, "Img");
                    }
                    var book = new Book()
                    {
                        Name = addBookDto.Name,
                        Auther = addBookDto.Auther,
                        CreateAt = DateTime.Now,
                        CategorieID = addBookDto.CategorieID,
                        NumberOfPage = addBookDto.NumberOfPage,
                        Price = addBookDto.Price,
                        Image = image
                    };
                   int bookid= bookRepository.Add(book);
                    return ResultDto<bool>.Success("Create Book is successful");
                }
            }
        }
    }
}
