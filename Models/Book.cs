using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Book
    {
        public int BookId { get; set; }

        [Required]
        public string Title { get; set; }

        public int AuthorId { get; set; }
        public Author Author { get; set; }

        // Many-to-many relationship
        public ICollection<BookGenre> BookGenres { get; set; }
    }
}
