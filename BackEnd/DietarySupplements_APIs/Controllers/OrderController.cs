using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using DRSupplements_BLL;
using DRSupplements_API.Requests;
using DRSupplements_APIs.Responses;

namespace DRSupplements_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly OrderManagerService _orderManagerService;

        public OrderController(IConfiguration configuration)
        {
            string ConnectionString = configuration.GetConnectionString("DefaultConnection");
            _orderManagerService = new OrderManagerService(ConnectionString);
        }

        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = _orderManagerService.GetAllOrders();

            if (orders ==null)
                return NotFound(new ResponseModel { Message = "Orders Not Found" });

            return Ok(new ResponseModel{Success=true,Message="orders Get Successfully",Data= orders});
        }

        [HttpGet("User/{userID}")]
        public IActionResult GetOrdersByUserID(int userID)
        {
            var orders = _orderManagerService.GetOrdersByUserID(userID);

            if (orders !=null)
                return NotFound(new ResponseModel { Message = "Orders Not Found" });

            return Ok(new ResponseModel { Success=true,Message="Orders Get Successfully",Data= orders });
        }

        [HttpGet("{id}")]
        public IActionResult GetOrderByID(int id)
        {
            var order = _orderManagerService.GetOrderByID(id);

            if (order != null)
                return NotFound(new ResponseModel { Message = "Order Not Found" });

            return Ok(new ResponseModel { Success=true,Message="Orders Get Successfully",Data= order });
        }

        [HttpPost]
        public IActionResult AddOrder([FromBody] AddOrderRequest request)
        {
            if (request == null)
                return BadRequest(new ResponseModel { Message = "Invalid order data." });

            string message;
            int newOrderId = _orderManagerService.AddOrder(request.UserID, request.CouponID, request.ProductID, request.Quantity);

            if (newOrderId <= 0)
                return BadRequest(new ResponseModel { Message="Failed To Add Order" });

            return Ok(new ResponseModel{Success=true,Message="Order Addedd Successfully",Data= newOrderId });
        }

        [HttpPut]
        public IActionResult UpdateOrderQuantity([FromBody] UpdateOrderRequest request)
        {
            if (request == null)
                return BadRequest(new ResponseModel { Message = "Invalid update data." });

           bool IsUpdated = _orderManagerService.UpdateOrderQuantity(request.OrderID, request.ProductID, request.Quantity);

            if (IsUpdated)
                return Ok(new ResponseModel{Success=true ,Message = "Order UPdated Successfully" });
            else
            {
                return BadRequest(new ResponseModel{ Message="Failed To Update Order"});
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            bool IsDeleted = _orderManagerService.DeleteOrder(id);

            if (IsDeleted)
                return Ok(new ResponseModel{Success=true,Message = "Order Deleted Successfully" });
            else
            {
                return BadRequest(new ResponseModel{ Message = "Failed To Delete Order" });
            }
        }
    } 
}
