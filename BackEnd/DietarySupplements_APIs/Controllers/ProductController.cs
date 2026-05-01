using Microsoft.AspNetCore.Mvc;
using DRSupplements_BLL;
using DRSupplements_DAL.DTOs;
using DRSupplements_APIs.Responses;

namespace DRSupplements_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductsController(IConfiguration configuration)
        {
            string ConnectionString = configuration.GetConnectionString("DefaultConnection");
            _productService = new ProductService(ConnectionString);
        }

        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var products = _productService.GetAllProducts();

            if (products !=null)
            {
                return Ok(new ResponseModel { Success=true,Message="Products Gets Successfully",Data= products });
            }
            else
            {
                return BadRequest(new ResponseModel { Message = "Failed To Get Products" });
            }
        }

        [HttpGet("category/{categoryId}")]
        public IActionResult GetProductsByCategory(int categoryId)
        {
            var products = _productService.GetProductsByCategory(categoryId);

            if (products !=null)
            {
                return Ok(new ResponseModel { Success=true,Message="Products Gets Successfully",Data= products});
            }
            else
            {
                return BadRequest(new ResponseModel { Message = "Failed To Get Products" });
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetProductByID(int id)
        {
            string message;
            var product = _productService.GetProductByID(id);

            if (product != null)
            {
                return Ok(new ResponseModel { Success=true,Message="Product Get Successfully",Data= product });
            }
            else
            {
                return NotFound(new ResponseModel { Message = "Failed To Get Product" });
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, [FromBody] ProductDTO product)
        {
            if (id != product.ProductID)
            {
                return BadRequest(new ResponseModel { Message = "Product ID mismatch" });
            }

            bool IsUpdated = _productService.UpdateProduct(product.ProductID, product.ProductName, product.Price, product.StockQuantity, product.Description, product.ImageURL);

            if (!IsUpdated)
            {
                return BadRequest(new ResponseModel { Message="Failed To Update Product"});
            }
            else
            {
                return Ok(new ResponseModel { Message = "Product Updated Successfully" });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            bool IsDeleted = _productService.DeleteProduct(id);

            if (!IsDeleted)
            {
                return BadRequest(new ResponseModel { Message="Failed To Delete Product"});
            }
            else
            {
                return Ok("Product Deleted Successfully");
            }
        }
    }
}
