using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using DRSupplements_DAL.DTOs;
namespace DRSupplements_DAL {
    public class ReviewData {
        private readonly string _connectionString;
        public ReviewData(string ConnectionString) {
            _connectionString = ConnectionString;
        }

        public async Task<List<ReviewDTO>> GetAllReviewsByProductIDAsync(int productID) {
            List<ReviewDTO> reviews = new List<ReviewDTO>();
            string Query = @"SELECT 
                                ReviewID,ProductID,
		                        UserID,Rating,Comment, ReviewDate
                            FROM Reviews 
                            WHERE ProductID = @ProductID
                            ORDER BY ReviewDate DESC;";
            SqlConnection connection = new SqlConnection(_connectionString);
                SqlCommand command = new SqlCommand(Query, connection);

                command.Parameters.AddWithValue("@ProductID", productID);

                try {
                    await connection.OpenAsync();
                using SqlDataReader reader = await command.ExecuteReaderAsync();
                            while (await reader.ReadAsync()) {
                                reviews.Add(new ReviewDTO {
                                    ReviewDTOID = Convert.ToInt32(reader["ReviewID"]),
                                    ProductID = Convert.ToInt32(reader["ProductID"]),
                                    UserID = Convert.ToInt32(reader["UserID"]),
                                    Rating = Convert.ToInt32(reader["Rating"]),
                                    Comment = reader["Comment"].ToString(),
                                    ReviewDate = Convert.ToDateTime(reader["ReviewDate"])
                                });
                            }
                return reviews;
            }
            catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }

        public async Task<List<ReviewDTO>> GetReviewsByUserIDAsync(int userID) {
            List<ReviewDTO> reviews = new List<ReviewDTO>();

            using SqlConnection conn = new SqlConnection(_connectionString);
                try {
                    await conn.OpenAsync();
                string Query = @"SELECT 
                                    ReviewID,ProductID,UserID,
			                        Rating,Comment,ReviewDate
                                FROM Reviews 
                                WHERE UserID = @UserID
                                ORDER BY ReviewDate DESC;";
                using SqlCommand cmd = new SqlCommand(Query, conn);
                        cmd.Parameters.AddWithValue("@UserID", userID);

                using SqlDataReader reader = await cmd.ExecuteReaderAsync();
                            while (await reader.ReadAsync()) {
                                ReviewDTO review = new ReviewDTO {
                                    ReviewDTOID = reader.GetInt32(reader.GetOrdinal("ReviewID")),
                                    ProductID = reader.GetInt32(reader.GetOrdinal("ProductID")),
                                    UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                                    Rating = reader.GetInt32(reader.GetOrdinal("Rating")),
                                    Comment = reader.GetString(reader.GetOrdinal("Comment")),
                                    ReviewDate = reader.GetDateTime(reader.GetOrdinal("ReviewDate"))
                                };
                                reviews.Add(review);
                            }
                }
                catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
            return reviews;
        }

        public async Task<ReviewDTO> GetReviewByIDAsync(int reviewID) {
            ReviewDTO review = null;

            using SqlConnection connection = new SqlConnection(_connectionString);
                SqlCommand command = new SqlCommand("SP_Reviews_GetReviewByID", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ReviewID", reviewID);

                try {
                    await connection.OpenAsync();
                using SqlDataReader reader = await command.ExecuteReaderAsync();
                            while (await reader.ReadAsync()) {
                                review = new ReviewDTO {
                                    ReviewDTOID = Convert.ToInt32(reader["ReviewID"]),
                                    ProductID = Convert.ToInt32(reader["ProductID"]),
                                    UserID = Convert.ToInt32(reader["UserID"]),
                                    Rating = Convert.ToInt32(reader["Rating"]),
                                    Comment = reader["Comment"].ToString(),
                                    ReviewDate = Convert.ToDateTime(reader["ReviewDate"])
                                };
                            }
                return review;
            }
            catch (SqlException ex) {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }

        public async Task<bool> UpdateReviewAsync(int productID, int userID, int rating, string comment, DateTime reviewDate) {
            string Query = @" UPDATE Reviews
                                SET Rating = @Rating,
                                    Comment = @Comment,
                                    ReviewDate = @ReviewDate
                                WHERE UserID = @UserID 
		                        AND ProductID = @ProductID
		                        and IsDeleted=0;";
            using SqlConnection connection = new SqlConnection(_connectionString);
                SqlCommand command = new SqlCommand(Query, connection);

                command.Parameters.AddWithValue("@ProductID", productID);
                command.Parameters.AddWithValue("@UserID", userID);
                command.Parameters.AddWithValue("@Rating", rating);
                command.Parameters.AddWithValue("@Comment", comment);
                command.Parameters.AddWithValue("@ReviewDate", reviewDate);

            try
            {
                await connection.OpenAsync();

                int RowsAffected = await command.ExecuteNonQueryAsync();

                return RowsAffected > 0;
            }
            catch (SqlException ex)
            {
                throw new Exception("SQL Error: " + ex.Message);
            }
        }

        public async Task<int> AddReviewAsync(int productID, int userID, int rating, string comment, DateTime reviewDate) {
            int newReviewID = 0;

            using SqlConnection connection = new SqlConnection(_connectionString);
            string Query = @" INSERT INTO Reviews (ProductID, UserID, Rating, Comment, ReviewDate)
        VALUES (@ProductID, @UserID, @Rating, @Comment, @ReviewDate);";
                SqlCommand command = new SqlCommand(Query, connection);

                command.Parameters.AddWithValue("@ProductID", productID);
                command.Parameters.AddWithValue("@UserID", userID);
                command.Parameters.AddWithValue("@Rating", rating);
                command.Parameters.AddWithValue("@Comment", comment);
                command.Parameters.AddWithValue("@ReviewDate", reviewDate);

                try {
                    await connection.OpenAsync();
                object Result = await command.ExecuteScalarAsync();

                if(Result != null)
                {
                    newReviewID = Convert.ToInt32(Result);
                }
                return newReviewID;
                }
            catch (SqlException ex) {
                    throw new Exception("SQL Error: " + ex.Message);
            }
        }

        public async Task<bool> DeleteReviewAsync(int userID, int productID) {
            string Query = @"UPDATE Reviews
                                SET isdeleted = 1
                            WHERE UserID = @UserID
			                AND ProductID = @ProductID
			                and IsDeleted=0;";
            using SqlConnection connection = new SqlConnection(_connectionString);
                SqlCommand command = new SqlCommand(Query, connection);

                command.Parameters.AddWithValue("@UserID", userID);
                command.Parameters.AddWithValue("@ProductID", productID);

                try {
                    await connection.OpenAsync();
                    int rowsAffected = await command.ExecuteNonQueryAsync();

                return rowsAffected > 0; 
                }
                catch (SqlException ex) {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
    }
}