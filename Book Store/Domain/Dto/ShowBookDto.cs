namespace Book_Store.Domain.Dto
{
    public class ShowBookDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Auther { get; set; }
        public decimal Price { get; set; }
        public int NumberOfPage { get; set; }
        public string? Image { get; set; }
    }
}
