using Microsoft.AspNetCore.Mvc;
using MyStoreBL.Services.Abstraction;
using MyStoreDaL.Helper;
using MyStore.Shared.DTO;
using MyStoreDaL.Entites.Order;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.VisualBasic;
using MyStoreBL.Services.Implmetion;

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

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrderForUser(int id)
        {

         var buyerEmail = User.FindFirst(ClaimTypes.Email)?.Value;
         var order = await _orderService.GetByIdAsync(id, buyerEmail);

            if (order == null)
                return NotFound();
            else
                return Ok(order);


        }
        [HttpPost]
        public async Task<ActionResult<Order>> CreateOrder([FromBody] CreateOrderDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.CartId))
                return BadRequest("Invalid order data.");

            try
            {
               
                var buyerEmail = User.FindFirst(ClaimTypes.Email)?.Value;

                if (string.IsNullOrEmpty(buyerEmail))
                    return Unauthorized("User email not found in claims.");

                var order = await _orderService.CreateOrderAsync(
                    buyerEmail,
                    dto.CartId,
                    dto.ShippingAddress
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
        [HttpGet]
        public async Task<ActionResult<Order>> GetorderUser()
        {
            var buyerEmail = User.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(buyerEmail))
                return BadRequest("User Not Found");
            var order = await _orderService.GetOrdersForUserAsync(buyerEmail);
            return Ok(order);
        }
    }
}
