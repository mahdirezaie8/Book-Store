using Book_Store._1.Domain.Contact.IRepositories;
using Book_Store._1.Domain.Contact.IServices;
using Book_Store._1.Domain.Dto;
using Book_Store.Domain.Dto;
using Book_Store.Domain.Entities;
using Book_Store.Infrastructure.Repositories;

namespace Book_Store.Domain.Servicies
{
    public class CategoryService: ICategoryService
    {
        ICategoryRepository CategoryRepository= new CategoryRepository();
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
        public ResultDto<bool> Delete(int categoryid)
        {
            var category=CategoryRepository.GetCategoryById(categoryid);
            if (category != null)
            {
                CategoryRepository.Delete(category);
                return ResultDto<bool>.Success("حذف با موفقیت انجام شد.");
            }
            else
                return ResultDto<bool>.Failure("یوزر با این ایدی پیدا نشد.");
        }
        public ResultDto<bool> CreateCategory(string title)
        {
            if (string.IsNullOrEmpty(title))
            {
              return ResultDto<bool>.Failure("please fill the fild");
            }
            else
            {
                var oldcategory = CategoryRepository.ExistCategoryByTitle(title);
                if (oldcategory)
                {
                   return ResultDto<bool>.Failure("this category exist");
                }
                else
                {
                    var newcategory = new Category
                    {
                        Title = title
                    };
                    int newcategoryid=CategoryRepository.add(newcategory);
                   return ResultDto<bool>.Success("success");
                }
            }
        }
       public ResultDto<bool> UpdateCategory(int categoryid,string title)
        {

            if (!string.IsNullOrEmpty(title))
            {
                var oldcatecory = CategoryRepository.ExistCategoryByTitle(title);
                if (oldcatecory)
                {
                    return ResultDto<bool>.Failure("this title exist");
                }
                else
                {
                    CategoryRepository.Update(categoryid, title);
                    return ResultDto<bool>.Success("success");
                }
            }
            else
                return ResultDto<bool>.Failure("please fill the fild");
        }
        public UpdateCategoryDto GetCategoryDtoForUpdate(int categoryid)
        {
            return CategoryRepository.GetCategoryDtoForUpdate(categoryid);
        }

    }
}
