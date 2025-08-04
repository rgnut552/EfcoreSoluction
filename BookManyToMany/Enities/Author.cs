namespace BookManyToMany.Enities
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime DOB { get; set; }
        public string ContactInfo { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;
        public ICollection<Book> Books { get; set; }=new List<Book>();
    }
}
