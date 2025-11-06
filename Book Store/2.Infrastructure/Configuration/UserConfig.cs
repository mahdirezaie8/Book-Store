using Book_Store.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Book_Store.Infrastructure.Configuration
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(u => u.Name).HasMaxLength(300);
            builder.Property(u => u.Username).IsRequired().HasMaxLength(300);
            builder.Property(u => u.Password).HasMaxLength(200);
        }
    }
}
