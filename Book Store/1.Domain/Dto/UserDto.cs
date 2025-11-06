using Book_Store.Domain.Enums;

namespace Book_Store.Domain.Dto
{
    public class UserDto
    {
        public int Id { get; set; }
        public bool IsActive { get; set; } 
        public RoleEnum Role { get; set; }
    }
}
