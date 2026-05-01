using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DRSupplements_DAL.DTOs;

namespace DRSupplements_DAL {
    public class LoginData {
        private readonly string _connectionString;

        public LoginData(string ConnectionString) {
            _connectionString = ConnectionString;
        }
        public (string UserRole, int userID, string UserName) Login(string email, string passwordHash) {
            int UserID =0;
            string UserRole="", UserName="";

            string Query = @"SELECT Users.UserID,UserRole,
				                   UserName from Users
			                where Email=@Email 
			                and PasswordHash=@PasswordHash
			                and IsDeleted=0;";
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = new SqlCommand(Query, conn);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                try
                    {
                        conn.Open();

                using SqlDataReader reader = cmd.ExecuteReader();
                        {
                            if (reader.Read())
                            {
                                 UserRole = reader["UserRole"]?.ToString();
                                 UserID = reader.GetInt32(reader.GetOrdinal("UserID"));
                                 UserName = reader["UserName"]?.ToString() ?? "";
                            }
                        }
                return (UserRole, UserID, UserName);
            }
            catch (SqlException ex)
                    {
                        throw new Exception("SQL Error: " + ex.Message);
                    }
                }
    }
}
