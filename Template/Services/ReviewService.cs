using Template.Interfaces;
using Template.Entity;

namespace Template.Services
{
    public class ReviewService : IReviewService
    {
        private IReviewRepository _reviewRepository;
        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }



        public void CreateReview(Review review)
        {

            _reviewRepository.RealCreateReview(review);
        }

        public List<string> GetRealReviews()
        {
            List<Review> reviews = _reviewRepository.GetReviews();
            List<string> just_content_reviews = new List<string>();

            foreach (Review review in reviews)
            {
                string review_content = review.review_content;
                just_content_reviews.Add(review_content);
            }

            return just_content_reviews;
        }

        public string GetNameByReviewId(int review_id)
        {
            return _reviewRepository.GetNameByReviewId(review_id);
        }
    }
}
