namespace LibraryApi.DTOs
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Price { get; set; }
        public bool IsBorrowed { get; set; }
        public AuthorDto? Author { get; set; }
    }
}