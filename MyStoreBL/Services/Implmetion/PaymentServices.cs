using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MyStoreBL.Services.Abstraction;
using MyStoreDaL.DataBase;
using MyStoreDaL.Entites.Cart;
using MyStoreDaL.Entites.Order;
using MyStoreDaL.Repo.Abstraction;
using Stripe;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using static MyStoreDaL.Enums.Enums;
using Order = MyStoreDaL.Entites.Order.Order;
using OrderEntity = MyStoreDaL.Entites.Order;

public class PaymentService : IPaymentService
{
    private readonly ICartRepository _cartRepo;

    private readonly IConfiguration _config;

    private readonly IOrderRepository _order;

    private readonly AppDbContext _context;

    public PaymentService(ICartRepository cartRepo, IConfiguration config , IOrderRepository order , AppDbContext context)
    {
        _cartRepo = cartRepo;
        _config = config;
        _order = order;
        _context = context;
    }

    public async Task<CustomerCart> CreateOrUpdatePaymentIntent(string cartId)
    {
        StripeConfiguration.ApiKey = _config["StripeSettings:SecretKey"];
        CustomerCart cart = await _cartRepo.GetCartAsync(cartId);
        if (cart == null)
        {
            return null;
        }
        decimal shippingPrice = 0m;

        // 🔥 1. Check if the user selected a delivery method
        if (cart.DeliveryMethodId.HasValue)
        {
            shippingPrice = cart.DeliveryMethodId switch
            {
                1 => 50m,  // Matches "Standard"
                2 => 100m, // Matches "Express"
                _ => 0m
            };
        }
        PaymentIntentService service = new PaymentIntentService();
        long amount = (long)cart.Items.Sum((CartItem i) => (decimal)i.Quantity * (i.Price * 100m)) + (long)shippingPrice * 100;
        if (string.IsNullOrEmpty(cart.PaymentIntentId))
        {
            PaymentIntentCreateOptions options2 = new PaymentIntentCreateOptions
            {
                Amount = amount,
                Currency = "usd",
                PaymentMethodTypes = new List<string> { "card" }
            };
            PaymentIntent intent2 = await service.CreateAsync(options2);
            cart.PaymentIntentId = intent2.Id;
            cart.ClientSecret = intent2.ClientSecret;
        }
        else
        {
            try
            {
                await service.UpdateAsync(options: new PaymentIntentUpdateOptions
                {
                    Amount = amount
                }, id: cart.PaymentIntentId);
            }
            catch (StripeException ex) when (ex.HttpStatusCode == HttpStatusCode.NotFound || ex.StripeError.Code == "resource_missing")
            {
                PaymentIntentCreateOptions options = new PaymentIntentCreateOptions
                {
                    Amount = amount,
                    Currency = "usd",
                    PaymentMethodTypes = new List<string> { "card" }
                };
                PaymentIntent intent2 = await service.CreateAsync(options);
                cart.PaymentIntentId = intent2.Id;
                cart.ClientSecret = intent2.ClientSecret;
            }
        }
        await _cartRepo.UpdateCartAsync(cart);
        return cart;
    }

    public async Task<bool> ConfirmPaymentAsync(string paymentIntentId)
    {
        return true;
    }

    public async Task<Order> UpdateOrderPaymentSucceeded(string paymentIntentId)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(x => x.PaymentIntentId == paymentIntentId);
        if (order == null)
            return null;
        order.Status = OrderStatus.PaymentReceived;

        await _context.SaveChangesAsync();

        return order;

    }
}