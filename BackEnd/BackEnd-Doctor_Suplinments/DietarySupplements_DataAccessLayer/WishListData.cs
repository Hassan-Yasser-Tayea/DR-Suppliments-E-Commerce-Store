using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DRSupplements_DAL.DTOs;

namespace DRSupplements_DAL {
    public class WishListData {
        private readonly string _connectionString;
        public WishListData(string ConnectionString) {
            _connectionString = ConnectionString;
        }
        public List<WishListItemDTO> GetWishListItem(int wishListID) {
            List<WishListItemDTO> wishListItems = new List<WishListItemDTO>();

            using (SqlConnection connection = new SqlConnection(_connectionString)) {
                try {
                    connection.Open();
                    string Query = @"select WishListID,UserID
                                        FROM WishList 
                                    WHERE WishListID = @WishListID AND IsDeleted = 0;";

                    using SqlCommand cmd = new SqlCommand(Query, connection);

                        cmd.Parameters.AddWithValue("@WishListID", wishListID);

                    using SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows) {
                                while (reader.Read()) {
                                    var wishListItem = new WishListItemDTO {
                                        WishListID = reader.GetInt32(reader.GetOrdinal("WishListID")),
                                        UserID = reader.GetInt32(reader.GetOrdinal("UserID"))
                                    };

                                    wishListItems.Add(wishListItem);
                                }
                            }
                    return wishListItems;
                }
                catch (SqlException ex) {
                    throw new Exception("SQL Error: " + ex.Message);
                }

            }
        }
        public bool RemoveItem(int userID, int productID) {
            int rowsAffected = 0;
            string Query = @"UPDATE WishList
            SET IsDeleted = 1
            WHERE UserID = @UserID AND
                  ProductID = @ProductID AND IsDeleted = 0;";

            using SqlConnection connection = new SqlConnection(_connectionString);
                SqlCommand command = new SqlCommand(Query, connection);

                command.Parameters.AddWithValue("@UserID", userID);
                command.Parameters.AddWithValue("@ProductID", productID);

                try {
                    connection.Open();
                int RowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;
                }
                catch (SqlException ex) {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
        public int AddItem(int userID, int productID) {
            int newWishListID = 0;
            string Query = @"INSERT INTO WishList (UserID, ProductID, AddedAt, IsDeleted)
                               VALUES (@UserID, @ProductID, GETDATE(), 0);";
            using SqlConnection connection = new SqlConnection(_connectionString);
                SqlCommand command = new SqlCommand(Query, connection);

                command.Parameters.AddWithValue("@UserID", userID);
                command.Parameters.AddWithValue("@ProductID", productID);

                try  {
                    connection.Open();

                object Result = command.ExecuteScalar();
                if (Result != DBNull.Value)
                {
                    newWishListID = Convert.ToInt32(Result);
                }
                      return newWishListID;
            }
            catch (SqlException ex) {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
    }
}
