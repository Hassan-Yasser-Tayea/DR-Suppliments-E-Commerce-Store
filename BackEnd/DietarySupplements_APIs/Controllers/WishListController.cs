using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using DRSupplements_BLL;
using DRSupplements_DAL.DTOs;
using DRSupplements_APIs.Responses;

namespace DRSupplements_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WishListController : ControllerBase
    {
        private readonly WishListService _wishListService;

        public WishListController(IConfiguration configuration)
        {
            string ConnectionString = configuration.GetConnectionString("DefaultConnection");
            _wishListService = new WishListService(ConnectionString);
        }

        [HttpPost("AddItem")]
        public ActionResult<int> AddItemToWishList([FromBody] WishListItemDTO item)
        {
            if (item == null || item.UserID <= 0 || item.ProductID <= 0)
            {
                return BadRequest(new ResponseModel { Message= "Invalid data."});
            }

            int newWishListID = _wishListService.AddProductToWishList(item.UserID, item.ProductID);
            if (newWishListID > 0)
            {
                return Ok(new ResponseModel { Success=true,Message="Product Added Successfully",Data= newWishListID });
            }

            return BadRequest(new ResponseModel { Message = "Failed to add item to wishlist." });
        }

        [HttpDelete("RemoveItem/{userID}/{productID}")]
        public ActionResult<int> RemoveItemFromWishList(int userID, int productID)
        {
            if (userID <= 0 || productID <= 0)
            {
                return BadRequest(new ResponseModel { Message = "Invalid data." });
            }

            bool IsRemoved = _wishListService.RemoveProductFromWishList(userID, productID);
            if (IsRemoved)
            {
                return Ok(new ResponseModel { Success = true, Message = "Product removed successfully." });
            }

            return BadRequest(new ResponseModel { Message = "Failed to remove product from wishlist." });
        }

        [HttpGet("GetItem/{wishListID}")]
        public ActionResult<WishListItemDTO> GetWishListItemByID(int wishListID)
        {
            if (wishListID <= 0)
            {
                return BadRequest(new ResponseModel { Message = "Invalid WishListID." });
            }

            var wishListItem = _wishListService.GetWishListItemByID(wishListID);
            if (wishListItem != null && wishListItem.Any())
            {
                return Ok(new ResponseModel { Success = true,Message="WithList Get Successfully", Data = wishListItem });
            }
            return NotFound(new ResponseModel { Message = "No item found with this WishListID." });
        }
    }
}
