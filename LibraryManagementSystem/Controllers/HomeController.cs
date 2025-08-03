using Microsoft.AspNetCore.Mvc;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.ViewModels;

namespace MvcDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Part 1: Create a Book instance
            var book = new Book
            {
                Id = 1,
                Title = "The Lord of the Rings",
                Author = "J.R.R. Tolkien"
            };

            // Part 2: Create a Customer instance
            var customer = new Customer
            {
                FirstName = "Jane",
                LastName = "Doe",
                MiddleName = "Anne",
                Title = "Mrs.",
                Email = "jane.doe@example.com"
            };

            // Create an instance of the view model to pass both objects
            var viewModel = new HomeViewModel
            {
                Book = book,
                Customer = customer
            };

            // Pass the view model to the view
            return View(viewModel);
        }
    }
}
