using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyStore.Shared.DTO;
using MyStoreBL.Services.Abstraction;
using MyStoreDaL.Entites.Cart;
using Stripe.Events;

namespace MyStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class couponsController : ControllerBase
    {
        private readonly ICouponService _couponService;

        
        public couponsController(ICouponService couponService)
        {
            _couponService = couponService;
        }
        [HttpGet("{code}")]
        public async Task<ActionResult<CouponDto>> GetCoupon(string code)
        {
            var coupon = await _couponService.ValidateCouponAsync(code);
            if (coupon == null)
                return BadRequest("Invaild Code");
            var CouponDto = new CouponDto
            {
                Name = coupon.Name,
                AmountOff = coupon.AmountOff,
                PercentOff = coupon.PercentOff

            };

            return Ok(CouponDto);
        }
    }
}
