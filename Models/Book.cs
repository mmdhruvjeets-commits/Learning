using System.ComponentModel.DataAnnotations;
namespace BookManagementApp.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required,MaxLength(100)]
        public string Title { get; set; }

        [Required,MaxLength(100)]
        public string Author { get; set; }

        [Required,MaxLength(13)]
        public string Gener { get; set; }
    }
}
