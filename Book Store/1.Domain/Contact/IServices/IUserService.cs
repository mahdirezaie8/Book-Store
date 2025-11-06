using Book_Store._1.Domain.Dto;
using Book_Store.Domain.Dto;

namespace Book_Store._1.Domain.Contact.IServices
{
    public interface IUserService
    {
        public ResultDto<UserDto> Login(string username, string password);
        public ResultDto<bool> Register(UserRegisterDto userRegister);
        public List<ShowUserDto> GetShowUsers();
        public ResultDto<bool> Delete(int userid);
        public bool ToggleActive(int userid);
        public UpdateUserDto GetUserForUpdate(int id);
        public bool UpdateUser(UpdateUserDto updateUserDto, int userid);
    }
}
