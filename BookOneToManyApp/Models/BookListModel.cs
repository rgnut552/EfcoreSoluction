using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;

namespace BookOneToManyApp.Models
    {
        public class BookListModel
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            [DisplayName("Author Name")]
            public string AuthorId { get; set; }
            public string AuthorName { get; set; }
            public List<SelectListItem> AvaliableAuthors { get; set; } = new List<SelectListItem>();
            [DisplayName("Category")]
            public int CategoryId { get; set; }
            public string CategoryName { get; set; }
            public List<SelectListItem> AvaliableCategories { get; set; } = new List<SelectListItem>();
            [DisplayName("Published Date")]
            [DataType(DataType.Date)]
            public DateTime PublishedDate { get; set; } = DateTime.Now;
            public decimal Price { get; set; }
        }
    }