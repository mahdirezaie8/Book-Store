using Book_Store.Domain.Dto;
using Book_Store.Domain.Entities;

namespace Book_Store._1.Domain.Contact.IRepositories
{
    public interface IBookRepository
    {
        public List<ShowBookDto> Get5NewBook();
        public List<ShowBookDto> GetAllBook();
        public int Add(Book book);
        public Book? GetBook(string name, int categoryid);
    }
}
