using Book_Store.App.Repositories;
using Book_Store.Domain.Dto;

namespace Book_Store.App.Servicies
{
    public class CategoryService
    {
        CategoryRepository CategoryRepository= new CategoryRepository();
        public ResultDto<List<ShowCategoryDto>> ShowAll()
        {
            var category=CategoryRepository.GetAll();
            if(category.Count()>0 )
            {
                return ResultDto<List<ShowCategoryDto>>.Success("",category);
            }
            else
            {
                return ResultDto<List<ShowCategoryDto>>.Failure("category is null");
            }
        }
    }
}
