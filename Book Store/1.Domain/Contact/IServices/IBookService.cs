using Book_Store.Domain.Dto;

namespace Book_Store._1.Domain.Contact.IServices
{
    public interface IBookService
    {
        public List<ShowBookDto> ShowBooks();
        public List<ShowBookDto> ShowAllBook();
        public ResultDto<bool> CreateBook(AddBookDto addBookDto);
    }
}
