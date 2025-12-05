using Template.Entity;

namespace Template.Interfaces
{
    public interface IReviewRepository
    {
        void RealCreateReview(Review review);

        List<Review> GetReviews();

        public string GetNameByReviewId(int review_id);

    }
}
