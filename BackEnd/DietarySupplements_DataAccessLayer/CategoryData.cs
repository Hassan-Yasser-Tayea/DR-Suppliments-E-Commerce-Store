using System;
using System.Collections.Generic;
using System.Data;
using DRSupplements_DAL.DTOs;
using Microsoft.Data.SqlClient;

namespace DRSupplements_DAL {
    public class CategoryData {
        private readonly string _connectionString;
        public CategoryData(string ConnectionString) {
            _connectionString = ConnectionString;
        }
        public List<CategoryDTO> GetAllCategories() {

            List<CategoryDTO> categories = new List<CategoryDTO>();

            using SqlConnection conn = new SqlConnection(_connectionString);
                try {
                    conn.Open();
                string Query = @"SELECT CategoryID,CategoryName FROM Categories;";
                using SqlCommand cmd = new SqlCommand(Query, conn);

                using SqlDataReader reader = cmd.ExecuteReader();
                            if (reader.HasRows) {
                                while (reader.Read()) {
                                    var category = new CategoryDTO {
                                        CategoryID = Convert.ToInt32(reader["CategoryID"]),
                                        CategoryName = reader["CategoryName"].ToString()
                                    };
                                    categories.Add(category);
                                }
                            }
                return categories;
            }
            catch (SqlException ex)
                {
                    throw new Exception("SQL Error: " + ex.Message);
                }
        }
    }
}
