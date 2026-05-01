using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DRSupplements_DAL.DTOs;
namespace DRSupplements_DAL {
    public class OrderData {
        private readonly string _connectionString;
        public OrderData(string ConnectionString) {
            _connectionString = ConnectionString;
        }
        public List<OrderDTO> GetAllOrders() {
            var orders = new List<OrderDTO>();
            string Query = @"SELECT OrderID,UserID,OrderDate,
				TotalAmount,CouponID,IsDeleted
				FROM Orders WHERE IsDeleted = 0;";
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                try {
                    conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.HasRows) {
                            while (reader.Read()) {
                                orders.Add(new OrderDTO {
                                    OrderID = Convert.ToInt32(reader["OrderID"]),
                                    UserID = Convert.ToInt32(reader["UserID"]),
                                    OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                                    TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                    IsDeleted = Convert.ToBoolean(reader["IsDeleted"])
                                });
                            }
                        }
                    return orders;
                }
                catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
        public DataTable GetOrdersByUserID(int userID) {
            DataTable ordersTable = new DataTable();

            using SqlConnection conn = new SqlConnection(_connectionString);
                try {
                    conn.Open();
                string Query = @"select OrderID, UserID, OrderDate,
                                TotalAmount, IsDeleted
                                FROM Orders WHERE UserID = @UserID
                                and IsDeleted=0;";
                using SqlCommand cmd = new SqlCommand(Query, conn);
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(ordersTable);

                return ordersTable;
            }
            catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
        public OrderDTO GetOrderByID(int orderID) {
            OrderDTO order = null;

            using SqlConnection conn = new SqlConnection(_connectionString);
                try {
                    conn.Open();
                string Query = @"SELECT OrderID,UserID,OrderDate,TotalAmount,CouponID,IsDeleted 
                                FROM Orders WHERE OrderID = @OrderID and IsDeleted=0;";
                using SqlCommand cmd = new SqlCommand(Query, conn);

                        cmd.Parameters.AddWithValue("@OrderID", orderID);

                using SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows) {
                                while (reader.Read()) {
                                        order = new OrderDTO {
                                            OrderID = Convert.ToInt32(reader["OrderID"]),
                                            UserID = Convert.ToInt32(reader["UserID"]),
                                            OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                                            TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                            IsDeleted = Convert.ToBoolean(reader["IsDeleted"])
                                        };
                                }
                            }
                return order;
            }
            catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
        public int AddOrder(int userID, int? couponID, int productID, int quantity) {
            int newOrderID = -1;

            using SqlConnection conn = new SqlConnection(_connectionString);
                try {
                    conn.Open();

                using SqlCommand cmd = new SqlCommand("SP_Orders_Add", conn);
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@UserID", userID);
                        cmd.Parameters.AddWithValue("@ProductID", productID);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);

                object Result = cmd.ExecuteScalar();

                if (Result != DBNull.Value)
                {
                    newOrderID = Convert.ToInt32(Result);
                }
                   return newOrderID;
            }
            catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
        public bool DeleteOrder(int orderID) {

            using SqlConnection conn = new SqlConnection(_connectionString);
                try {
                    conn.Open();
                string Query = @"UPDATE Orders
                                    SET IsDeleted = 1
                                 WHERE OrderID = @OrderID 
                                       and IsDeleted=0;";
                using SqlCommand cmd = new SqlCommand(Query, conn);
                        cmd.Parameters.AddWithValue("@OrderID", orderID);
                int RowsAffected = cmd.ExecuteNonQuery();

                return RowsAffected > 0;
            }
            catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
        public bool UpdateOrderQuantity(int orderId, int productId, int quantity) {

            using SqlConnection conn = new SqlConnection(_connectionString);
                try {
                    conn.Open();

                using SqlCommand cmd = new SqlCommand("SP_Orders_Update", conn);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@OrderID", orderId);
                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);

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
