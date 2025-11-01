using Book_Store.Domain.Dto;
using Book_Store.Domain.Infrastructure;

namespace Book_Store.App.Repositories
{
    public class CategoryRepository
    {
        AppDbContext dbContext= new AppDbContext();
        public List<ShowCategoryDto> GetAll()
        {
            return dbContext.Categories
                .Select(c=>new ShowCategoryDto
            {
                Id = c.Id,
                Title = c.Title,
            }).ToList();
        }
    }
}
