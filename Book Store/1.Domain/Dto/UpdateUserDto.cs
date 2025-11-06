using Book_Store.Domain.Enums;

namespace Book_Store._1.Domain.Dto
{
    public class UpdateUserDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public RoleEnum? Role { get; set; }
    }
}
