using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DRSupplements_DAL;
using DRSupplements_DAL.DTOs;

namespace DRSupplements_BLL
{
    public class ReviewService
    {
        private readonly ReviewData _reviewData;

        public ReviewService(string ConnectionString)
        {
            _reviewData = new ReviewData(ConnectionString);
        }

        public async Task<List<ReviewDTO>> GetReviewsByProductAsync(int productID)
        {
            try
            {
                return await _reviewData.GetAllReviewsByProductIDAsync(productID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in GetReviewsByProductAsync: " + ex.Message);
            }
        }

        public async Task<List<ReviewDTO>> GetReviewsByUserAsync(int userID)
        {
            try
            {
                return await _reviewData.GetReviewsByUserIDAsync(userID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in GetReviewsByUserAsync: " + ex.Message);
            }
        }

        public async Task<ReviewDTO> GetReviewByIDAsync(int reviewID)
        {
            try
            {
                return await _reviewData.GetReviewByIDAsync(reviewID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in GetReviewByIDAsync: " + ex.Message);
            }
        }

        public async Task<bool> UpdateReviewAsync(int productID, int userID, int rating, string comment, DateTime reviewDate)
        {
            try
            {
                return await _reviewData.UpdateReviewAsync(productID, userID, rating, comment, reviewDate);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in UpdateReviewAsync: " + ex.Message);
            }
        }

        public async Task<int> AddReviewAsync(int productID, int userID, int rating, string comment, DateTime reviewDate)
        {
            try
            {
                return await _reviewData.AddReviewAsync(productID, userID, rating, comment, reviewDate);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in AddReviewAsync: " + ex.Message);
            }
        }

        public async Task<bool> DeleteReviewAsync(int userID, int productID)
        {
            try
            {
                return await _reviewData.DeleteReviewAsync(userID, productID);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in DeleteReviewAsync: " + ex.Message);
            }
        }
    }
}
