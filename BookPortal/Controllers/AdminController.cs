using BookPortal.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BookPortal.Models.Entities;
using BookPortal.Services;
using System.Linq;

namespace BookPortal.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IBookService _bookService;

        public AdminController(AppDbContext context, IBookService bookService)
        {
            _context = context;
            _bookService = bookService;
        }

        public IActionResult Dashboard()
        {
            ViewBag.UsersCount = _context.Users.Count();
            ViewBag.BooksCount = _context.Books.Count();
            ViewBag.ReviewsCount = _context.Reviews.Count();
            return View();
        }

        public IActionResult ManageBooks() => View(_context.Books.ToList());
        public IActionResult ManageAuthors() => View(_bookService.GetAllAuthors());

        // --- Книги ---
        [HttpGet]
        public IActionResult Create() => View();
        [HttpPost]
        public IActionResult Create(Book book) { _bookService.AddBook(book); return RedirectToAction("ManageBooks"); }

        [HttpGet]
        public IActionResult Edit(int id) => View(_bookService.GetById(id));
        [HttpPost]
        public IActionResult Edit(Book book) { _bookService.UpdateBook(book); return RedirectToAction("ManageBooks"); }

        public IActionResult Delete(int id) { _bookService.DeleteBook(id); return RedirectToAction("ManageBooks"); }

        // --- Автори ---
        [HttpGet]
        public IActionResult CreateAuthor() => View();
        [HttpPost]
        public IActionResult CreateAuthor(Author author) { _bookService.AddAuthor(author); return RedirectToAction("ManageAuthors"); }

        [HttpGet]
        public IActionResult EditAuthor(int id) => View(_bookService.GetAuthorById(id));
        [HttpPost]
        public IActionResult EditAuthor(Author author) { _bookService.UpdateAuthor(author); return RedirectToAction("ManageAuthors"); }

        public IActionResult DeleteAuthor(int id) { _bookService.DeleteAuthor(id); return RedirectToAction("ManageAuthors"); }
    }
}