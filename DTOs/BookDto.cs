namespace LibraryManagement.API.DTOs
{
    public class BookDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string AuthorName { get; set; } = null!;

        public string CategoryName { get; set; } = null!;
    }
}