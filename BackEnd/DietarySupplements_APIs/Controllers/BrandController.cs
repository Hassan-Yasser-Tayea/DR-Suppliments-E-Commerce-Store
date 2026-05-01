using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using DRSupplements_BLL;
using DRSupplements_DAL.DTOs;
using DRSupplements_APIs.Responses;

namespace DRSupplements_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BrandsController : ControllerBase
    {
        private readonly BrandService _brandService;

        public BrandsController(IConfiguration configuration)
        {
            string ConnectionString = configuration.GetConnectionString("DefaultConnection");
            _brandService = new BrandService(ConnectionString);
        }

        [HttpGet]
        public IActionResult GetAllBrands()
        {
            string message;
            List<BrandItemDTO> brands = _brandService.GetAllBrands();

            if (brands != null && brands.Count > 0)
            {
                return Ok(new ResponseModel { Success = true, Message = "Brands Get Successfully", Data = brands });
            }
            else
            {
                return NotFound(new ResponseModel { Message = "Grands Not Found" });
            }
        }


        [HttpGet("{id}")]
        public IActionResult GetBrandByID(int id)
        {
            string message;
            var brand = _brandService.GetBrandByID(id);

            if (brand != null)
            {
                return Ok(new ResponseModel { Success = true, Message = "Brand Get Succcessfully", Data = brand });
            }
            else
            {
                return NotFound(new ResponseModel { Message = "Brand Not Found" });
            }
        }
    }
}
