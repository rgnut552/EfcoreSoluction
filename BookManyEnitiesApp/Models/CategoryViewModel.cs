using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BookManyEnitiesApp.Models
{
    public class CategoryViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
