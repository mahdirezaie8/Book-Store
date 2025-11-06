using Book_Store._1.Domain.Contact.IRepositories;
using Book_Store._1.Domain.Dto;
using Book_Store.Domain.Dto;
using Book_Store.Domain.Entities;
using Book_Store.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Book_Store.Infrastructure.Repositories
{
    public class CategoryRepository: ICategoryRepository
    {
        private readonly AppDbContext dbContext;
        public CategoryRepository()
        {
            dbContext = new AppDbContext();
        }
        public List<ShowCategoryDto> GetAll()
        {
            return dbContext.Categories
                .Select(c => new ShowCategoryDto
                {
                    Id = c.Id,
                    Title = c.Title,
                }).ToList();
        }
        public Category? GetCategoryById(int id)
        {
            return dbContext.Categories.FirstOrDefault(c => c.Id == id);
        }
        public void Delete(Category category)
        {
            dbContext.Categories.Remove(category);
            dbContext.SaveChanges();
        }
        public int add(Category category)
        {
            dbContext.Categories.Add(category);
            dbContext.SaveChanges();
            return category.Id;
        }
        public bool ExistCategoryByTitle(string title)
        {
            return dbContext.Categories
                .Any(c => c.Title.ToUpper() == title.ToUpper());
        }
        public void Update(int categoryid, string title)
        {
            dbContext.Categories
                .Where(c => c.Id == categoryid)
                .ExecuteUpdate(setters => setters
                .SetProperty(c => c.Title, title));
        }
        public UpdateCategoryDto GetCategoryDtoForUpdate(int categoryid)
        {
            return dbContext.Categories
                .Where(c => c.Id == categoryid)
                .Select(u => new UpdateCategoryDto
                {
                    Id = u.Id,
                    Title = u.Title,
                }).First();
        }
    }
}
