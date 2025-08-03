namespace LibraryManagementSystem.Models
{
    public class Library
    {
        public int Id { get; set; }
        public string Location { get; set; }

        // List of Books in Library
        public List<Book> Books { get; set; } = new List<Book>();
    }
}
