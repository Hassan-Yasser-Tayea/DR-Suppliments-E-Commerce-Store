using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using DRSupplements_DAL.DTOs;
namespace DRSupplements_DAL {
    public class BrandData {
        private readonly string _connectionString;
        public BrandData(string ConnectionString) {
            _connectionString = ConnectionString;
        }
        public List<BrandItemDTO> GetAllBrands() {
            List<BrandItemDTO> brandItems = new List<BrandItemDTO>();

            using SqlConnection conn = new SqlConnection(_connectionString);
                try {
                    conn.Open();
                string Query = @"SELECT BrandID, BrandName FROM Brands";
                using SqlCommand cmd = new SqlCommand(Query, conn);

                using SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows) {
                                while (reader.Read()) {
                                    var brandItem = new BrandItemDTO {
                                        BrandID = Convert.ToInt32(reader["BrandID"]),
                                        BrandName = reader["BrandName"].ToString()
                                    };
                                    brandItems.Add(brandItem);
                                }
                            }
                    return brandItems;
                }
                catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
        public BrandItemDTO GetBrandByID(int brandID) {
            BrandItemDTO brandItem = null;

            using SqlConnection conn = new SqlConnection(_connectionString);
                try {
                    conn.Open();
                string Query = @"SELECT BrandID, BrandName 
                                    FROM Brands
                                WHERE BrandID = @BrandID;";

                using SqlCommand cmd = new SqlCommand(Query, conn);
                        cmd.Parameters.AddWithValue("@BrandID", brandID);

                using SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows) {
                                while (reader.Read()) {
                                    brandItem = new BrandItemDTO {
                                        BrandID = Convert.ToInt32(reader["BrandID"]),
                                        BrandName = reader["BrandName"].ToString()
                                    };
                                }
                            }
                return brandItem;
            }
            catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
    }
}
