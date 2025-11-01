using Book_Store.Domain.Dto;
using Book_Store.Domain.Entities;
using Book_Store.Domain.Infrastructure;

namespace Book_Store.App.Repositories
{
    public class BookRepository
    {
        AppDbContext _appDbContext=new AppDbContext();
        public List<ShowBookDto> Get5NewBook()
        {
            return _appDbContext.Books
                .OrderByDescending(b=>b.CreateAt)
                .Select(b => new ShowBookDto
                {
                    Name = b.Name,
                    Auther = b.Auther,
                    Price = b.Price,
                    NumberOfPage = b.NumberOfPage,
                    Image = b.Image,
                }).Take(5).ToList();
        }
        public List<ShowBookDto> GetAllBook()
        {
            return _appDbContext.Books
                .Select(b => new ShowBookDto
                {
                    Id = b.Id,
                    Name = b.Name,
                    Auther = b.Auther,
                    Price = b.Price,
                    NumberOfPage = b.NumberOfPage,
                    Image = b.Image,
                }).ToList();
        }
        public int Add(Book book)
        {
            _appDbContext.Books.Add(book);
            _appDbContext.SaveChanges();
            return book.Id;
        }
        public Book? GetBook(string name,int categoryid)
        {
            return _appDbContext.Books
                .FirstOrDefault(b=>b.Name == name&&b.CategorieID==categoryid);
        }
    }
}
