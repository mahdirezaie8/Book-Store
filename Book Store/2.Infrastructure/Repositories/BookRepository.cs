using Book_Store._1.Domain.Contact.IRepositories;
using Book_Store.Domain.Dto;
using Book_Store.Domain.Entities;
using Book_Store.Infrastructure;

namespace Book_Store.Infrastructure.Repositories
{
    public class BookRepository: IBookRepository
    {
        private readonly AppDbContext dbContext;
        public BookRepository()
        {
            dbContext = new AppDbContext();
        }
        public List<ShowBookDto> Get5NewBook()
        {
            return dbContext.Books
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
            return dbContext.Books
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
            dbContext.Books.Add(book);
            dbContext.SaveChanges();
            return book.Id;
        }
        public Book? GetBook(string name,int categoryid)
        {
            return dbContext.Books
                .FirstOrDefault(b=>b.Name == name&&b.CategorieID==categoryid);
        }
    }
}
