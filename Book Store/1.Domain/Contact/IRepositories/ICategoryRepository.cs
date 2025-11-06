using Book_Store._1.Domain.Dto;
using Book_Store.Domain.Dto;
using Book_Store.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Book_Store._1.Domain.Contact.IRepositories
{
    public interface ICategoryRepository
    {
        public List<ShowCategoryDto> GetAll();
        public Category? GetCategoryById(int id);
        public void Delete(Category category);
        public int add(Category category);
        public bool ExistCategoryByTitle(string title);
        public void Update(int categoryid, string title);
        public UpdateCategoryDto GetCategoryDtoForUpdate(int categoryid);
    }
}
