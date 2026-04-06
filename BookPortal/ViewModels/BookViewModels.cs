using System;
using System.Collections.Generic;

namespace BookPortal.ViewModels
{
    public class BookListViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string AuthorName { get; set; }
        public int PublishYear { get; set; }
    }

    public class BookDetailsViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string AuthorName { get; set; }
        public int PublishYear { get; set; }
        public List<ReviewViewModel> Reviews { get; set; } = new List<ReviewViewModel>();
    }

    public class ReviewViewModel
    {
        public string Username { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }
    
    public class AddReviewViewModel
    {
        public int BookId { get; set; }
        public string Content { get; set; }
    }
}