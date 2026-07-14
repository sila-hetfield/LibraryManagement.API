namespace LibraryManagement.API.DTOs
{
    public class UpdateBookDto
    {
        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public int AuthorId { get; set; }

        public int CategoryId { get; set; }
    }
}