using Microsoft.AspNetCore.Mvc;
using MyStoreBL.Services.Abstraction;
using MyStoreDaL.Helper;
using MyStore.Shared.DTO;
using MyStoreDaL.Entites.Order;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MyStoreAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // POST api/orders
        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder([FromBody] CreateOrderDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.CartId))
                return BadRequest("Invalid order data.");

            try
            {
                // 🔑 نجيب الايميل من الكوكيز/Claims
                var buyerEmail = User.FindFirst(ClaimTypes.Email)?.Value;

                if (string.IsNullOrEmpty(buyerEmail))
                    return Unauthorized("User email not found in claims.");

                var order = await _orderService.CreateOrderAsync(
                    buyerEmail,
                    dto.CartId,
                    dto.Address
                );

                if (order == null)
                    return BadRequest("Cart is empty or products not found.");

                return Ok(order);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
