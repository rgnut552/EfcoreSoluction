using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BookOneToManyApp.Models
{
    public class BookCreateModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        [DisplayName("Category")]
        public int CategoryId { get; set; }
        public List<SelectListItem> AvaliableCategories { get; set; } = new List<SelectListItem>();
        [DisplayName("Published Date")]
        [DataType(DataType.Date)]
        public DateTime PublishedDate { get; set; }
        public decimal Price { get; set; }
        [DisplayName("Author Name")]

        public int AuthorId { get; set; }

        public List<SelectListItem> AvaliableAuthors { get; set; } = new List<SelectListItem>();
    }
}
