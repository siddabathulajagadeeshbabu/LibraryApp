using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Genre
    {
        public int GenreId { get; set; }

        [Required]
        public string Name { get; set; }

        // Many-to-many relationship
        public ICollection<BookGenre> BookGenres { get; set; }
    }
}
