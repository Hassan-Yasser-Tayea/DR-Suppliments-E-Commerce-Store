using DRSupplements_DAL;
using DRSupplements_DAL.DTOs;
using System;

namespace DRSupplements_BLL
{
    public class LoginService
    {
        private readonly LoginData _loginData;

        public LoginService(string ConnectionString)
        {
            _loginData = new LoginData(ConnectionString);
        }

        public (string UserRole, int userID, string userName) ValidateLogin(string email, string passwordHash)
        {
            try
            {
                return _loginData.Login(email, passwordHash);

            }
            catch (Exception ex)
            {
                throw new Exception("BLL Error: " + ex.Message);
            }
        }
    }
}
