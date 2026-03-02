using Microsoft.AspNetCore.Mvc;
using MyStoreBL.Services.Abstraction;
using MyStoreDaL.Entites.Cart;
using MyStoreDaL.Repo.Abstraction;
using Stripe;
using Microsoft.Extensions.Configuration;
using MyStoreDaL.Entites.Order;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly IOrderRepository _orderRepo;
    private readonly string _whSecret;
    private readonly IDeliveryMethodRepository _deliveryMethodRepository;

    // Fixed Constructor
    public PaymentsController(
        IPaymentService paymentService,
        IOrderRepository orderRepo,
        IConfiguration config,IDeliveryMethodRepository deliveryMethodRepository) // Added IConfiguration here
    {
        _paymentService = paymentService;
        _orderRepo = orderRepo;
        // This pulls the whsec_ key from your appsettings
        _whSecret = config["StripeSettings:WhSecret"];
        _deliveryMethodRepository = deliveryMethodRepository;
    }

    [HttpPost("{cartId}")]
    public async Task<ActionResult<CustomerCart>> CreateOrUpdatePaymentIntent(string cartId)
    {
        if (string.IsNullOrEmpty(cartId) || cartId == "undefined")
            return BadRequest("CartId is missing or undefined from front-end");

        var cart = await _paymentService.CreateOrUpdatePaymentIntent(cartId);
        if (cart == null) return BadRequest("Problem with your basket");

        return Ok(cart);
    }

    [HttpPost("webhook")]
    public async Task<ActionResult> StripeWebhook()
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

        try
        {
            var stripeEvent = EventUtility.ConstructEvent(json,
                Request.Headers["Stripe-Signature"], _whSecret,
                throwOnApiVersionMismatch: false);
        

            PaymentIntent intent;

            // Using strings here is much safer in .NET to avoid 'Events' errors
            switch (stripeEvent.Type)
            {
                case "payment_intent.succeeded":
                    intent = (PaymentIntent)stripeEvent.Data.Object;
                    // 🔥 This line changes status to PaymentReceived (1)
                    await _paymentService.UpdateOrderPaymentSucceeded(intent.Id);
                    break;

                case "payment_intent.payment_failed":
                    intent = (PaymentIntent)stripeEvent.Data.Object;
                    // Optional: logic for failed payment
                    break;
            }

            return Ok(); // Tell Stripe we got the message
        }
        catch (StripeException e)
        {
            return BadRequest(e.Message);
        }
    }

    [HttpGet("delivery-methods")]
    public async Task<ActionResult<List<DeliveryMethod>>> GetDeliveryMethods()
    {
        var methods = await _deliveryMethodRepository.GetAllAsync();
        return Ok(methods);
    }
}