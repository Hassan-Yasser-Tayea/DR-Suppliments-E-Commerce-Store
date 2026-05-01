using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DRSupplements_DAL.DTOs;
namespace DRSupplements_DAL {

    public class ProductData {
        private readonly string _connectionString;

        public ProductData(string ConnectionString) {
            _connectionString = ConnectionString;
        }
        public List<ProductDTO> GetAllProducts() {
            var products = new List<ProductDTO>();
            string Query = @" SELECT 
            ProductID,ProductName,CategoryID,
            BrandID,Price,StockQuantity,
			Description,IsDeleted,CouponID,
			ImageURl
        FROM Products where IsDeleted=0;";
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(Query, conn);

                try {
                    conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (reader.HasRows && reader.FieldCount > 2)
                    {
                        products.Add(new ProductDTO
                        {
                            ProductID = Convert.ToInt32(reader["ProductID"]),
                            ProductName = reader["ProductName"].ToString(),
                            CategoryID = Convert.ToInt32(reader["CategoryID"]),
                            BrandID = Convert.ToInt32(reader["BrandID"]),
                            Price = Convert.ToDecimal(reader["Price"]),
                            StockQuantity = Convert.ToInt32(reader["StockQuantity"]),
                            Description = reader["Description"].ToString(),
                            IsDeleted = Convert.ToBoolean(reader["IsDeleted"]),
                            CouponID = reader["CouponID"] == DBNull.Value ? null : Convert.ToInt32(reader["CouponID"]),
                            ImageURL = reader["ImageURL"] == DBNull.Value ? null : Convert.ToString(reader["ImageURL"])
                        });
                    }
                }

                   return products;
                }
                catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }

        public List<ProductDTO> GetProductsByCategory(int categoryId) {
            var products = new List<ProductDTO>();

            string Query = @" SELECT 
                ProductID,ProductName,CategoryID,
                BrandID,Price,StockQuantity,
                Description,IsDeleted,CouponID,
				ImageURL
            FROM Products
            WHERE CategoryID = @CategoryID and IsDeleted=0;";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.AddWithValue("@CategoryID", categoryId);
                try {
                    conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows) {
                            while (reader.Read()) {
                                products.Add(new ProductDTO {
                                    ProductID = Convert.ToInt32(reader["ProductID"]),
                                    ProductName = reader["ProductName"].ToString(),
                                    CategoryID = Convert.ToInt32(reader["CategoryID"]),
                                    BrandID = Convert.ToInt32(reader["BrandID"]),
                                    Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0m,
                                    StockQuantity = reader["StockQuantity"] != DBNull.Value ? Convert.ToInt32(reader["StockQuantity"]) : 0,
                                    Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : string.Empty,
                                    IsDeleted = Convert.ToBoolean(reader["IsDeleted"]),
                                    CouponID = reader["CouponID"] != DBNull.Value ? Convert.ToInt32(reader["CouponID"]) : null,
                                    ImageURL = reader["ImageURL"] == DBNull.Value ? null : Convert.ToString(reader["ImageURL"])
                                });
                            }
                        }
                return products;
            }
            catch (SqlException ex)
            {
                    throw new Exception("SQL Error: " + ex.Message);
            }
        }

        public ProductDTO GetProductByID(int productId) {
            var product = new ProductDTO();
            string Query = @"SELECT 
                ProductID,ProductName,CategoryID,
                BrandID,Price,StockQuantity,
                Description,IsDeleted,CouponID,
				ImageURL
            FROM Products
            WHERE ProductID = @ProductID and IsDeleted=0;";

            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                try {
                    conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows) {
                            while (reader.Read()) {
                                product.ProductID = Convert.ToInt32(reader["ProductID"]);
                                product.ProductName = reader["ProductName"].ToString();
                                product.CategoryID = Convert.ToInt32(reader["CategoryID"]);
                                product.BrandID = Convert.ToInt32(reader["BrandID"]);
                                product.Price = reader["Price"] != DBNull.Value ? Convert.ToDecimal(reader["Price"]) : 0m;
                                product.StockQuantity = reader["StockQuantity"] != DBNull.Value ? Convert.ToInt32(reader["StockQuantity"]) : 0;
                                product.Description = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : string.Empty;
                                product.IsDeleted = Convert.ToBoolean(reader["IsDeleted"]);
                                product.CouponID = reader["CouponID"] != DBNull.Value ? Convert.ToInt32(reader["CouponID"]) : null;
                                product.ImageURL = reader["ImageURL"] != DBNull.Value ? Convert.ToString(reader["ImageURL"]) : null;
                            }
                        }
                return product;
            }
            catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }

        public bool UpdateProduct(int productId, string productName, decimal price, int stockQuantity, string description, string ImageURL) {
            string Query = @"UPDATE Products
                            SET ProductName = @ProductName,
                                Price = @Price,
                                StockQuantity = @StockQuantity,
                                Description = @Description
                            WHERE ProductID = @ProductID
		                    and IsDeleted=0;";
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productId);
                cmd.Parameters.AddWithValue("@ProductName", productName);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@StockQuantity", stockQuantity);
                cmd.Parameters.AddWithValue("@Description", description);
                cmd.Parameters.AddWithValue("@ImageURL", ImageURL);

                try {
                    conn.Open();
                int RowsAffected = cmd.ExecuteNonQuery();

                return RowsAffected > 0;
                }
                catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }

        public bool DeleteProduct(int productId) {
            using SqlConnection conn = new SqlConnection(_connectionString);
            string Query = @"UPDATE Products
                                 SET IsDeleted = 1
                            WHERE ProductID = @ProductID
		                    and IsDeleted=0;";
            using SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                try {
                    conn.Open();
               int RowsAffected = cmd.ExecuteNonQuery();

                return RowsAffected > 0;
            }
            catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
    }
}
