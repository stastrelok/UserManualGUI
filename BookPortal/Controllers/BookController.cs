using System.Linq;
using BookPortal.Services;
using BookPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookPortal.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        public IActionResult Index()
        {
            var books = _bookService.GetAllBooks();
            return View(books);
        }

        public IActionResult Details(int id)
        {
            var book = _bookService.GetBookDetails(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost]
        [Authorize]
        public IActionResult AddReview(AddReviewViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = int.Parse(User.Claims.First(c => c.Type == "Id").Value);
                _bookService.AddReview(model, userId);
            }
            return RedirectToAction("Details", new { id = model.BookId });
        }
    }
}