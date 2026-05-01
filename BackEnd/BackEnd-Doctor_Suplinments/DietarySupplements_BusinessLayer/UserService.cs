using System;
using System.Collections.Generic;
using System.Data;
using DRSupplements_DAL.DTOs;
using DRSupplements_DAL;

namespace DRSupplements_BLL
{
    public class UserManagerService
    {
        private readonly UserData _userData;

        public UserManagerService(string ConnectionString)
        {
            _userData = new UserData(ConnectionString);
        }

        public int AddUser(string userName, string email, string password, string userRole)
        {
            try
            {
                return _userData.AddUser(userName, email, password, userRole);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public  UserDTO GetUserById(int userId)
        {
            try
            {
                return _userData.GetUserById(userId);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public  List<UserDTO>GetAllUsers()
        {
            try
            {
              return  _userData.GetAllUsers();
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        public bool UpdateUser(int userId, string userName, string email, string password, string userRole)
        {
            try
            {
                return _userData.UpdateUser(userId, userName, email, password, userRole);
            }
            catch (Exception ex)
             {
                throw new Exception("BLL Error: " + ex.Message);
             }
        }

        public bool DeleteUserByID(int userId)
        {
            try
            {
                return _userData.DeleteUserByID(userId);
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        private UserDTO ConvertDataRowToUserModel(DataRow row)
        {
            try
            {
                return new UserDTO
                {
                    UserId = Convert.ToInt32(row["UserId"]),
                    UserName = row["UserName"].ToString(),
                    Email = row["Email"].ToString(),
                    Role = row["UserRole"].ToString()
                };
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }

        private List<UserDTO> ConvertDataTableToList(DataTable table)
        {
            try
            {

                List<UserDTO> list = new List<UserDTO>();

                foreach (DataRow row in table.Rows)
                {
                    list.Add(ConvertDataRowToUserModel(row));
                }

                return list;
            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }
    }
}
