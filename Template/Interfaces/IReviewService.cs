using Template.Entity;

namespace Template.Interfaces
{
    public interface IReviewService
    {
        void CreateReview(Review review);
        List<string> GetRealReviews();

        public string GetNameByReviewId(int review_id);


    }
}
