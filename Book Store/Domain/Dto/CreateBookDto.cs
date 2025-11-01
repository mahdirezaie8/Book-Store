namespace Book_Store.Domain.Dto
{
    public class CreateBookDto
    {
        public string Name { get; set; }
        public string Auther { get; set; }
        public decimal Price { get; set; }
        public int NumberOfPage { get; set; }
        public IFormFile? ProfileImage { get; set; }
        public int CategorieID { get; set; }
        public List<ShowCategoryDto> Categories { get; set; }
    }
}
