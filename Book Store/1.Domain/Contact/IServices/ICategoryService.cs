using Book_Store._1.Domain.Dto;
using Book_Store.Domain.Dto;

namespace Book_Store._1.Domain.Contact.IServices
{
    public interface ICategoryService
    {
        public ResultDto<List<ShowCategoryDto>> ShowAll();
        public ResultDto<bool> Delete(int categoryid);
        public ResultDto<bool> CreateCategory(string title);
        public ResultDto<bool> UpdateCategory(int categoryid, string title);
        public UpdateCategoryDto GetCategoryDtoForUpdate(int categoryid);
    }
}
