namespace LibrarySystem.DAL.Models
{
    public class Book : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int PublishYear { get; set; }
        public int Pages { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public string? CoverImageName { get; set; }
        public bool IsAvailable { get; set; }

        // Many Books => One Author
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;
    }
}
