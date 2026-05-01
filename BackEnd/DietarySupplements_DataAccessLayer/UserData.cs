using System;
using System.Data;
using Microsoft.Data.SqlClient;
using DRSupplements_DAL.DTOs;
using System.Security.Principal;

namespace DRSupplements_DAL
{
    public class UserData
    {
        private readonly string _connectionString;
        public UserData(string ConnectionString)
        {
            _connectionString = ConnectionString;
        }
        public int AddUser(string userName, string email, string password, string userRole)
        {
            try
            {
               int newUserId = 0;

                using SqlConnection conn = new SqlConnection(_connectionString);
                string Query = @"INSERT INTO Users (UserName, Email, PasswordHash, UserRole)
                                     VALUES (@UserName, @Email, @Password, @UserRole);";
                using SqlCommand cmd = new SqlCommand(Query, conn);

                    cmd.Parameters.AddWithValue("@UserName", userName);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@UserRole", userRole);

                   
                    conn.Open();
               object result = cmd.ExecuteScalar();
                if(result != null)
                {
                    newUserId = Convert.ToInt32(result);
                }
                return newUserId;
            }
            catch (SqlException ex)
            {
                throw new Exception("SQL Error: " + ex.Message);
            }
        }

        public UserDTO GetUserById(int userId)
        {
            UserDTO user =null;

            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                string Query = @"SELECT UserID,UserName,
                            Email,PasswordHash,UserRole 
                            FROM Users WHERE UserID = @UserID and IsDeleted=0 ;";

                using SqlCommand cmd = new SqlCommand(Query, conn);
                cmd.Parameters.AddWithValue("@UserID", userId);

                conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();
                           if(reader.Read()) {
                    user = new UserDTO(){
                        UserId = reader.GetInt32(reader.GetOrdinal("UserID")),
                        UserName = reader.GetString(reader.GetOrdinal("UserName")),
                        Email = reader.GetString(reader.GetOrdinal("Email")),
                        password = reader.GetString(reader.GetOrdinal("PasswordHash")),
                        Role = reader.GetString(reader.GetOrdinal("UserRole"))};
                    };
                    return user; 
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("SQL Error: " + ex.Message);
                    }

        }


        public bool DeleteUserByID(int userId)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            {

                string Query = @"UPDATE Users
                                    SET IsDeleted = 1
                                WHERE UserID = @UserID AND IsDeleted = 0;";

                using SqlCommand cmd = new SqlCommand(Query, conn);
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    try
                    {
                        conn.Open();

                        int RowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();

                        return RowsAffected > 0;
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("SQL Error: " + ex.Message);
                    }
            }
        }
        public List<UserDTO> GetAllUsers()
        {

            try
            {
                List<UserDTO> users = new List<UserDTO>();

                using SqlConnection conn = new SqlConnection(_connectionString);
                string Query = @"SELECT UserID,UserName,
                                Email FROM Users where IsDeleted=0;";
                conn.Open();
                using SqlCommand cmd = new SqlCommand(Query, conn);
                using SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        users.Add(new UserDTO()
                        {
                            UserId = reader.GetInt32(reader.GetOrdinal("UserID")),
                            UserName = reader.GetString(reader.GetOrdinal("UserName")),
                            Email = reader.GetString(reader.GetOrdinal("Email"))
                        });
                    }
                return users;
            }
            catch (SqlException ex)
            {
                throw new Exception("SQL Error: " + ex.Message);
            }
        }

        public bool UpdateUser(int userId, string userName, string email, string password, string userRole)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                string Query = @"DECLARE @PasswordHash NVARCHAR(500);
                                SET @PasswordHash = HASHBYTES('SHA2_256', CONVERT(NVARCHAR(4000), @Password));

                                UPDATE Users
                                SET 
                                    UserName = @UserName,
                                    Email = @Email,
                                    PasswordHash = @PasswordHash,
                                    UserRole = @UserRole
                                WHERE UserID = @UserID;";

                using SqlCommand cmd = new SqlCommand(Query, conn);

                cmd.Parameters.AddWithValue("@UserID", userId);
                cmd.Parameters.AddWithValue("@UserName", userName);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);
                cmd.Parameters.AddWithValue("@UserRole", userRole);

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

