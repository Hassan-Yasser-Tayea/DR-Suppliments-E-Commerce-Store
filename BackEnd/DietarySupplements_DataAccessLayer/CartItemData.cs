using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DRSupplements_DAL.DTOs;
using DietarySupplements_DataAccessLayer.DTOs;

namespace DRSupplements_DAL {
    public class CartDAL {
        private readonly string _connectionString;
        public CartDAL(string ConnectionString) {
            _connectionString = ConnectionString;
        }
        public List<CartDTO> GetCartByUserID(int userId) {
            List<CartDTO> Carts = new List<CartDTO>();
            string Query = @"SELECT CartID,UserID
                                FROM Cart
                             WHERE UserID = @UserID;";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;

                try {
                    conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                     if(reader.Read())
                {
                    Carts.Add(new CartDTO {
                        CartID=reader.GetInt32(reader.GetOrdinal("CartID")),
                        UserID=reader.GetInt32(reader.GetOrdinal("UserID"))
                    });

                  
                }
                return Carts;
            }
                catch (SqlException ex) {
                    throw new Exception($"SQL Error: {ex.Message}");
                }
        }
        public DataTable GetCartItem(int productId, int cartId) {
            DataTable dt = new DataTable();
            string Query = @"SELECT CartItemID,CartID,
                            ProductID,Quantity
                            FROM  CartItems
                            WHERE 
                                ProductID = @ProductID 
                                AND CartID = @CartID;";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = productId;
                cmd.Parameters.Add("@CartID", SqlDbType.Int).Value = cartId;

                try {
                    conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                        dt.Load(reader);
                return dt;
            }
            catch (SqlException ex) {
                    throw new Exception($"SQL Error: {ex.Message}");
                }
        }
        public DataTable GetAllCartItems(int cartId) {
            DataTable dt = new DataTable();
            string Query = @"select CartItemID,Products.ProductID,
				                Products.ProductName,CartItems.Quantity,
				                (Products.Price * Quantity) as TotalPrice,
				                Products.ImageURL
				                from CartItems
				                inner join Products on
				                Products.ProductID=CartItems.ProductID
			                where CartID=@CartID and CartItems.IsDeleted=0;";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.Add("@CartID", SqlDbType.Int).Value = cartId;

                try {
                    conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                        dt.Load(reader);
                   return dt;

                }
                catch (SqlException ex) {
                    throw new Exception($"SQL Error: {ex.Message}");
                }
        }
        public int AddCartItem(int cartId, int productId, int quantity) {
            int newCartItemId = -1;
            string Query = @"  INSERT INTO CartItems (CartID, ProductID, Quantity, IsDeleted)
                            VALUES (@CartID, @ProductID, @Quantity, 0);";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.Add("@CartID", SqlDbType.Int).Value = cartId;
                cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = productId;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;

                try {
                    conn.Open();
                object Result = cmd.ExecuteScalar();

                if(Result != null)
                {
                    newCartItemId = Convert.ToInt32(Result);
                }
                return newCartItemId;
                }
                catch (SqlException ex) {
                    throw new Exception($"SQL Error: {ex.Message}");
                }
           
        }
        public bool RemoveCartItem(int cartItemId) {
            string Query = @"UPDATE CartItems
                            SET IsDeleted = 1
                            WHERE CartItemID = @CartItemID
                            and IsDeleted=0;";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.Add("@CartItemID", SqlDbType.Int).Value = cartItemId;
                try {
                    conn.Open();
                int RowsAffected = cmd.ExecuteNonQuery();
                    return RowsAffected > 0;
                }
                catch (SqlException ex) {
                    throw new Exception($"SQL Error: {ex.Message}");
                }
        }
        public bool UpdateCartItem(int cartId, int productId, int quantity) {
            string Query = @"UPDATE CartItems
                            SET Quantity = @Quantity
                            WHERE CartID = @CartID 
                                AND ProductID = @ProductID
				                and IsDeleted=0;";
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.Add("@CartID", SqlDbType.Int).Value = cartId;
                cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = productId;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;

                try {
                    conn.Open();

                int RowsAffected = cmd.ExecuteNonQuery();

                return RowsAffected > 0;
            }
            catch (SqlException ex) {
                    throw new Exception($"SQL Error: {ex.Message}");
                }
        }
    }
}
