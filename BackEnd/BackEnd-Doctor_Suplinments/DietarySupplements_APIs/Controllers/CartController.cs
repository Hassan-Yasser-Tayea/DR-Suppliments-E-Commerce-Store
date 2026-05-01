using Microsoft.AspNetCore.Mvc;
using System.Data;
using DRSupplements_BLL;
using DRSupplements_API.Requests;
using DRSupplements_APIs.Responses;
using DietarySupplements_DataAccessLayer.DTOs;

namespace DRSupplements_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly CartItemService _cartItemService;

        public CartController(IConfiguration configuration)
        {
            string ConnectionString = configuration.GetConnectionString("DefaultConnection");
            _cartItemService = new CartItemService(ConnectionString);
        }

        [HttpGet("GetCartByUserID/{userId}")]
        public IActionResult GetCartByUserID(int userId)
        {
            List<CartDTO> Cart = _cartItemService.GetCartByUserID(userId);

            if (Cart == null)
            {
                return BadRequest(new ResponseModel{ Message = "Failed To Get Cart Item" });
            }

            return Ok(new ResponseModel { Success=true,Message="Cart Get Successfully",Data=Cart});
        }

        [HttpGet("GetCartItem/{cartId}/{productId}")]
        public IActionResult GetCartItem(int cartId, int productId)
        {
            DataTable CartItem = _cartItemService.GetCartItem(productId, cartId);

            if (CartItem == null)
            {
                return BadRequest(new ResponseModel{ Message = "Failed To Get Cart Item" });
            }

            return Ok(CartItem);
        }

        [HttpGet("GetAllCartItems/{cartId}")]
        public IActionResult GetAllCartItems(int cartId)
        {
            DataTable CartItems = _cartItemService.GetAllCartItems(cartId);

            if (CartItems == null)
            {
                return BadRequest(new ResponseModel{ Message = "Failed To Get Cart Items" });
            }

            return Ok(new ResponseModel { Success=true,Message="Cart items Gets Successfully",Data= CartItems });
        }

        [HttpPost("AddCartItem")]
        public IActionResult AddCartItem([FromBody] AddCartItemRequest request)
        {
            string message = string.Empty;
            int result = _cartItemService.AddCartItem(request.CartId, request.ProductId, request.Quantity);

            if (result == -1)
            {
                return BadRequest(new ResponseModel{ Message = message });
            }

            return Ok(new ResponseModel{ Message = "Item added successfully!" });
        }

        [HttpDelete("RemoveCartItem/{cartItemId}")]
        public IActionResult RemoveCartItem(int cartItemId)
        {
            bool result = _cartItemService.RemoveCartItem(cartItemId);

            if (!result)
            {
                return BadRequest(new ResponseModel{ Message = "Failed To Remove CartItem" });
            }

            return Ok(new ResponseModel{ Message = "Item removed successfully!" });
        }

        [HttpPut("UpdateCartItem")]
        public IActionResult UpdateCartItem([FromBody] UpdateCartItemRequest request)
        {
            bool IsUpdated = _cartItemService.UpdateCartItem(request.CartId, request.ProductId, request.Quantity);

            if (!IsUpdated)
            {
                return BadRequest(new ResponseModel{ Message = "Failed To Update" });
            }

            return Ok(new ResponseModel{ Success=true,Message = "Item updated successfully!" });
        }
    }
}
