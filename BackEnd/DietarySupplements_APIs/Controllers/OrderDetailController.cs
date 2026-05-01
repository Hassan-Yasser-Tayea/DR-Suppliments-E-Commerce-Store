using Microsoft.AspNetCore.Mvc;
using DRSupplements_BLL;
using DRSupplements_DAL.DTOs;
using DRSupplements_APIs.Responses;

namespace DRSupplements_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailsController : ControllerBase
    {
        private readonly OrderDetailsService _orderDetailsService;

        public OrderDetailsController(IConfiguration configuration)
        {
            string ConnectionString = configuration.GetConnectionString("DefaultConnection");
            _orderDetailsService = new OrderDetailsService(ConnectionString);
        }

        [HttpGet("{orderID}")]
        public IActionResult GetOrderDetailsByOrderID(int orderID)
        {
            var orderDetails = _orderDetailsService.GetOrderDetailsByOrderID(orderID);

            if (orderDetails !=null)
            {
                return Ok(new ResponseModel {Success=true, Message="Order Details Get Successfully",Data= orderDetails });
            }
            else
            {
                return BadRequest(new ResponseModel{ Message = "Failed To Get Order Details" });
            }
        }
    }
}
