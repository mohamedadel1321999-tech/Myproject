using MyStoreBL.Services.Abstraction;
using MyStoreDaL.Entites.Order;
using MyStoreDaL.Helper;
using MyStoreDaL.Repo.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using MyStore.Shared.DTO;
using Microsoft.AspNetCore.SignalR;
using MyStoreDaL.Hup;
using System.Runtime.InteropServices;

namespace MyStoreBL.Services.Implmetion
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IProductRepository _productRepo;
        private readonly ICartRepository _CartRepo;
        private readonly IHubContext<NotificationHub> _hubContext;
        private readonly IDeliveryMethodRepository _deliveryMethodRepository;
        

        public OrderService(
            IOrderRepository orderRepo,
            IProductRepository productRepo,
            ICartRepository cartRepo,IHubContext<NotificationHub> hubContext,IDeliveryMethodRepository deliveryMethodRepository)
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
            _CartRepo = cartRepo;
            _hubContext = hubContext;
            _deliveryMethodRepository = deliveryMethodRepository;
        }

        public async Task<Order> CreateOrderAsync(
            string buyerEmail,
            string id,
            ShippingAddress ShippingAddress)
        {
            // 1️⃣ أجيب الباسكت
            var cart = await _CartRepo.GetCartAsync(id);
            

            if (cart == null || cart.Items.Count == 0)
                return null;

            decimal discount = 0;
            if (cart.Coupon != null)
                if (cart.Coupon.AmountOff.HasValue)
                    discount = cart.Coupon.AmountOff.Value;
                else if (cart.Coupon.PercentOff.HasValue)
                    discount = cart.Coupon.PercentOff.Value;

                    var deliverymethod = await _deliveryMethodRepository.GetByIdAsync(cart.DeliveryMethodId ?? 0);
            if (deliverymethod == null) return null;

            var orderItems = new List<OrderItem>();

            // 2️⃣ أجيب المنتجات من SQL
            foreach (var item in cart.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);

                if (product == null) return null;

                // 3️⃣ Snapshot
                var itemOrdered = new ProductItemOrdered
                {
                    ProductItemId = product.Id,
                    ProductName = product.Name,
                    PictureUrl = product.PictureUrl
                };

                orderItems.Add(new OrderItem
                {
                    ItemOrdered = itemOrdered,
                    Price = product.Price,
                    Quantity = item.Quantity
                });
            }

            // 4️⃣ أحسب Subtotal
            var subtotal = orderItems.Sum(x => x.Price * x.Quantity);

            // 5️⃣ أعمل Order
            var order = new Order
            {
                BuyerEmail = buyerEmail,
                ShipToAddress = ShippingAddress,
                OrderItems = orderItems,
                Subtotal = subtotal,
                PaymentIntentId = cart.PaymentIntentId,
                DeliveryMethod = deliverymethod,
                ShippingPrice = deliverymethod.Price,
                Discount = discount
            };

            
            await _orderRepo.AddAsync(order);

            await _orderRepo.SaveChangesAsync();

            await _hubContext.Clients.User(buyerEmail).SendAsync("OrderCompleteNotification", order);

            await _CartRepo.DeleteCartAsync(id);
           

            return order;
        }

        public async Task<Order> GetByIdAsync(int id, string buyerEmail)
        {
            return await _orderRepo.GetByIdAsync(id, buyerEmail);
        }

        public async Task <IReadOnlyList<Order>> GetOrdersForUserAsync(string buyerEmail)
        {
            if (string.IsNullOrEmpty(buyerEmail))
                return null;
            var order = await _orderRepo.GetOrdersForUserAsync(buyerEmail);
            return order;
           
        }
    }

}
