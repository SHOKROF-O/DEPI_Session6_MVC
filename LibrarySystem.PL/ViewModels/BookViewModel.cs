using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.PL.ViewModels
{
    public class BookViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(maximumLength: 100, MinimumLength = 2)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^(\d{10}|\d{13})$", ErrorMessage = "ISBN must be 10 or 13 numbers.")]
        public string ISBN { get; set; } = string.Empty;

        [Display(Name = "Publish Year")]
        [Range(1450, 2100)]
        public int PublishYear { get; set; }

        [Range(1, 10000)]
        public int Pages { get; set; }

        [DataType(DataType.Currency)]
        [Range(0, 100000)]
        public decimal Price { get; set; }

        [DataType(DataType.MultilineText)]
        [StringLength(500)]
        public string? Description { get; set; }

        [Display(Name = "Cover Image")]
        public IFormFile? CoverImage { get; set; }
        public string? CoverImageName { get; set; }

        [Display(Name = "Available")]
        public bool IsAvailable { get; set; }

        public Author? Author { get; set; }

        [Required(ErrorMessage = "Please choose an author.")]
        [Display(Name = "Author")]
        public int? AuthorId { get; set; }
    }
}
