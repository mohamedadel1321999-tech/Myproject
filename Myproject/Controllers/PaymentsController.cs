using Microsoft.AspNetCore.Mvc;
using MyStoreBL.Services.Abstraction;
using MyStoreDaL.Repo.Abstraction;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly IOrderRepository _orderRepo;

    public PaymentsController(
        IPaymentService paymentService,
        IOrderRepository orderRepo)
    {
        _paymentService = paymentService;
        _orderRepo = orderRepo;
    }

    // 🔥 ده اللي الفرونت مستنيه
    // POST: api/payments/{cartId}
    [HttpPost("{cartId}")]
    public async Task<ActionResult> CreateOrUpdatePaymentIntent(string cartId)
    {
        try
        {
            if (string.IsNullOrEmpty(cartId))
                return BadRequest("CartId is required");

            if (!int.TryParse(cartId, out int id))
                return BadRequest("CartId must be a number");

            var order = await _orderRepo.GetByIdAsync(id);

            if (order == null)
                return NotFound("Order not found");

            var paymentIntentId =
                await _paymentService.CreateOrUpdatePaymentIntentAsync(order);

            order.PaymentIntentId = paymentIntentId;
            await _orderRepo.SaveChangesAsync();

            return Ok(order);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    // 🔥 ده لو عايز تعمل confirm
    [HttpPost("confirm/{paymentIntentId}")]
    public async Task<ActionResult> ConfirmPayment(string paymentIntentId)
    {
        var result =
            await _paymentService.ConfirmPaymentAsync(paymentIntentId);

        if (!result)
            return BadRequest("Payment confirmation failed.");

        return Ok();
    }

    // 🔥 ده اللي بيحل 404 بتاع delivery-methods
    [HttpGet("delivery-methods")]
    public IActionResult GetDeliveryMethods()
    {
        var methods = new[]
        {
            new { Id = 1, ShortName = "Standard", Price = 50 },
            new { Id = 2, ShortName = "Express", Price = 100 }
        };

        return Ok(methods);
    }
}
