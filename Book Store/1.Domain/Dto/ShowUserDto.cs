using Book_Store.Domain.Enums;

namespace Book_Store._1.Domain.Dto
{
    public class ShowUserDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public bool IsActive { get; set; }
        public RoleEnum Role { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
