using Book_Store._1.Domain.Contact.IRepositories;
using Book_Store._1.Domain.Dto;
using Book_Store.Domain.Dto;
using Book_Store.Domain.Entities;
using Book_Store.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Book_Store.Infrastructure.Repositories
{
    public class UserRepository: IUserRepository
    {
        private readonly AppDbContext dbContext;
        public UserRepository()
        {
            dbContext = new AppDbContext();
        }
        public void add(User user)
        {
            dbContext.Users.Add(user);
            dbContext.SaveChanges();
        }
        public bool UserExist(LoginDto loginDto)
        {
            return dbContext.Users
                .Any(u => u.Username == loginDto.Username
                && u.Password == loginDto.Password);
        }
        public UserDto? GetUserByUsername(string username, string password)
        {
            return dbContext.Users.Where(u => u.Username == username && u.Password == password).Select(u => new UserDto()
            {
                Id = u.Id,
                Role = u.Role,
                IsActive = u.IsActive,
            }).FirstOrDefault();
        }
        public bool ExistUserByUsername(string username)
        {
            return dbContext.Users.Any(u => u.Username == username);
        }
        public List<ShowUserDto> GetAllUser()
        {
            return dbContext.Users.Select(u => new ShowUserDto()
            {
                Id = u.Id,
                Name = u.Name,
                Username = u.Username,
                Role = u.Role,
                IsActive = u.IsActive,
                CreateAt = u.CreateAt,
            }).ToList();
        }
        public void Delete(User user)
        {
            dbContext.Users.Remove(user);
            dbContext.SaveChanges();
        }
        public User? GetUserById(int id)
        {
            return dbContext.Users.FirstOrDefault(u => u.Id == id);
        }
        public void Active(int userid)
        {
            dbContext.Users
                .Where(u => u.Id == userid)
                .ExecuteUpdate(setters => setters
                .SetProperty(u => u.IsActive, true));
        }
        public void DeActive(int userid)
        {
            dbContext.Users
                .Where(u => u.Id == userid)
                .ExecuteUpdate(setters => setters
                .SetProperty(u => u.IsActive, false));
        }
        public UserDto? GetUserDtoById(int id)
        {
            return dbContext.Users
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    IsActive = u.IsActive,
                    Role = u.Role,
                }).FirstOrDefault(u => u.Id == id);
        }
        public UpdateUserDto GetUserForUpdate(int id)
        {
            return dbContext.Users.Where(u => u.Id == id).Select(u => new UpdateUserDto
            {
                Id=u.Id,
                Name = u.Name,
                Password = u.Password,
                Role = u.Role,
                Username = u.Username,
            }).First();
        }
        public bool Update(UpdateUserDto updateUserDto,int userid)
        {
            var user = GetUserById(userid);
            if (user != null)
            {
                if (!string.IsNullOrEmpty(updateUserDto.Name))
                {
                    user.Name = updateUserDto.Name;
                }
                if (!string.IsNullOrEmpty(updateUserDto.Username))
                {
                    user.Username = updateUserDto.Username;
                }
                if (updateUserDto.Role.HasValue)
                {
                    user.Role = updateUserDto.Role.Value;
                }
                if (!string.IsNullOrEmpty(updateUserDto.Password))
                {
                    user.Password = updateUserDto.Password;
                }
                dbContext.SaveChanges();
                return true;
            }
            else
                return false;
        }
    }
}
