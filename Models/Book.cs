namespace BookStoreApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public Author Author { get; set; } = new Author { Name = string.Empty }; // initialize required property
        public Publisher Publisher { get; set; } = new Publisher { Name = string.Empty }; // initialize required property
        public string? Edition { get; set; } // nullable
        // --- NEW ---
        public string ImageUrl { get; set; } = "https://via.placeholder.com/300x450.png?text=Book+Cover";
        public string Description { get; set; } = "A fascinating book that will keep you engaged from start to finish. Check out the full description for more details.";
        public decimal Price { get; set; } = 19.99m;
        // --- END NEW ---
    }
}
