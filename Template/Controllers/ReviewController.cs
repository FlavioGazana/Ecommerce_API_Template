using Bookz.Interfaces;
using Bookz.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Template.Entity;

namespace Bookz.Controllers
{
    [ApiController]
    [Route("bookzapi/reviews")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpPost]
        public IActionResult CreateReview([FromForm] ReviewViewModel reviewView)
        {

            Review review = new Review(reviewView.user_id,
                                       reviewView.product_id,
                                       reviewView.review_data,
                                       reviewView.review_score,
                                       reviewView.review_content);

            try
            {
                _reviewService.CreateReview(review);
                return Ok(review);
            }

            catch (Exception error)
            {
                return BadRequest(error.Message);
            }
        }

        [HttpGet("{id}/username")]
        public IActionResult GetNameByReviewId(int id)
        {
            try
            {
                string name = _reviewService.GetNameByReviewId(id);
                return Ok(name);
            }
            catch (Exception error)
            {
                return BadRequest(error.Message);
            }

        }


    }
}
