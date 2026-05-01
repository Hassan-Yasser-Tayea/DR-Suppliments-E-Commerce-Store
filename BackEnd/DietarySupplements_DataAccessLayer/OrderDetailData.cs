using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DRSupplements_DAL.DTOs;
namespace DRSupplements_DAL {
    public class OrderDetailsData {
        private readonly string _connectionString;
        public OrderDetailsData(string ConnectionString) {
            _connectionString = ConnectionString;
        }
     
        public List<OrderDetailDTO> GetOrderDetailsByOrderID(int orderID) {
            var detailsList = new List<OrderDetailDTO>();

            using (SqlConnection conn = new SqlConnection(_connectionString)) {
                try {
                    conn.Open();
                    string Query = @" SELECT OrderDetailID,OrderID,ProductID,
			                            Quantity,UnitPrice
                                    FROM OrderDetails
                                    WHERE OrderID = @OrderID;";
                    using SqlCommand cmd = new SqlCommand(Query, conn);
                        cmd.Parameters.AddWithValue("@OrderID", orderID);

                    using SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows) {
                                while (reader.Read()) {
                                        var detail = new OrderDetailDTO {
                                            OrderDetailID = Convert.ToInt32(reader["OrderDetailID"]),
                                            OrderID = Convert.ToInt32(reader["OrderID"]),
                                            ProductID = Convert.ToInt32(reader["ProductID"]),
                                            Quantity = Convert.ToInt32(reader["Quantity"]),
                                            UnitPrice = Convert.ToDecimal(reader["UnitPrice"])
                                        };

                                        detailsList.Add(detail);
                                }
                            }
                    return detailsList;
                }
                catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
            }
        }
    }
}
