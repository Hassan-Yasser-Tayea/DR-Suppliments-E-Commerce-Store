using Microsoft.AspNetCore.Mvc;
using DRSupplements_BLL;
using DRSupplements_DAL.DTOs;
using DRSupplements_APIs.Responses;

namespace DRSupplements_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponsController : ControllerBase
    {
        private readonly CouponManagerService _couponManagerService;

        public CouponsController(IConfiguration configuration)
        {
            string ConnectionString = configuration.GetConnectionString("DefaultConnection");
            _couponManagerService = new CouponManagerService(ConnectionString);
        }

        [HttpGet("{id}")]
        public IActionResult GetCouponById(int id)
        {
            var coupon = _couponManagerService.GetCouponByID(id);
            if (coupon == null)
            {
                return NotFound(new ResponseModel{ Message="Coupon Invalid" });
            }

            return Ok(new ResponseModel { Success=true,Message="Coupn Gets Successfully",Data=coupon});
        }

        [HttpPost]
        public IActionResult AddCoupon([FromBody] CouponDTO coupon)
        {
            if (coupon == null)
                return BadRequest(new ResponseModel{ Message = "Invalid coupon data." });

            int newId = _couponManagerService.AddCoupon(coupon);

            if (newId > 0)
            {
                return Ok(new ResponseModel{Success=true, Message = "Coupon added successfully.", Data = newId });

            } else
            {
                return BadRequest(new ResponseModel{ Message = "Failed To Add Coupon" });
            }
        }

        [HttpPut("Deactivate/{id}")]
        public IActionResult DeactivateCoupon(int id)
        {
            bool IsDeactivated = _couponManagerService.DeactivateCoupon(id);

            if (!IsDeactivated)
                return BadRequest(new ResponseModel{ Message="Failed To Deactivate Account" });

            return Ok(new ResponseModel{Success=true ,Message="Account Deactivated Successfully" });
        }
    }
}
