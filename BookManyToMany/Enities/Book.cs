namespace BookManyToMany.Enities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }  = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string AuthorId { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public DateTime PublishedDate { get; set; }
        public decimal Price { get; set; }
        public List<Author> Authors { get; set; } = new List<Author>();
    }
}
