namespace LibraryManagementSystem.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Biography { get; set; }

        // Navigation Property - List of Books written by this Author
        public List<Book> Books { get; set; } = new List<Book>();
    }
}
