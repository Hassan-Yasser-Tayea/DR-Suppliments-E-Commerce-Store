using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DRSupplements_BLL;
using DRSupplements_DAL.DTOs;
using DRSupplements_APIs.Responses;

namespace DRSupplements_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly ReviewService _reviewService;

        public ReviewController(IConfiguration configuration)
        {
            string ConnectionString = configuration.GetConnectionString("DefaultConnection");
            _reviewService = new ReviewService(ConnectionString);
        }

        [HttpGet("product/{productID}")]
        public async Task<ActionResult<List<ReviewDTO>>> GetReviewsByProduct(int productID)
        {
            try
            {
                var reviews = await _reviewService.GetReviewsByProductAsync(productID);
                if (reviews == null || reviews.Count == 0)
                {
                    return NotFound(new ResponseModel { Message = "No reviews found for this product." });
                }
                return Ok(new ResponseModel { Success=true,Message="Reviews Gets Successfully",Data= reviews});
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseModel { Message = $"Internal server error: {ex.Message}" });
            }
        }

        [HttpGet("user/{userID}")]
        public async Task<ActionResult<List<ReviewDTO>>> GetReviewsByUser(int userID)
        {
            try
            {
                var reviews = await _reviewService.GetReviewsByUserAsync(userID);
                if (reviews == null || reviews.Count == 0)
                {
                    return NotFound(new ResponseModel { Message = "No reviews found for this user." });
                }
                return Ok(reviews);
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseModel { Message = $"Internal server error: {ex.Message }" });
            }
        }

        [HttpGet("{reviewID}")]
        public async Task<ActionResult<ReviewDTO>> GetReviewByID(int reviewID)
        {
            try
            {
                var review = await _reviewService.GetReviewByIDAsync(reviewID);
                if (review == null)
                {
                    return NotFound(new ResponseModel { Message = "Review not found." });
                }
                return Ok(new ResponseModel { Success=true,Message="Review Gets Successfully",Data= review});
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseModel { Message = $"Internal server error: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<ActionResult> AddReview([FromBody] ReviewDTO newReview)
        {
            try
            {
                int NewReviewID = await _reviewService.AddReviewAsync(
                    newReview.ProductID,
                    newReview.UserID,
                    newReview.Rating,
                    newReview.Comment,
                    newReview.ReviewDate);

                return Ok(new ResponseModel { Success = true, Message = "Review Added Successfully", Data = NewReviewID });
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseModel { Message = $"Internal server error: {ex.Message}" });
            }
        }

        [HttpPut("{reviewID}")]
        public async Task<ActionResult> UpdateReview(int reviewID, [FromBody] ReviewDTO updatedReview)
        {
            try
            {
                bool IsUpdated = await _reviewService.UpdateReviewAsync(
                    updatedReview.ProductID,
                    updatedReview.UserID,
                    updatedReview.Rating,
                    updatedReview.Comment,
                    updatedReview.ReviewDate);

                if (IsUpdated)
                {
                    return Ok(new ResponseModel { Success = true, Message = "Review updated successfully." });
                }
                else
                {
                    return BadRequest(new ResponseModel { Message = "Failed to update review." });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseModel { Message = $"Internal server error: { ex.Message }" });
            }
        }

        [HttpDelete("{userID}/{productID}")]
        public async Task<ActionResult> DeleteReview(int userID, int productID)
        {
            try
            {
                bool deleted = await _reviewService.DeleteReviewAsync(userID, productID);
                if (deleted)
                {
                    return Ok(new ResponseModel { Success = true, Message = "Review deleted successfully." });
                }
                else
                {
                    return BadRequest(new ResponseModel { Message = "Failed to delete review." });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseModel { Message = $"Internal server error:  {ex.Message}" } );
            }
        }
    }
}
