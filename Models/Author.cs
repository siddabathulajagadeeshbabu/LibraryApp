using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Author
    {
        public int AuthorId { get; set; }

        [Required]
        public string Name { get; set; }
        public string Bio { get; set; }

        // Navigation property
        public ICollection<Book> Books { get; set; }
    }
}
