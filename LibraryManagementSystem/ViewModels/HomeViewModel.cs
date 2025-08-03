using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.ViewModels
{
    // A view model to pass both Book and Customer objects to the view.
    public class HomeViewModel
    {
        public Book? Book { get; set; }
        public Customer? Customer { get; set; }
    }
}
