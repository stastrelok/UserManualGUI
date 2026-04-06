using System;
using System.Collections.Generic;
using System.Linq;
using BookPortal.Data;
using BookPortal.Models.Entities;
using BookPortal.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace BookPortal.Services
{
    public interface IBookService
    {
        List<BookListViewModel> GetAllBooks();
        BookDetailsViewModel GetBookDetails(int id);
        void AddReview(AddReviewViewModel model, int userId);
        void AddBook(Book book);
        void UpdateBook(Book book);
        void DeleteBook(int id);
        Book GetById(int id);
        void AddAuthor(Author author);
        List<Author> GetAllAuthors();
        void UpdateAuthor(Author author);
        void DeleteAuthor(int id);
        Author GetAuthorById(int id);
    }

    public class BookService : IBookService
    {
        private readonly AppDbContext _context;

        public BookService(AppDbContext context)
        {
            _context = context;
        }

        public List<BookListViewModel> GetAllBooks()
        {
            return _context.Books.Include(b => b.Author)
                .Select(b => new BookListViewModel
                {
                    Id = b.Id,
                    Title = b.Title,
                    AuthorName = b.Author.Name,
                    PublishYear = b.PublishYear
                }).ToList();
        }

        public BookDetailsViewModel GetBookDetails(int id)
        {
            var book = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Reviews).ThenInclude(r => r.User)
                .FirstOrDefault(b => b.Id == id);

            if (book == null) return null;

            return new BookDetailsViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                AuthorName = book.Author.Name,
                PublishYear = book.PublishYear,
                Reviews = book.Reviews.OrderByDescending(r => r.CreatedAt).Select(r => new ReviewViewModel
                {
                    Username = r.User.Username,
                    Content = r.Content,
                    CreatedAt = r.CreatedAt
                }).ToList()
            };
        }

        public void AddReview(AddReviewViewModel model, int userId)
        {
            var review = new Review
            {
                BookId = model.BookId,
                UserId = userId,
                Content = model.Content,
                CreatedAt = DateTime.Now
            };
            _context.Reviews.Add(review);
            _context.SaveChanges();
        }
        public void AddBook(Book book) { _context.Books.Add(book); _context.SaveChanges(); }
        public void UpdateBook(Book book) { _context.Books.Update(book); _context.SaveChanges(); }
        public void DeleteBook(int id) { 
            var book = _context.Books.Find(id); 
            if(book != null) { _context.Books.Remove(book); _context.SaveChanges(); } 
        }
        public Book GetById(int id) => _context.Books.Find(id);
        public void AddAuthor(Author author) { _context.Authors.Add(author); _context.SaveChanges(); }
        public List<Author> GetAllAuthors() => _context.Authors.ToList();
        public void UpdateAuthor(Author author) { _context.Authors.Update(author); _context.SaveChanges(); }
        public void DeleteAuthor(int id) { 
            var author = _context.Authors.Find(id);
            if(author != null) { _context.Authors.Remove(author); _context.SaveChanges(); }
        }
        public Author GetAuthorById(int id) => _context.Authors.Find(id);
    }
}