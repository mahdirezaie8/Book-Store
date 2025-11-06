using Book_Store._1.Domain.Dto;
using Book_Store.Domain.Dto;
using Book_Store.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Book_Store._1.Domain.Contact.IRepositories
{
    public interface IUserRepository
    {
        public void add(User user);
        public bool UserExist(LoginDto loginDto);
        public UserDto? GetUserByUsername(string username, string password);
        public bool ExistUserByUsername(string username);
        public List<ShowUserDto> GetAllUser();
        public void Delete(User user);
        public User? GetUserById(int id);
        public void Active(int userid);
        public void DeActive(int userid);
        public UserDto? GetUserDtoById(int id);
        public UpdateUserDto GetUserForUpdate(int id);
        public bool Update(UpdateUserDto updateUserDto, int userid);
    }
}
