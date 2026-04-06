namespace BookPortal.Models.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int PublishYear { get; set; }
        
        public int AuthorId { get; set; }
        public Author Author { get; set; }

        public List<Review> Reviews { get; set; } = new List<Review>();
    }
}