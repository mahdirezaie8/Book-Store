using Book_Store.Domain.Enums;

namespace Book_Store.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool IsActive { get; set; }=false;
        public RoleEnum Role { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
