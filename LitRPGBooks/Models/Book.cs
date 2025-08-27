using System.Diagnostics.CodeAnalysis;

namespace LitRPGBooks.Models
{
    public class Book
    {
        public int Id { get; set; }
        [AllowNull]
        public string Title { get; set; } 
        [AllowNull]
        public string Author { get; set; }
        [AllowNull]
        public string Description { get; set; }
       
        //public string Genre { get; set; }
        //public DateTime PublishedDate { get; set; }
        //public decimal Price { get; set; }
        //[AllowNull]
        //public string ISBN { get; set; }
        //[AllowNull]
        //public string CoverImageUrl { get; set; }
        //public DateTime CreatedAt { get; set; }
        //public DateTime UpdatedAt { get; set; }
        //public List<Review> Reviews { get; set; }
        //public double AverageRating 
        //{ 
        //    get 
        //    {
        //        if (Reviews == null || Reviews.Count == 0)
        //            return 0;
        //        return Reviews.Average(r => r.Rating);
        //    }
        //}
        //public Book()
        //{
        //    Reviews = new List<Review>();
        //    CreatedAt = DateTime.UtcNow;
        //    UpdatedAt = DateTime.UtcNow;
        //}
    }
}
