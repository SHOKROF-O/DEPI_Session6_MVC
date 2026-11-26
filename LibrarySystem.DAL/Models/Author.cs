using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.DAL.Models
{
    public class Author : BaseEntity
    {
        [Required(ErrorMessage = "Name is Required!")]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = string.Empty;

        [StringLength(50)]
        public string? Nationality { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Birth Date")]
        public DateTime BirthDate { get; set; }

        // One Author => Many Books
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
