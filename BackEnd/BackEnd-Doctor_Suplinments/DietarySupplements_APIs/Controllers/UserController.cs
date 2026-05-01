using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using DRSupplements_BLL;
using DRSupplements_DAL.DTOs;
using DRSupplements_APIs.Responses;

namespace DRSupplements_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserManagerService _userManagerService;

        public UsersController(IConfiguration configuration)
        {
            string ConnectionString = configuration.GetConnectionString("DefaultConnection");
            _userManagerService = new UserManagerService(ConnectionString);
        }

        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = _userManagerService.GetAllUsers();
            if (users == null)
            {
                return NotFound(new ResponseModel { Message = "Users Not Found" });
            }
            return Ok(new ResponseModel { Success = true,Message="Users Get Successfully",Data = users });
        }

        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var  user = _userManagerService.GetUserById(id);
            if (user == null)
            {
                return NotFound(new ResponseModel { Message = "User Not Found" });
            }
            return Ok(new ResponseModel { Success = true,Message="User Get Successfully", Data = user });
        }

        [HttpPost]
        public IActionResult AddUser([FromBody] UserDTO user)
        {
            if (user == null)
            {
                return BadRequest(new ResponseModel { Message = "User data is null." });
            }

            int  newUserId = _userManagerService.AddUser(user.UserName, user.Email, user.password, user.Role);
            if (newUserId <= 0)
            {
                return BadRequest(new ResponseModel { Message= "An error occurred while adding the user."});
            }
            return Ok(new ResponseModel { Success = true, Message = "User Added Successfully", Data = newUserId });
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] UserDTO user)
        {
            if (user == null)
            {
                return BadRequest(new ResponseModel { Message = "User data is null." });
            }

            bool IsUPdated =_userManagerService.UpdateUser(id, user.UserName, user.Email, user.Role, user.Role);
            if (!IsUPdated)
            {
                return NotFound(new ResponseModel { Message = "Failed To Update" });
            }

            return Ok(new ResponseModel { Success = true, Message = "User Updated Successfully" });
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            bool IsDeleted  = _userManagerService.DeleteUserByID(id);
            if (!IsDeleted)
            {
                return NotFound(new ResponseModel { Message = "Failed To Delete User" });
            }
            return Ok(new ResponseModel { Success = true, Message = "User Deleted Successfully" });
        }
    }
}
