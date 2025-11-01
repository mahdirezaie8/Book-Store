using System.ComponentModel.DataAnnotations.Schema;

namespace Book_Store.Domain.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Auther { get; set; }
        public decimal Price { get; set; }
        public int NumberOfPage { get; set; }
        public string? Image { get; set; }
        [NotMapped]
        public IFormFile? ProfileImg { get; set; }
        public DateTime CreateAt { get; set; }
        public Category Categorie { get; set; }
        public int CategorieID { get; set; }

    }
}
