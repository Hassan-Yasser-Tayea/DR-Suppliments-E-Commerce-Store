using Microsoft.AspNetCore.Mvc;
using DRSupplements_BLL;
using DRSupplements_DAL.DTOs;
using DRSupplements_APIs.Responses;

namespace DRSupplements_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly CategoryManagerService _categoryManagerService;

        public CategoriesController(IConfiguration configuration)
        {
            string ConnectionString = configuration.GetConnectionString("DefaultConnection");
            _categoryManagerService = new CategoryManagerService(ConnectionString);
        }

        [HttpGet]
        public IActionResult GetAllCategories()
        {
            var categories = _categoryManagerService.GetAllCategories();

            if (categories == null || categories.Count == 0)
            {
                return NotFound(new ResponseModel{ Message="Categories Not Found" });
            }

            return Ok(new ResponseModel { Success=true,Message="Categories Gets Successfully",Data= categories });
        }
    }
}
