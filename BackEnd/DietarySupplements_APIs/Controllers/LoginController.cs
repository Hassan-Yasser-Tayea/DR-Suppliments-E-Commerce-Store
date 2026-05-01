using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using DRSupplements_BLL;
using DRSupplements_API.Requests;
using DRSupplements_APIs.Responses;

namespace DRSupplements_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly LoginService _loginService;

        public LoginController(IConfiguration configuration)
        {
            string ConnectionString = configuration.GetConnectionString("DefaultConnection");
            _loginService = new LoginService(ConnectionString);
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest loginRequest)
        {
            if (loginRequest == null || string.IsNullOrEmpty(loginRequest.Email) || string.IsNullOrEmpty(loginRequest.Password))
            {
                return BadRequest(new ResponseModel { Message = "Email and Password are required" });
            }

            var loginResult = _loginService.ValidateLogin(loginRequest.Email, loginRequest.Password);

            if (loginResult.userID > 0)
            {
                return Ok(new ResponseModel { Success=true,Message="Login Done Successfully",Data=loginRequest});
            }
            else
            {
                return Unauthorized(new ResponseModel{ Message="Failed To Login" });
            }
        }
    }
}