using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BookManyEnitiesApp.Models
{
    public class BookRequestModel
    {
        public int Id { get; set; }
        [Required]
        [DisplayName("Book Title")]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        [DisplayName("Author Name")]
        public string AuthorId { get; set; } = string.Empty;
        [DisplayName("Category")]
        public int CategoryId { get; set; }
        [DisplayName("Published Date")]
        public DateTime? PublishedDate { get; set; }
        public decimal Price { get; set; }
    }
}
