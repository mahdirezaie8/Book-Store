using Book_Store._1.Domain.Contact.IRepositories;
using Book_Store._1.Domain.Contact.IServices;
using Book_Store._1.Domain.Dto;
using Book_Store.Domain.Dto;
using Book_Store.Domain.Entities;
using Book_Store.Infrastructure.Repositories;

namespace Book_Store.Domain.Servicies
{
    public class UserService: IUserService
    {
        IUserRepository userRepository=new UserRepository();
        public ResultDto<UserDto> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return ResultDto<UserDto>.Failure("please fill in the fields");
            }
            else
            {
                var user = userRepository.GetUserByUsername(username, password);
                if (user != null)
                {
                    return ResultDto<UserDto>.Success("successfull",user);
                }
                else
                {
                    return ResultDto<UserDto>.Failure("user not found");
                }
            }
        }
        public ResultDto<bool> Register(UserRegisterDto userRegister)
        {
            if(string.IsNullOrEmpty(userRegister.Username)
                &&string.IsNullOrEmpty(userRegister.Password)
                &&string.IsNullOrEmpty(userRegister.Name))
            {
                return ResultDto<bool>.Failure("please fill the fild");
            }
            else
            {
                var olduser=userRepository.ExistUserByUsername(userRegister.Username);
                if (olduser)
                {
                    return ResultDto<bool>.Failure("this username exist");
                }
                else
                {
                    var newuser = new User()
                    {
                        Name=userRegister.Name,
                        Username=userRegister.Username,
                        Password=userRegister.Password,
                        Role=userRegister.Role,
                        CreateAt=DateTime.Now,
                    };
                    userRepository.add(newuser);
                    return ResultDto<bool>.Success("register is success");
                }
            }
        }
        public List<ShowUserDto> GetShowUsers()
        {
            var users=userRepository.GetAllUser();
            if (users.Count > 0)
            {
                return users;
            }
            else
                throw new Exception("user not found");
        }
        public ResultDto<bool> Delete(int userid)
        {
            var user=userRepository.GetUserById(userid);
            if (user != null)
            {
                userRepository.Delete(user);
                return ResultDto<bool>.Success("حذف با موفقیت انجام شد.");
            }
            else
                return ResultDto<bool>.Failure("یوزر با این ایدی پیدا نشد.");
        }
        public bool ToggleActive(int userid)
        {
            var user= userRepository.GetUserDtoById(userid);
            if(user != null && user.IsActive == false)
            {
                userRepository.Active(user.Id);
                return true;
            }
            else if(user != null && user.IsActive == true)
            {
                userRepository.DeActive(user.Id);
                return true;
            }
            else
                return false;
        }
        public UpdateUserDto GetUserForUpdate(int id)
        {
            return userRepository.GetUserForUpdate(id);
        }
        public bool UpdateUser(UpdateUserDto updateUserDto, int userid)
        {
            return userRepository.Update(updateUserDto, userid);
        }
    }
}
