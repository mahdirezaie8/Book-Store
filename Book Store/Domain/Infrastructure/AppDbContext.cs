using Book_Store.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Book_Store.Domain.Infrastructure
{
    public class AppDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=mahdire82\SQLEXPRESS; Initial Catalog = Book Shop; Integrated Security = True; Trust Server Certificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().Property(b => b.Name).IsRequired().HasMaxLength(300);
            modelBuilder.Entity<Book>().Property(b => b.Auther).HasMaxLength(300);
            modelBuilder.Entity<Category>().Property(b => b.Title).IsRequired().HasMaxLength(300);
            //modelBuilder.Entity<Book>().has
        }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
