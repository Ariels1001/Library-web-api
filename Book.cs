namespace LibraryApi.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Category { get; set; } = string.Empty; 
        public string Name { get; set; } = string.Empty; 

        // Navigation property
        public Author? Author { get; set; } = null; 

        // Foreign key
        public int AuthorId { get; set; } 

        public int Price { get; set; }
        public bool IsBorrowed { get; set; } = false;
    }
}