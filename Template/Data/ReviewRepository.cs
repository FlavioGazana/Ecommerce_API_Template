using Template.Interfaces;
using Microsoft.EntityFrameworkCore;
using Template.Entity;

namespace Template.Data
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly ConnectionContext _rcontext;

        public ReviewRepository(ConnectionContext rcontext)
        {
            _rcontext = rcontext;
        }

        public void RealCreateReview(Review review)
        {
            Product product = _rcontext.Products.Include(p => p.reviews).FirstOrDefault(p => p.product_id == review.product_id);
            _rcontext.Reviews.Add(review);
            product.reviews.Add(review);
            _rcontext.SaveChanges();
        }

        public List<Review> GetReviews()
        {
            return _rcontext.Reviews.ToList();
        }

        public string GetNameByReviewId(int review_id)
        {
            Review sought_review = _rcontext.Reviews
            .FirstOrDefault(r => r.review_id == review_id);

            User user_review = _rcontext.Users.FirstOrDefault(u => u.user_id == sought_review.user_id);

            string user_name = user_review.user_name;

            return user_name;
        }

    }
}
