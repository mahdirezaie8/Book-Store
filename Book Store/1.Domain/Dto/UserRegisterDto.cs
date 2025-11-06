using Book_Store.Domain.Enums;

namespace Book_Store.Domain.Dto
{
    public class UserRegisterDto
    {
        public string Name { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public RoleEnum Role { get; set; }
    }
}
